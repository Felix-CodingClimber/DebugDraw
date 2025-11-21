namespace DotNetElements.DebugRenderer.Core.Graphics;

internal sealed class PersistentMappedSSBO<TContext, T> : IDisposable
    where TContext : struct, IDebugDrawContext
    where T : unmanaged
{
    public readonly uint Id;

    private nint mappedPtr;
    private readonly int capacity;

    private readonly TContext glContext;

    public unsafe PersistentMappedSSBO(TContext glContext, int capacity)
    {
        this.glContext = glContext;
        this.capacity = capacity;

        glContext.CreateBuffers(1, out Id);

        uint storageFlags =
            GLConst.BufferStorageMask_MapWriteBit |
            GLConst.BufferStorageMask_MapPersistentBit |
            GLConst.BufferStorageMask_MapCoherentBit;

        glContext.NamedBufferStorage(Id, (nuint)(capacity * sizeof(T)), (void*)nint.Zero, storageFlags);

        uint accessFlags =
            GLConst.MapBufferAccessMask_WriteBit |
            GLConst.MapBufferAccessMask_PersistentBit |
            GLConst.MapBufferAccessMask_CoherentBit;

        mappedPtr = glContext.MapNamedBufferRange(Id, 0, (nuint)(capacity * sizeof(T)), accessFlags);

        if (mappedPtr == 0)
            throw new DebugDrawException("Failed to map SSBO buffer persistently");
    }

    public void Dispose()
    {
        glContext.UnmapNamedBuffer(Id);
        mappedPtr = 0;

        glContext.DeleteBuffers(1, [Id]);
    }

    /// <summary>
    /// Gets a span representing the persistently mapped buffer memory.
    /// This span is valid for the lifetime of the buffer.
    /// </summary>
    public unsafe Span<T> GetMappedSpan()
    {
        DebugDrawException.ThrowIf.IsTrue(mappedPtr == 0, "Can not access a disposed buffer");

        return new Span<T>(mappedPtr.ToPointer(), capacity);
    }

    /// <summary>
    /// Gets a slice of the mapped buffer starting at the specified offset.
    /// </summary>
    public unsafe Span<T> GetMappedSpan(int start, int length)
    {
        DebugDrawException.ThrowIf.IsTrue(mappedPtr == 0, "Can not access a disposed buffer");
        DebugDrawException.ThrowIf.IsTrue(start < 0 || length < 0 || start + length > capacity, "Invalid span bounds");

        return new Span<T>((mappedPtr + start * sizeof(T)).ToPointer(), length);
    }

    public void Bind(uint bindingPoint)
    {
        glContext.BindBufferBase(GLConst.BufferTargetARB_ShaderStorageBuffer, bindingPoint, Id);
    }

    public void Unbind()
    {
        glContext.BindBufferBase(GLConst.BufferTargetARB_ShaderStorageBuffer, 0, 0);
    }
}