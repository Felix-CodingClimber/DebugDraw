using System.Numerics;
using DotNetElements.DebugRenderer.Core;
using DotNetElements.DebugRenderer.Core.Primitives;

namespace DotNetElements.DebugRenderer.Tests;

public class PrimitiveDrawingTests
{
    private readonly MockGLContext mockContext;
    private readonly DebugDrawRenderer<MockGLContext> renderer;

    public PrimitiveDrawingTests()
    {
        mockContext = new MockGLContext();
        renderer = new DebugDrawRenderer<MockGLContext>(mockContext);
    }

    [Theory]
    [InlineData(0f, 0f, 0f)]
    [InlineData(1f, 2f, 3f)]
    [InlineData(-5f, 10f, -15f)]
    public void Box_VariousPositions_RendersSuccessfully(float x, float y, float z)
    {
        // Arrange
        renderer.BeginRender(Matrix4x4.Identity);

        // Act
        DebugDraw.Box(new Vector3(x, y, z), Quaternion.Identity, 1f, 1f, 1f, DebugColor.White, wireframe: false);
        renderer.EndRender();

        // Assert
        Assert.NotEmpty(mockContext.DrawCalls);
    }

    [Fact]
    public void Sphere_RendersSuccessfully()
    {
        // Arrange
        renderer.BeginRender(Matrix4x4.Identity);

        // Act
        DebugDraw.Sphere(Vector3.Zero, 1.0f, DebugColor.Red, wireframe: false);
        renderer.EndRender();

        // Assert
        Assert.NotEmpty(mockContext.DrawCalls);
    }

    [Fact]
    public void Line_RendersSuccessfully()
    {
        // Arrange
        renderer.BeginRender(Matrix4x4.Identity);

        // Act
        DebugDraw.Line(Vector3.Zero, Vector3.UnitY, DebugColor.Blue);
        renderer.EndRender();

        // Assert
        Assert.NotEmpty(mockContext.DrawCalls);
        Assert.Contains(mockContext.DrawCalls, dc => dc.Mode == 0x1); // GL_LINES
    }

    [Fact]
    public void Arrow_RendersSuccessfully()
    {
        // Arrange
        renderer.BeginRender(Matrix4x4.Identity);

        // Act
        DebugDraw.Arrow(Vector3.Zero, Vector3.UnitX, 1.0f, DebugColor.Green);
        renderer.EndRender();

        // Assert
        Assert.NotEmpty(mockContext.DrawCalls);
    }

    [Fact]
    public void Capsule_RendersSuccessfully()
    {
        // Arrange
        renderer.BeginRender(Matrix4x4.Identity);

        // Act
        DebugDraw.Capsule(Vector3.Zero, Vector3.UnitY, 0.5f, 2.0f, DebugColor.Cyan);
        renderer.EndRender();

        // Assert
        Assert.NotEmpty(mockContext.DrawCalls);
    }
}