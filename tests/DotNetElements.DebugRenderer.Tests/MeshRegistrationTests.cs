using System.Numerics;
using DotNetElements.DebugRenderer.Core;
using DotNetElements.DebugRenderer.Core.Primitives;
using DotNetElements.DebugRenderer.Tests.Mocks;

namespace DotNetElements.DebugRenderer.Tests;

public class MeshRegistrationTests
{
    [Fact]
    public void RegisterCustomMesh_BeforeInitialization_Succeeds()
    {
        int customMeshId = 1000;
        Vector3[] vertices = [new(0, 0, 0), new(1, 0, 0), new(0, 1, 0)];
        uint[] indices = [0, 1, 2];

        GLContextState contextState = new();
        MockGLContext glContext = new(contextState);
        using DebugDrawRenderer<MockGLContext> renderer = new(
            glContext,
            onRegisterCustomMeshes: () =>
            {
                DebugDraw.RegisterCustomMesh(customMeshId, Topology.TriangleList, vertices, indices);
            });

        DebugDraw.CustomMesh(customMeshId, Matrix4x4.Identity, DebugColor.White);
    }

    [Fact]
    public void RegisterCustomMesh_AfterInitialization_ThrowsException()
    {
        using DebugDrawRenderer<MockGLContext> renderer = new(new MockGLContext(new GLContextState()));

        int customMeshId = 1000;
        Vector3[] vertices = [new(0, 0, 0), new(1, 0, 0), new(0, 1, 0)];
        uint[] indices = [0, 1, 2];

        Assert.Throws<DebugDrawException>(() =>
        {
            DebugDraw.RegisterCustomMesh(customMeshId, Topology.TriangleList, vertices, indices);
        });
    }

    [Fact]
    public void DrawCustomMesh_InvalidMeshId_ThrowsException()
    {
        using DebugDrawRenderer<MockGLContext> renderer = new(new MockGLContext(new GLContextState()));
        int invalidMeshId = 99999;

        Assert.Throws<DebugDrawException>(() =>
        {
            DebugDraw.CustomMesh(invalidMeshId, Matrix4x4.Identity, DebugColor.White);
        });
    }
}