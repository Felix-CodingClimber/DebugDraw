using System.Numerics;
using DotNetElements.DebugRenderer.Core;
using DotNetElements.DebugRenderer.Core.Graphics;
using DotNetElements.DebugRenderer.Core.Primitives;

namespace DotNetElements.DebugRenderer.Tests;

public class DebugDrawRendererTests
{
    [Fact]
    public void BeginRender_ClearsInstanceLists()
    {
        MockGLContext glContext = new();
        using DebugDrawRenderer<MockGLContext> renderer = new(glContext);

        DebugDraw.Box(Vector3.Zero, Quaternion.Identity, 1f, 1f, 1f, DebugColor.White, wireframe: false);

        renderer.BeginRender(Matrix4x4.Identity);

        Assert.Empty(glContext.DrawCalls);

        renderer.EndRender();
    }

    [Fact]
    public void EndRender_WithNoInstances_DoesNotDraw()
    {
        MockGLContext glContext = new();
        using DebugDrawRenderer<MockGLContext> renderer = new(glContext);

        renderer.BeginRender(Matrix4x4.Identity);

        renderer.EndRender();

        Assert.Empty(glContext.DrawCalls);
    }

    [Fact]
    public void EndRender_WithTriangleInstances_GeneratesDrawCalls()
    {
        MockGLContext glContext = new();
        using DebugDrawRenderer<MockGLContext> renderer = new(glContext);

        renderer.BeginRender(Matrix4x4.Identity);

        DebugDraw.Box(Vector3.Zero, Quaternion.Identity, 1f, 1f, 1f, DebugColor.White, wireframe: false);

        renderer.EndRender();

        Assert.NotEmpty(glContext.DrawCalls);
        Assert.Contains(glContext.DrawCalls, drawCall => drawCall.Mode == GLConst.PrimitiveType_Triangles);
        Assert.Single(glContext.DrawCalls);
    }

    [Fact]
    public void EndRender_WithLineInstances_GeneratesDrawCalls()
    {
        MockGLContext glContext = new();
        using DebugDrawRenderer<MockGLContext> renderer = new(glContext);

        renderer.BeginRender(Matrix4x4.Identity);

        DebugDraw.Line(Vector3.Zero, Vector3.UnitX, DebugColor.Red);

        renderer.EndRender();

        Assert.NotEmpty(glContext.DrawCalls);
        Assert.Contains(glContext.DrawCalls, drawCall => drawCall.Mode == GLConst.PrimitiveType_Lines);
        Assert.Single(glContext.DrawCalls);
    }

    [Fact]
    public void EndRender_WithMixedTopologies_GeneratesSeparateDrawCalls()
    {
        MockGLContext glContext = new();
        using DebugDrawRenderer<MockGLContext> renderer = new(glContext);

        renderer.BeginRender(Matrix4x4.Identity);

        DebugDraw.Box(Vector3.Zero, Quaternion.Identity, 1f, 1f, 1f, DebugColor.White, wireframe: false);
        DebugDraw.Line(Vector3.Zero, Vector3.UnitX, DebugColor.Red);

        renderer.EndRender();

        Assert.Contains(glContext.DrawCalls, drawCall => drawCall.Mode == GLConst.PrimitiveType_Triangles);
        Assert.Contains(glContext.DrawCalls, drawCall => drawCall.Mode == GLConst.PrimitiveType_Lines);

        Assert.Equal(2, glContext.DrawCalls.Count);
    }
}