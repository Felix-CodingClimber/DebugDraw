using DotNetElements.DebugRenderer.Core;

namespace DotNetElements.DebugRenderer.Core.Graphics;

internal sealed class GLBuffer<TContext, T> : IDisposable
    where TContext : struct, IDebugDrawContext
    where T : unmanaged
{
    public readonly uint Id;

    public int Stride { get; private init; }

    public uint Usage { get; private init; }

    public uint BindingTarget { get; private init; }

    private bool hasData;
    private int capacity;

    private readonly TContext glContext;

    public unsafe GLBuffer(TContext glContext, uint bindingTarget, uint usage)
    {
        this.glContext = glContext;

        BindingTarget = bindingTarget;
        Usage = usage;
        Stride = sizeof(T);

        glContext.CreateBuffers(1, out Id);
    }

    public unsafe GLBuffer(TContext glContext, ReadOnlySpan<T> data, uint bindingTarget, uint usage)
    {
        this.glContext = glContext;

        BindingTarget = bindingTarget;
        Usage = usage;
        Stride = sizeof(T);

        glContext.CreateBuffers(1, out Id);
        glContext.NamedBufferData(Id, (nuint)(data.Length * Stride), data, Usage);

        hasData = true;
        capacity = data.Length;
    }

    public void Dispose()
    {
        glContext.DeleteBuffers(1, [Id]);
    }

    public void Update(ReadOnlySpan<T> data)
    {
        int newCapacity = data.Length;

        if (hasData && newCapacity <= capacity)
        {
            glContext.NamedBufferSubData(Id, 0, (nuint)(data.Length * Stride), data);
        }
        else
        {
            glContext.NamedBufferData(Id, (nuint)(data.Length * Stride), data, Usage);
            hasData = true;
            capacity = newCapacity;
        }
    }

    public void Bind()
    {
        glContext.BindBuffer(BindingTarget, Id);
    }

    public void Unbind()
    {
        glContext.BindBuffer(BindingTarget, 0);
    }
}