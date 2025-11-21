using System.Collections.Frozen;
using System.Numerics;
using System.Runtime.CompilerServices;
using DotNetElements.DebugDraw.Core.Graphics;
using DotNetElements.DebugDraw.Core.Primitives;

namespace DotNetElements.DebugDraw.Core;

public class DebugDrawRendererBase
{
    // Staging dictionaries for mesh and instance data setup
    private static Dictionary<int, MeshInfo> meshMapSetup = [];
    private static readonly Dictionary<int, List<InstanceData>> staticInstancesSetup = [];

    // CPU-side staging for mesh creation
    protected static List<Vector3> packedVertices = [];
    protected static List<uint> packedIndices = [];

    // Cached lists and lookup
    protected static int[] meshIds = null!;
    internal static MeshInfo[] meshInfos = null!;
    internal static List<InstanceData>[] instanceLists = null!;
    internal static FrozenDictionary<int, List<InstanceData>> instanceListsLookup = FrozenDictionary<int, List<InstanceData>>.Empty;

    protected static bool isInitialized = false;

    public static void RegisterMesh(int id, Topology topology, ReadOnlySpan<Vector3> vertices, ReadOnlySpan<uint> indices)
    {
        DebugDrawException.ThrowIf.IsTrue(isInitialized, "Cannot register new debug draw meshes after initialization.");
        DebugDrawException.ThrowIf.IsTrue(meshMapSetup.ContainsKey(id), $"Debug draw mesh with id {id} is already registered.");

        staticInstancesSetup[id] = new List<InstanceData>(10_000);

        int vertexBase = packedVertices.Count;
        packedVertices.AddRange(vertices);

        int indexBase = packedIndices.Count;
        packedIndices.AddRange(indices);

        meshMapSetup[id] = new MeshInfo(topology, vertexBase, vertices.Length, indexBase, indices.Length);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddInstance(int meshId, in Matrix4x4 model, uint color)
    {
        if (!instanceListsLookup.TryGetValue(meshId, out List<InstanceData>? instanceDataBuffer))
            throw new DebugDrawException("Invalid mesh/topology key in debug draw instance.");

        instanceDataBuffer.Add(new InstanceData(model, color));
    }

    protected static void InitPrimitives(int perMeshBufferCapacity)
    {
        foreach (int id in Enum.GetValues<PrimitiveTypeId>().Cast<int>())
            staticInstancesSetup[id] = new List<InstanceData>(perMeshBufferCapacity);

        PrimitiveRegistry primitives = MeshBuilder.BuildPrimitives();
        meshMapSetup = primitives.MeshMap;
        packedVertices = primitives.PackedVertices;
        packedIndices = primitives.PackedIndices;
    }

    protected static void InitCachedListsAndLookup()
    {
        instanceListsLookup = staticInstancesSetup.ToFrozenDictionary();

        int meshCount = meshMapSetup.Count;

        meshIds = new int[meshCount];
        meshInfos = new MeshInfo[meshCount];
        instanceLists = new List<InstanceData>[meshCount];

        int index = 0;
        foreach ((int meshId, MeshInfo meshInfo) in meshMapSetup)
        {
            meshIds[index] = meshId;
            meshInfos[index] = meshInfo;
            instanceLists[index] = instanceListsLookup[meshId];
            index++;
        }
    }
}