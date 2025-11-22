using System.Numerics;
using DotNetElements.DebugRenderer.Core;
using DotNetElements.DebugRenderer.Core.Graphics;
using DotNetElements.DebugRenderer.Core.Primitives;
using DotNetElements.DebugRenderer.Tests.Mocks;
using DotNetElements.DebugRenderer.Tests.TestInfrastructure;

namespace DotNetElements.DebugRenderer.Tests;

public class DebugDrawRendererTests
{
    [Fact]
    public void BeginRender_ClearsInstanceLists()
    {
        GLContextState contextState = new();
        MockGLContext glContext = new(contextState);
        using DebugDrawRenderer<MockGLContext> renderer = new(glContext);

        DebugDraw.Box(Vector3.Zero, Quaternion.Identity, 1f, 1f, 1f, DebugColor.White, wireframe: false);

        renderer.BeginRender(Matrix4x4.Identity);

        Assert.Empty(contextState.DrawCalls);

        renderer.EndRender();
    }

    [Fact]
    public void EndRender_WithNoInstances_DoesNotDraw()
    {
        GLContextState contextState = new();
        MockGLContext glContext = new(contextState);
        using DebugDrawRenderer<MockGLContext> renderer = new(glContext);

        renderer.BeginRender(Matrix4x4.Identity);

        renderer.EndRender();

        Assert.Empty(contextState.DrawCalls);
    }

    [Fact]
    public void EndRender_WithTriangleInstances_GeneratesDrawCalls()
    {
        GLContextState contextState = new();
        MockGLContext glContext = new(contextState);
        using DebugDrawRenderer<MockGLContext> renderer = new(glContext);

        renderer.BeginRender(Matrix4x4.Identity);

        DebugDraw.Box(Vector3.Zero, Quaternion.Identity, 1f, 1f, 1f, DebugColor.White, wireframe: false);
        DebugDraw.Box(Vector3.Zero, Quaternion.Identity, 1f, 1f, 1f, DebugColor.Red, wireframe: false);

        renderer.EndRender();

        // Collect relevant information
        uint drawCommandsBufferId = DebugDrawRendererAccessor<MockGLContext>.GetDrawCommandBuffer(renderer).Id;
        contextState.Buffers.TryGetValue(drawCommandsBufferId, out byte[]? drawCommandsBuffer);

        Assert.NotNull(drawCommandsBuffer);

        DrawElementsIndirectCommand sourceCommand = MemoryHelper.ByteArrayToStruct<DrawElementsIndirectCommand>(drawCommandsBuffer);
        MeshInfo meshInfo = renderer.meshInfos[(int)PrimitiveTypeId.Box];

        Assert.Multiple(() =>
        {
            // Draw call
            Assert.Single(contextState.DrawCalls);
            Assert.Contains(contextState.DrawCalls, drawCall => drawCall.Mode is GLConst.PrimitiveType_Triangles && drawCall.DrawCount == 1);

            // Draw command
            Assert.Equal((uint)meshInfo.IndexCount, sourceCommand.Count);
            Assert.Equal(2u, sourceCommand.InstanceCount);
            Assert.Equal((uint)meshInfo.VertexBase, sourceCommand.First);
            Assert.Equal(meshInfo.IndexBase * sizeof(uint), sourceCommand.BaseVertex);
            Assert.Equal(0u, sourceCommand.BaseInstance);
        });
    }

    [Fact]
    public void EndRender_WithLineInstances_GeneratesDrawCalls()
    {
        GLContextState contextState = new();
        MockGLContext glContext = new(contextState);
        using DebugDrawRenderer<MockGLContext> renderer = new(glContext);

        renderer.BeginRender(Matrix4x4.Identity);

        DebugDraw.Line(Vector3.Zero, Vector3.UnitX, DebugColor.Red);
        DebugDraw.Line(Vector3.Zero, Vector3.UnitY, DebugColor.Red);

        renderer.EndRender();

        // Collect relevant information
        uint drawCommandsBufferId = DebugDrawRendererAccessor<MockGLContext>.GetDrawCommandBuffer(renderer).Id;
        contextState.Buffers.TryGetValue(drawCommandsBufferId, out byte[]? drawCommandsBuffer);

        Assert.NotNull(drawCommandsBuffer);

        DrawElementsIndirectCommand sourceCommand = MemoryHelper.ByteArrayToStruct<DrawElementsIndirectCommand>(drawCommandsBuffer);
        MeshInfo meshInfo = renderer.meshInfos[(int)PrimitiveTypeId.Line];

        Assert.Multiple(() =>
        {
            // Draw call
            Assert.Single(contextState.DrawCalls);
            Assert.Contains(contextState.DrawCalls, drawCall => drawCall.Mode is GLConst.PrimitiveType_Lines && drawCall.DrawCount == 1);

            // Draw command
            Assert.Equal((uint)meshInfo.IndexCount, sourceCommand.Count);
            Assert.Equal(2u, sourceCommand.InstanceCount);
            Assert.Equal((uint)meshInfo.IndexBase, sourceCommand.First);
            Assert.Equal(meshInfo.VertexBase, sourceCommand.BaseVertex);
            Assert.Equal(0u, sourceCommand.BaseInstance);
        });
    }

