using System.Runtime.InteropServices;
using DotNetElements.DebugRenderer.Core;

namespace DotNetElements.DebugRenderer.Tests;

/// <summary>
/// Mock OpenGL context for testing without actual GPU/OpenGL dependency
/// </summary>
public struct MockGLContext : IDebugDrawContext
{
    private readonly Dictionary<uint, byte[]> buffers;
    private readonly Dictionary<uint, nint> mappedBuffers;
    private readonly HashSet<uint> shaders;
    private readonly HashSet<uint> programs;
    private readonly HashSet<uint> vertexArrays;
    private readonly Dictionary<uint, bool> capabilities;

    private uint nextId;

    public List<DrawCall> DrawCalls { get; }

    public MockGLContext()
    {
        buffers = [];
        mappedBuffers = [];
        shaders = [];
        programs = [];
        vertexArrays = [];
        capabilities = [];

        nextId = 1;

        DrawCalls = [];
    }

    public void CreateBuffers(uint n, out uint buffer)
    {
        buffer = nextId++;
        buffers[buffer] = [];
    }

    public readonly unsafe void NamedBufferStorage<T>(uint buffer, nuint size, ReadOnlySpan<T> data, uint usage)
        where T : unmanaged
    {
        if (data.IsEmpty)
            return;

        byte[] storage = new byte[size];

        fixed (T* src = data)
        fixed (byte* dst = storage)
        {
            Buffer.MemoryCopy(src, dst, size, (nuint)(data.Length * sizeof(T)));
        }

        buffers[buffer] = storage;
    }

    public readonly unsafe void NamedBufferStorage(uint buffer, nuint size, void* data, uint usage)
    {
        byte[] storage = new byte[size];

        if (data is null)
            return;

        fixed (byte* dst = storage)
        {
            Buffer.MemoryCopy(data, dst, size, size);
        }

        buffers[buffer] = storage;
    }

    public readonly unsafe void NamedBufferData<T>(uint buffer, nuint size, ReadOnlySpan<T> data, uint usage)
        where T : unmanaged
    {
        byte[] storage = new byte[size];

        if (data.IsEmpty)
            return;

        fixed (T* src = data)
        fixed (byte* dst = storage)
        {
            Buffer.MemoryCopy(src, dst, size, (nuint)(data.Length * sizeof(T)));
        }

        buffers[buffer] = storage;
    }

    public readonly unsafe void NamedBufferSubData<T>(uint buffer, nint offset, nuint size, ReadOnlySpan<T> data)
        where T : unmanaged
    {
        if (!buffers.TryGetValue(buffer, out byte[]? storage))
            throw new InvalidOperationException($"Buffer {buffer} not found");

        fixed (T* src = data)
        fixed (byte* dst = &storage[offset])
        {
            Buffer.MemoryCopy(src, dst, size, size);
        }
    }

    public readonly unsafe nint MapNamedBufferRange(uint buffer, nint offset, nuint length, uint access)
    {
        if (!buffers.TryGetValue(buffer, out byte[]? storage))
            throw new InvalidOperationException($"Buffer {buffer} not found");

        nint ptr = Marshal.AllocHGlobal((int)length);
        mappedBuffers[buffer] = ptr;

        return ptr;
    }

    public readonly void UnmapNamedBuffer(uint buffer)
    {
        if (!mappedBuffers.TryGetValue(buffer, out nint ptr))
            throw new InvalidOperationException($"Buffer {buffer} is not mapped");

        Marshal.FreeHGlobal(ptr);
        mappedBuffers.Remove(buffer);
    }

    public readonly void DeleteBuffers(uint n, uint[] bufferIds)
    {
        foreach (uint id in bufferIds)
        {
            buffers.Remove(id);

            if (!mappedBuffers.TryGetValue(id, out nint ptr))
                continue;

            Marshal.FreeHGlobal(ptr);
            mappedBuffers.Remove(id);
        }
    }

    public readonly void BindBufferBase(uint target, uint index, uint buffer) { }
    public readonly void BindBuffer(uint target, uint buffer) { }

    public void CreateVertexArrays(uint n, out uint array)
    {
        array = nextId++;
        vertexArrays.Add(array);
    }

    public readonly void DeleteVertexArrays(uint n, uint[] arrays)
    {
        foreach (uint id in arrays)
            vertexArrays.Remove(id);
    }

    public readonly void VertexArrayElementBuffer(uint vaobj, uint buffer) { }
    public readonly void BindVertexArray(uint vao) { }

    public uint CreateShader(uint type)
    {
        uint id = nextId++;
        shaders.Add(id);

        return id;
    }

    public readonly void DeleteShader(uint shader) => shaders.Remove(shader);
    public readonly void DetachShader(uint program, uint shader) { }
    public readonly void ShaderSource(uint shader, string source) { }
    public readonly void CompileShader(uint shader) { }
    public readonly void GetShader(uint shader, uint pname, out int param) => param = 1; // Success
    public readonly string GetShaderInfoLog(uint shader) => string.Empty;

    public uint CreateProgram()
    {
        uint id = nextId++;
        programs.Add(id);

        return id;
    }

    public readonly void DeleteProgram(uint program) => programs.Remove(program);
    public readonly void GetProgram(uint program, uint pname, out int param) => param = 1; // Success
    public readonly void LinkProgram(uint program) { }
    public readonly void AttachShader(uint program, uint shader) { }
    public readonly void UseProgram(uint program) { }
    public readonly string GetProgramInfoLog(uint program) => string.Empty;
    public readonly unsafe void UniformMatrix4fv(int location, uint count, bool transpose, float* value) { }
    public readonly void GetProgramInterface(uint program, uint programInterface, uint pname, out int param) => param = 0;
    
    public readonly void GetProgramResource(uint program, uint programInterface, uint index, ReadOnlySpan<uint> properties, out uint length, Span<int> values)
    {
        length = 0;
        values.Clear();
    }

    public readonly void GetProgramResourceName(uint program, uint programInterface, uint index, uint bufSize, out uint length, out string name)
    {
        length = 0;
        name = string.Empty;
    }

    public readonly unsafe void MultiDrawElementsIndirect(uint mode, uint type, void* indirect, uint drawcount, uint stride)
    {
        DrawCalls.Add(new DrawCall(mode, type, drawcount, stride));
    }

    public readonly void Enable(uint cap) => capabilities[cap] = true;
    public readonly void Disable(uint cap) => capabilities[cap] = false;
    public readonly bool IsEnabled(uint cap) => capabilities.TryGetValue(cap, out bool enabled) && enabled;
    public readonly void DepthFunc(uint func) { }
    public readonly void BlendFunc(uint sfactor, uint dfactor) { }
    public readonly unsafe void GetIntegerv(uint pname, int* data)
    {
        if (data != null)
            *data = 0;
    }

    public record struct DrawCall(uint Mode, uint Type, uint DrawCount, uint Stride);
}