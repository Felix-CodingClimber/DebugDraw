using System.Numerics;
using System.Runtime.CompilerServices;
using DotNetElements.DebugRenderer.Core;
using DotNetElements.DebugRenderer.Core.Graphics;

namespace DotNetElements.DebugRenderer.Tests.TestHelpers;

internal static class DebugDrawRendererAccessor<TContext>
    where TContext : struct, IDebugDrawContext
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "drawCommandBuffer")]
    public extern static ref GLBuffer<TContext, DrawElementsIndirectCommand> GetDrawCommandBuffer(DebugDrawRenderer<TContext> @this);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "vertexPositionSSBO")]
    public extern static ref SSBO<TContext, Vector3> GetVertexPositionSSBO(DebugDrawRenderer<TContext> @this);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "indexBuffer")]
    public extern static ref GLBuffer<TContext, uint> GetIndexBuffer(DebugDrawRenderer<TContext> @this);
}
