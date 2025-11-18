using DebugDraw.Core;
using Silk.NET.OpenGL;

namespace DebugDraw.Graphics;

// todo check how this is different to GLBuffer<T> in VoxelGame.Engine.Graphics.Core
// check if we can unify them
internal sealed class SSBO<TContext, T> : IDisposable
    where TContext : struct, IDebugDrawContext
    where T : unmanaged
{
	public readonly uint Id;

    public int Stride { get; private init; }

	public BufferStorageMask Usage { get; private init; }

	public BufferTargetARB BindingTarget { get; private init; }

    private readonly TContext glContext;

	public unsafe SSBO(TContext glContext, ReadOnlySpan<T> data, BufferTargetARB bindingTarget, BufferStorageMask usage = BufferStorageMask.DynamicStorageBit)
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
        glContext.DeleteBuffers(1, in Id);
	}

	public void Update(ReadOnlySpan<T> data)
	{
        glContext.NamedBufferSubData(Id, 0, (nuint)(data.Length * Stride), data);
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