    [Fact]
    public unsafe void EndRender_WithMixedTopologies_GeneratesSeparateDrawCalls()
    {
        GLContextState contextState = new();
        MockGLContext glContext = new(contextState);
        using DebugDrawRenderer<MockGLContext> renderer = new(glContext);

        renderer.BeginRender(Matrix4x4.Identity);

        DebugDraw.Box(Vector3.Zero, Quaternion.Identity, 1f, 1f, 1f, DebugColor.White, wireframe: false);
        DebugDraw.Line(Vector3.Zero, Vector3.UnitX, DebugColor.Red);

        renderer.EndRender();

        // Collect relevant information
        uint drawCommandsBufferId = DebugDrawRendererAccessor<MockGLContext>.GetDrawCommandBuffer(renderer).Id;
        contextState.Buffers.TryGetValue(drawCommandsBufferId, out byte[]? drawCommandsBuffer);

        Assert.NotNull(drawCommandsBuffer);

        int commandSize = sizeof(DrawElementsIndirectCommand);

        DrawElementsIndirectCommand triangleCommand = MemoryHelper.ByteArrayToStruct<DrawElementsIndirectCommand>(drawCommandsBuffer.AsSpan().Slice(0, commandSize));
        DrawElementsIndirectCommand lineCommand = MemoryHelper.ByteArrayToStruct<DrawElementsIndirectCommand>(drawCommandsBuffer.AsSpan().Slice(commandSize, commandSize));

        MeshInfo triangleMeshInfo = renderer.meshInfos[(int)PrimitiveTypeId.Box];
        MeshInfo lineMeshInfo = renderer.meshInfos[(int)PrimitiveTypeId.Line];

        Assert.Multiple(() =>
        {
            // Draw call
            Assert.Equal(2, contextState.DrawCalls.Count);
            Assert.Contains(contextState.DrawCalls, drawCall => drawCall.Mode == GLConst.PrimitiveType_Triangles);
            Assert.Contains(contextState.DrawCalls, drawCall => drawCall.Mode == GLConst.PrimitiveType_Lines);

            // Triangle draw command
            Assert.Equal((uint)triangleMeshInfo.IndexCount, triangleCommand.Count);
            Assert.Equal(1u, triangleCommand.InstanceCount);
            Assert.Equal((uint)triangleMeshInfo.IndexBase, triangleCommand.First);
            Assert.Equal(triangleMeshInfo.VertexBase, triangleCommand.BaseVertex);
            Assert.Equal(0u, triangleCommand.BaseInstance);

            // Line draw command
            Assert.Equal((uint)lineMeshInfo.IndexCount, lineCommand.Count);
            Assert.Equal(1u, lineCommand.InstanceCount);
            Assert.Equal((uint)lineMeshInfo.IndexBase, lineCommand.First);
            Assert.Equal(lineMeshInfo.VertexBase, lineCommand.BaseVertex);
            Assert.Equal(1u, lineCommand.BaseInstance);
        });
    }

    [Fact]
    public void EndRender_UploadsValidInstanceData()
    {
        GLContextState contextState = new();
        MockGLContext glContext = new(contextState);
        using DebugDrawRenderer<MockGLContext> renderer = new(glContext);

        renderer.BeginRender(Matrix4x4.Identity);

        Matrix4x4 model =
            Matrix4x4.CreateScale(1f, 2f, 3f) *
            Matrix4x4.CreateFromQuaternion(Quaternion.Identity) *
            Matrix4x4.CreateTranslation(new Vector3(4f, 5f, 6f));

        uint color = DebugColor.Magenta;

        renderer.AddInstance((int)PrimitiveTypeId.Box, model, color);

        renderer.EndRender();

        // Collect relevant information
        PersistentMappedSSBO<MockGLContext, InstanceData> instanceDataSSBO = DebugDrawRendererAccessor<MockGLContext>.GetInstanceDataSSBO(renderer);

        Span<InstanceData> instanceDataBuffer = instanceDataSSBO.GetMappedSpan();

        InstanceData uploadedInstance = instanceDataBuffer[0];

        Assert.Multiple(() =>
        {
            // Instance data
            Assert.Equal(model, uploadedInstance.Model);
            Assert.Equal(color, uploadedInstance.Color);
        });
    }
}