using DebugDraw.Core;
using Silk.NET.OpenGL;

namespace DebugDraw.Graphics;

internal sealed class GLBuffer<TContext, T> : IDisposable
    where TContext : struct, IDebugDrawContext
    where T : unmanaged
{
	public readonly uint Id;

    public int Stride { get; private init; }

	public VertexBufferObjectUsage Usage { get; private init; }

	public BufferTargetARB BindingTarget { get; private init; }

	private bool hasData;
	private int capacity;

    private readonly TContext glContext;

	public unsafe GLBuffer(TContext glContext, BufferTargetARB bindingTarget, VertexBufferObjectUsage usage = VertexBufferObjectUsage.StaticDraw)
	{
        this.glContext = glContext;

        BindingTarget = bindingTarget;
		Usage = usage;
		Stride = sizeof(T);

        glContext.CreateBuffers(1, out Id);
	}

	public unsafe GLBuffer(TContext glContext, ReadOnlySpan<T> data, BufferTargetARB bindingTarget, VertexBufferObjectUsage usage = VertexBufferObjectUsage.StaticDraw)
	{
        this.glContext = glContext;

        BindingTarget = bindingTarget;
		Usage = usage;
		Stride = sizeof(T);

        glContext.CreateBuffers(1, out Id);
        glContext.NamedBufferData(Id, data, Usage);

		hasData = true;
		capacity = data.Length;
	}

	public void Dispose()
	{
        glContext.DeleteBuffers(1, in Id);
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
            glContext.NamedBufferData(Id, data, Usage);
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
