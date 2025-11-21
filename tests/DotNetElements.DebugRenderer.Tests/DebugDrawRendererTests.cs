using System.Numerics;
using DotNetElements.DebugRenderer.Core;
using DotNetElements.DebugRenderer.Core.Primitives;
using Xunit;

namespace DotNetElements.DebugRenderer.Tests;

public class DebugDrawRendererTests : IDisposable
{
    private readonly MockGLContext mockContext;
    private readonly DebugDrawRenderer<MockGLContext> renderer;

    public DebugDrawRendererTests()
    {
        mockContext = new MockGLContext();
        renderer = new DebugDrawRenderer<MockGLContext>(mockContext);
    }

    public void Dispose()
    {
        renderer.Dispose();
    }

    [Fact]
    public void Constructor_InitializesSuccessfully()
    {
        // Arrange & Act
        using var testRenderer = new DebugDrawRenderer<MockGLContext>(new MockGLContext());

        // Assert - no exceptions thrown
        Assert.NotNull(testRenderer);
    }

    [Fact]
    public void BeginRender_ClearsInstanceLists()
    {
        // Arrange
        Matrix4x4 viewProj = Matrix4x4.Identity;
        DebugDraw.Box(Vector3.Zero, Quaternion.Identity, 1f, 1f, 1f, DebugColor.White, wireframe: false);

        // Act
        renderer.BeginRender(viewProj);
        renderer.EndRender();

        mockContext.DrawCalls.Clear();

        // New frame - instances should be cleared
        renderer.BeginRender(viewProj);
        renderer.EndRender();

        // Assert - no draw calls since instances were cleared
        Assert.Empty(mockContext.DrawCalls);
    }

    [Fact]
    public void EndRender_WithNoInstances_DoesNotDraw()
    {
        // Arrange
        renderer.BeginRender(Matrix4x4.Identity);

        // Act
        renderer.EndRender();

        // Assert
        Assert.Empty(mockContext.DrawCalls);
    }

    [Fact]
    public void EndRender_WithTriangleInstances_GeneratesDrawCalls()
    {
        // Arrange
        renderer.BeginRender(Matrix4x4.Identity);
        DebugDraw.Box(Vector3.Zero, Quaternion.Identity, 1f, 1f, 1f, DebugColor.White, wireframe: false);

        // Act
        renderer.EndRender();

        // Assert
        Assert.NotEmpty(mockContext.DrawCalls);
        Assert.Contains(mockContext.DrawCalls, dc => dc.Mode == 0x4); // GL_TRIANGLES
    }

    [Fact]
    public void EndRender_WithLineInstances_GeneratesDrawCalls()
    {
        // Arrange
        renderer.BeginRender(Matrix4x4.Identity);
        DebugDraw.Line(Vector3.Zero, Vector3.UnitX, DebugColor.Red);

        // Act
        renderer.EndRender();

        // Assert
        Assert.NotEmpty(mockContext.DrawCalls);
        Assert.Contains(mockContext.DrawCalls, dc => dc.Mode == 0x1); // GL_LINES
    }

    [Fact]
    public void EndRender_WithMixedTopologies_GeneratesSeparateDrawCalls()
    {
        // Arrange
        renderer.BeginRender(Matrix4x4.Identity);
        DebugDraw.Box(Vector3.Zero, Quaternion.Identity, 1f, 1f, 1f, DebugColor.White, wireframe: false);
        DebugDraw.Line(Vector3.Zero, Vector3.UnitX, DebugColor.Red);

        // Act
        renderer.EndRender();

        // Assert - should have both triangle and line draw calls
        Assert.Contains(mockContext.DrawCalls, dc => dc.Mode == 0x4); // GL_TRIANGLES
        Assert.Contains(mockContext.DrawCalls, dc => dc.Mode == 0x1); // GL_LINES
    }

    [Fact]
    public void MultipleInstances_SameMesh_BatchedCorrectly()
    {
        // Arrange
        renderer.BeginRender(Matrix4x4.Identity);

        // Add multiple boxes
        for (int i = 0; i < 10; i++)
        {
            DebugDraw.Box(new Vector3(i, 0, 0), Quaternion.Identity, 1f, 1f, 1f, DebugColor.White, wireframe: false);
        }

        // Act
        renderer.EndRender();

        // Assert
        Assert.NotEmpty(mockContext.DrawCalls);
    }

    [Fact]
    public void Dispose_CanBeCalledMultipleTimes()
    {
        // Arrange
        var testRenderer = new DebugDrawRenderer<MockGLContext>(new MockGLContext());

        // Act & Assert - should not throw
        testRenderer.Dispose();
        testRenderer.Dispose();
    }
}