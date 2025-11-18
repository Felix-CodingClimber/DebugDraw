using DebugDraw.Core;

namespace DebugDraw.Graphics;

internal sealed class VertexArray<TContext> : IDisposable
    where TContext : struct, IDebugDrawContext
{
    public readonly uint Id;

    private readonly TContext glContext;

    public VertexArray(TContext glContext)
    {
        this.glContext = glContext;

        glContext.CreateVertexArrays(1, out Id);
    }

    public void Dispose()
    {
        glContext.DeleteVertexArrays(1, in Id);
    }

    public void BindElementBuffer<T>(GLBuffer<TContext, T> buffer)
        where T : unmanaged
    {
        glContext.VertexArrayElementBuffer(Id, buffer.Id);
    }

    public void Bind()
    {
        glContext.BindVertexArray(Id);
    }

    public void Unbind()
    {
        glContext.BindVertexArray(0);
    }
}
