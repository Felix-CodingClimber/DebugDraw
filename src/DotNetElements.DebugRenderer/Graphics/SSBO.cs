using DotNetElements.DebugRenderer.Core;

namespace DotNetElements.DebugRenderer.Core.Graphics;

internal sealed class SSBO<TContext, T> : IDisposable
    where TContext : struct, IDebugDrawContext
    where T : unmanaged
{
    public readonly uint Id;

    public int Stride { get; private init; }

    public uint Usage { get; private init; }

    public uint BindingTarget { get; private init; }

    private readonly TContext glContext;

    public unsafe SSBO(TContext glContext, ReadOnlySpan<T> data, uint bindingTarget, uint usage)
    {
        this.glContext = glContext;

        BindingTarget = bindingTarget;
        Usage = usage;
        Stride = sizeof(T);

        glContext.CreateBuffers(1, out Id);
        glContext.NamedBufferStorage(Id, (nuint)(data.Length * Stride), data, usage);
    }

    public void Dispose()
    {
        glContext.DeleteBuffers(1, [Id]);
    }

    public void Bind(uint bindingPoint)
    {
        glContext.BindBufferBase(BindingTarget, bindingPoint, Id);
    }

    public void Unbind()
    {
        glContext.BindBufferBase(BindingTarget, 0, 0);
    }
}