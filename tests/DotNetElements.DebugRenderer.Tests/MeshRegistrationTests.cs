using System.Numerics;
using DotNetElements.DebugRenderer.Core;
using DotNetElements.DebugRenderer.Core.Primitives;

namespace DotNetElements.DebugRenderer.Tests;

public class MeshRegistrationTests
{
    [Fact]
    public void RegisterCustomMesh_BeforeInitialization_Succeeds()
    {
        int customMeshId = 1000;
        Vector3[] vertices = [new(0, 0, 0), new(1, 0, 0), new(0, 1, 0)];
        uint[] indices = [0, 1, 2];

        MockGLContext glContext = new();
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
        using DebugDrawRenderer<MockGLContext> renderer = new(new MockGLContext());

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
        using DebugDrawRenderer<MockGLContext> renderer = new(new MockGLContext());
        int invalidMeshId = 99999;

        Assert.Throws<DebugDrawException>(() =>
        {
            DebugDraw.CustomMesh(invalidMeshId, Matrix4x4.Identity, DebugColor.White);
        });
    }
}