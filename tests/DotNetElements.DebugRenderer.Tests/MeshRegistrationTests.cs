using System.Numerics;
using DotNetElements.DebugRenderer.Core;
using DotNetElements.DebugRenderer.Core.Primitives;
using Xunit;

namespace DotNetElements.DebugRenderer.Tests;

public class MeshRegistrationTests
{
    [Fact]
    public void RegisterCustomMesh_BeforeInitialization_Succeeds()
    {
        // Arrange
        int customMeshId = 1000;
        Vector3[] vertices = [new(0, 0, 0), new(1, 0, 0), new(0, 1, 0)];
        uint[] indices = [0, 1, 2];

        // Act
        using var renderer = new DebugDrawRenderer<MockGLContext>(
            new MockGLContext(),
            onRegisterCustomMeshes: () =>
            {
                DebugDrawRendererBase.RegisterMesh(customMeshId, Topology.TriangleList, vertices, indices);
            });

        // Assert - can use the custom mesh
        DebugDrawRendererBase.AddInstance(customMeshId, Matrix4x4.Identity, DebugColor.White);
    }

    [Fact]
    public void RegisterMesh_AfterInitialization_ThrowsException()
    {
        // Arrange
        using var renderer = new DebugDrawRenderer<MockGLContext>(new MockGLContext());
        int customMeshId = 1000;
        Vector3[] vertices = [new(0, 0, 0), new(1, 0, 0), new(0, 1, 0)];
        uint[] indices = [0, 1, 2];

        // Act & Assert
        Assert.Throws<DebugDrawException>(() =>
        {
            DebugDrawRendererBase.RegisterMesh(customMeshId, Topology.TriangleList, vertices, indices);
        });
    }

    [Fact]
    public void AddInstance_InvalidMeshId_ThrowsException()
    {
        // Arrange
        using var renderer = new DebugDrawRenderer<MockGLContext>(new MockGLContext());
        int invalidMeshId = 99999;

        // Act & Assert
        Assert.Throws<DebugDrawException>(() =>
        {
            DebugDraw.
            DebugDrawRendererBase.AddInstance(invalidMeshId, Matrix4x4.Identity, DebugColor.White);
        });
    }
}