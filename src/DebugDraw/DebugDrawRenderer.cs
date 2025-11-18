using System.Collections.Frozen;
using System.Numerics;
using System.Runtime.InteropServices;
using DebugDraw.Core;
using DebugDraw.Graphics;
using Silk.NET.OpenGL;

namespace DebugDraw;

internal sealed class DebugDrawRenderer<TContext> : IDisposable
    where TContext : struct, IDebugDrawContext
{
    private const int PerMeshBufferCapacity = 10_000;
    private const int MaxTotalInstances = 100_000;

    private readonly TContext glContext;

    private Shader<TContext> shader = null!;
    private VertexArray<TContext> vao = null!;

    // Vertex and instance buffers
    private SSBO<TContext, Vector3> vertexPositionSSBO = null!;
    private GLBuffer<TContext, uint> indexBuffer = null!;

    // Draw command buffer
    private GLBuffer<TContext, DrawElementsIndirectCommand> drawCommandBuffer = null!;
    private DrawElementsIndirectCommand[] drawCommands = [];
    private int drawCommandsStartIndex;
    private int triangleDrawCount;
    private int lineDrawCount;

    // Instance buffer
    private PersistentMappedSSBO<TContext, InstanceData> instanceDataSSBO = null!;
    private int totalInstanceCount;

    // SSBO binding points
    private const uint VertexPositionBindingPoint = 0;
    private const uint InstanceDataBindingPoint = 1;

    // Staging dictionaries for mesh and instance data setup
    private static readonly Dictionary<int, MeshInfo> meshMapSetup = [];
    private static readonly Dictionary<int, List<InstanceData>> staticInstancesSetup = [];

    // CPU-side staging for mesh creation
    private static readonly List<Vector3> packedVertices = [];
    private static readonly List<uint> packedIndices = [];

    // Cached lists and lookup
    private static int[] meshIds = null!;
    private static MeshInfo[] meshInfos = null!;
    private static List<InstanceData>[] instanceLists = null!;
    private static FrozenDictionary<int, List<InstanceData>> instanceListsLookup = FrozenDictionary<int, List<InstanceData>>.Empty;

    private static bool isInitialized = false;
    private Matrix4x4 viewProj;

    static DebugDrawRenderer()
    {
        foreach (int id in Enum.GetValues<PrimitiveTypeId>().Cast<int>())
            staticInstancesSetup[id] = new List<InstanceData>(PerMeshBufferCapacity);

        PrimitiveRegistry primitives = MeshBuilder.BuildPrimitives();
        meshMapSetup = primitives.MeshMap;
        packedVertices = primitives.PackedVertices;
        packedIndices = primitives.PackedIndices;
    }

    public static void RegisterMesh(int id, Topology topology, ReadOnlySpan<Vector3> vertices, ReadOnlySpan<uint> indices)
    {
        DebugDrawException.ThrowIf.IsTrue(isInitialized, "Cannot register new debug draw meshes after initialization.");
        DebugDrawException.ThrowIf.IsTrue(meshMapSetup.ContainsKey(id), $"Debug draw mesh with id {id} is already registered.");

        staticInstancesSetup[id] = new List<InstanceData>(PerMeshBufferCapacity);

        int vertexBase = packedVertices.Count;
        packedVertices.AddRange(vertices);

        int indexBase = packedIndices.Count;
        packedIndices.AddRange(indices);

        meshMapSetup[id] = new MeshInfo(topology, vertexBase, vertices.Length, indexBase, indices.Length);
    }

    public static void AddInstance(int meshId, in Matrix4x4 model, uint color)
    {
        if (!instanceListsLookup.TryGetValue(meshId, out List<InstanceData>? instanceDataBuffer))
            throw new DebugDrawException("Invalid mesh/topology key in debug draw instance.");

        instanceDataBuffer.Add(new InstanceData(model, color));
    }

    public void Init()
    {
        CreateShader();
        InitBuffers();

        // Finish setup, init cached lists and lookup
        instanceListsLookup = staticInstancesSetup.ToFrozenDictionary();

        int meshCount = meshMapSetup.Count;
        // We start filling the draw command buffer from the middle
        drawCommandsStartIndex = meshCount / 2;
        meshIds = new int[meshCount];
        meshInfos = new MeshInfo[meshCount];
        instanceLists = new List<InstanceData>[meshCount];
        // We need to use twice the number of meshes becaus we fill the buffer from the middle
        // and do not know how many triangle vs line draws there will be
        drawCommands = new DrawElementsIndirectCommand[meshCount * 2];

        int index = 0;
        foreach ((int meshId, MeshInfo meshInfo) in meshMapSetup)
        {
            meshIds[index] = meshId;
            meshInfos[index] = meshInfo;
            instanceLists[index] = instanceListsLookup[meshId];
            index++;
        }

        isInitialized = true;
    }

    public void Dispose()
    {
        instanceDataSSBO?.Dispose();
        drawCommandBuffer?.Dispose();
        vertexPositionSSBO?.Dispose();
        indexBuffer?.Dispose();
        vao?.Dispose();
        shader?.Dispose();
    }

    public void BeginRender(Matrix4x4 viewProj)
    {
        this.viewProj = viewProj;

        // Clear last frame's instances
        for (int i = 0; i < instanceLists.Length; i++)
            instanceLists[i].Clear();
    }

    public unsafe void EndRender()
    {
        // Exit early if no instances to draw
        bool hasInstances = false;
        for (int i = 0; i < instanceLists.Length; i++)
        {
            if (instanceLists[i].Count > 0)
            {
                hasInstances = true;
                break;
            }
        }

        if (!hasInstances)
            return;

        BuildDrawCommandsAndInstanceData();

        if (triangleDrawCount + lineDrawCount == 0)
            return;

        GLState previousState = SaveGLState();
        SetupGLState();

        shader.Bind();
        shader.UploadMat4("uViewProj", viewProj);

        vertexPositionSSBO.Bind(VertexPositionBindingPoint);
        instanceDataSSBO.Bind(InstanceDataBindingPoint);
        vao.Bind();
        drawCommandBuffer.Bind();

        if (triangleDrawCount > 0)
        {
            glContext.MultiDrawElementsIndirect(PrimitiveType.Triangles, DrawElementsType.UnsignedInt, (void*)nint.Zero, (uint)triangleDrawCount, 0);
        }

        if (lineDrawCount > 0)
        {
            uint lineCommandOffset = (uint)(triangleDrawCount * sizeof(DrawElementsIndirectCommand));

            glContext.MultiDrawElementsIndirect(PrimitiveType.Lines, DrawElementsType.UnsignedInt, (void*)lineCommandOffset, (uint)lineDrawCount, 0);
        }

        // Reset state
        RestoreGLState(previousState);

        drawCommandBuffer.Unbind();
        instanceDataSSBO.Unbind();
        vertexPositionSSBO.Unbind();
        vao.Unbind();
        shader.Unbind();
    }

    private unsafe void BuildDrawCommandsAndInstanceData()
    {
        totalInstanceCount = 0;
        triangleDrawCount = 0;
        lineDrawCount = 0;

        int triangleWriteIndex = drawCommandsStartIndex;
        int lineWriteIndex = drawCommandsStartIndex + 1;

        Span<InstanceData> instanceDataBuffer = instanceDataSSBO.GetMappedSpan();

        for (int i = 0; i < meshInfos.Length; i++)
        {
            List<InstanceData> perMeshInstances = instanceLists[i];
            int instanceCount = perMeshInstances.Count;

            if (instanceCount == 0)
                continue;

            // Ensure we don't exceed capacity
            if (totalInstanceCount + instanceCount > MaxTotalInstances)
            {
                DebugDrawException.ThrowIf.IsTrue(true, "Exceeded max total instances in DebugDrawRenderer");
                break;
            }

            MeshInfo meshInfo = meshInfos[i];

            CollectionsMarshal.AsSpan(perMeshInstances)
                .CopyTo(instanceDataBuffer.Slice(totalInstanceCount, instanceCount));

            DrawElementsIndirectCommand command = new()
            {
                First = (uint)meshInfo.IndexBase,
                Count = (uint)meshInfo.IndexCount,
                InstanceCount = (uint)instanceCount,
                BaseVertex = meshInfo.VertexBase,
                BaseInstance = (uint)totalInstanceCount
            };

            // Add to appropriate array based on topology
            if (meshInfo.Topo is Topology.TriangleList)
            {
                DebugDrawException.ThrowIf.IsTrue(triangleWriteIndex < 0, "Triangle buffer overflow in DebugDrawRenderer");

                drawCommands[triangleWriteIndex--] = command;
                triangleDrawCount++;
            }
            else if (meshInfo.Topo is Topology.LineList)
            {
                DebugDrawException.ThrowIf.IsTrue(lineWriteIndex >= drawCommands.Length, "Line buffer overflow in DebugDrawRenderer");

                drawCommands[lineWriteIndex++] = command;
                lineDrawCount++;
            }

            totalInstanceCount += instanceCount;
        }

        drawCommandBuffer.Update(new ReadOnlySpan<DrawElementsIndirectCommand>(drawCommands, triangleWriteIndex + 1, triangleDrawCount + lineDrawCount));
    }

    private void SetupGLState()
    {
        glContext.Disable(GLEnum.CullFace);
        glContext.Enable(GLEnum.DepthTest);
        glContext.DepthFunc(DepthFunction.Lequal);
        glContext.Enable(GLEnum.Blend);
        glContext.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
    }

    private unsafe GLState SaveGLState()
    {
        bool cullFaceEnabled = glContext.IsEnabled(GLEnum.CullFace);
        bool depthTestEnabled = glContext.IsEnabled(GLEnum.DepthTest);

        int depthFunc = 0;
        glContext.GetInteger(GetPName.DepthFunc, &depthFunc);

        bool blendEnabled = glContext.IsEnabled(GLEnum.Blend);

        int blendSrc = 0, blendDst = 0;
        glContext.GetInteger(GetPName.BlendSrc, &blendSrc);
        glContext.GetInteger(GetPName.BlendDst, &blendDst);

        return new GLState
        {
            CullFaceEnabled = cullFaceEnabled,
            DepthTestEnabled = depthTestEnabled,
            DepthFunc = (DepthFunction)depthFunc,
            BlendEnabled = blendEnabled,
            BlendSrcFactor = (BlendingFactor)blendSrc,
            BlendDstFactor = (BlendingFactor)blendDst
        };
    }

    private void RestoreGLState(GLState state)
    {
        // Restore capabilities
        if (state.CullFaceEnabled)
            glContext.Enable(GLEnum.CullFace);
        else
            glContext.Disable(GLEnum.CullFace);

        if (state.DepthTestEnabled)
            glContext.Enable(GLEnum.DepthTest);
        else
            glContext.Disable(GLEnum.DepthTest);

        glContext.DepthFunc(state.DepthFunc);

        if (state.BlendEnabled)
            glContext.Enable(GLEnum.Blend);
        else
            glContext.Disable(GLEnum.Blend);

        glContext.BlendFunc(state.BlendSrcFactor, state.BlendDstFactor);
    }

    private void InitBuffers()
    {
        vertexPositionSSBO = new SSBO<TContext, Vector3>(glContext, CollectionsMarshal.AsSpan(packedVertices), BufferTargetARB.ShaderStorageBuffer, BufferStorageMask.None);
        indexBuffer = new GLBuffer<TContext, uint>(glContext, CollectionsMarshal.AsSpan(packedIndices), BufferTargetARB.ElementArrayBuffer, VertexBufferObjectUsage.StaticDraw);

        instanceDataSSBO = new PersistentMappedSSBO<TContext, InstanceData>(glContext, MaxTotalInstances);
        drawCommandBuffer = new GLBuffer<TContext, DrawElementsIndirectCommand>(glContext, BufferTargetARB.DrawIndirectBuffer, VertexBufferObjectUsage.DynamicDraw);

        vao = new VertexArray<TContext>(glContext);
        vao.BindElementBuffer(indexBuffer);
    }

    private void CreateShader()
    {
        const string vertexShader =
        @"
            #version 460 core

            // SSBO for vertex positions
            layout(std430, binding = 0) readonly buffer VertexPositionBuffer
            {
                float positions[];
            };

            // SSBO for instance data
            struct InstanceData
            {
                mat4 Model;
                uint Color;
            };

            layout(std430, binding = 1) readonly buffer InstanceBuffer
            {
                InstanceData instances[];
            };

            uniform mat4 uViewProj;

            out vec4 FragColor;
            
            void main()
            {
                uint vertexIndex = uint(gl_VertexID);
                uint baseIdx = vertexIndex * 3u;
                vec3 Position = vec3(positions[baseIdx], positions[baseIdx + 1u], positions[baseIdx + 2u]);

                uint instanceIndex = gl_BaseInstance + uint(gl_InstanceID);
                InstanceData instance = instances[instanceIndex];

                float r = float(bitfieldExtract(instance.Color, 0, 8)) / 255.0;
                float g = float(bitfieldExtract(instance.Color, 8, 8)) / 255.0;
                float b = float(bitfieldExtract(instance.Color, 16, 8)) / 255.0;
                float a = float(bitfieldExtract(instance.Color, 24, 8)) / 255.0;

                FragColor = vec4(r, g, b, a);

                gl_Position = uViewProj * instance.Model * vec4(Position, 1.0);
            }
        ";

        const string fragmentShader =
        @"
            #version 460 core

			layout(location = 0) out vec4 outColor;

            in vec4 FragColor;

            void main()
            {
                outColor = FragColor;
            }
        ";

        shader = new Shader<TContext>(glContext, "DebugDrawMeshes", vertexShader, fragmentShader);
    }

    private readonly struct GLState
    {
        public readonly bool CullFaceEnabled;
        public readonly bool DepthTestEnabled;
        public readonly DepthFunction DepthFunc;
        public readonly bool BlendEnabled;
        public readonly BlendingFactor BlendSrcFactor;
        public readonly BlendingFactor BlendDstFactor;
    }
}
