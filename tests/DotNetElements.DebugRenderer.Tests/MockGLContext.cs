using System.Runtime.InteropServices;
using DotNetElements.DebugRenderer.Core;
using DotNetElements.DebugRenderer.Core.Graphics;

namespace DotNetElements.DebugRenderer.Tests;

/// <summary>
/// Mock OpenGL context for testing without actual GPU/OpenGL dependency
/// </summary>
public struct MockGLContext : IDebugDrawContext
{
    public Dictionary<uint, byte[]> Buffers { get; private init; }
    public Dictionary<uint, nint> MappedBuffers { get; private init; }
    public HashSet<uint> Shaders { get; private init; }
    public HashSet<uint> Programs { get; private init; }
    public HashSet<uint> VertexArrays { get; private init; }
    public Dictionary<uint, bool> Capabilities { get; private init; }
    public List<DrawCall> DrawCalls { get; private init; }

    private uint nextId;

    public MockGLContext()
    {
        Buffers = [];
        MappedBuffers = [];
        Shaders = [];
        Programs = [];
        VertexArrays = [];
        Capabilities = [];

        nextId = 1;

        DrawCalls = [];
    }

    public void CreateBuffers(uint n, out uint buffer)
    {
        buffer = nextId++;
        Buffers[buffer] = [];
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

        Buffers[buffer] = storage;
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

        Buffers[buffer] = storage;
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

        Buffers[buffer] = storage;
    }

    public readonly unsafe void NamedBufferSubData<T>(uint buffer, nint offset, nuint size, ReadOnlySpan<T> data)
        where T : unmanaged
    {
        if (!Buffers.TryGetValue(buffer, out byte[]? storage))
            throw new InvalidOperationException($"Buffer {buffer} not found");

        fixed (T* src = data)
        fixed (byte* dst = &storage[offset])
        {
            Buffer.MemoryCopy(src, dst, size, size);
        }
    }

    public readonly unsafe nint MapNamedBufferRange(uint buffer, nint offset, nuint length, uint access)
    {
        if (!Buffers.TryGetValue(buffer, out byte[]? storage))
            throw new InvalidOperationException($"Buffer {buffer} not found");

        nint ptr = Marshal.AllocHGlobal((int)length);
        MappedBuffers[buffer] = ptr;

        return ptr;
    }

    public readonly void UnmapNamedBuffer(uint buffer)
    {
        if (!MappedBuffers.TryGetValue(buffer, out nint ptr))
            throw new InvalidOperationException($"Buffer {buffer} is not mapped");

        Marshal.FreeHGlobal(ptr);
        MappedBuffers.Remove(buffer);
    }

    public readonly void DeleteBuffers(uint n, uint[] bufferIds)
    {
        foreach (uint id in bufferIds)
        {
            Buffers.Remove(id);

            if (!MappedBuffers.TryGetValue(id, out nint ptr))
                continue;

            Marshal.FreeHGlobal(ptr);
            MappedBuffers.Remove(id);
        }
    }

    public readonly void BindBufferBase(uint target, uint index, uint buffer) { }
    public readonly void BindBuffer(uint target, uint buffer) { }

    public void CreateVertexArrays(uint n, out uint array)
    {
        array = nextId++;
        VertexArrays.Add(array);
    }

    public readonly void DeleteVertexArrays(uint n, uint[] arrays)
    {
        foreach (uint id in arrays)
            VertexArrays.Remove(id);
    }

    public readonly void VertexArrayElementBuffer(uint vaobj, uint buffer) { }
    public readonly void BindVertexArray(uint vao) { }

    public uint CreateShader(uint type)
    {
        uint id = nextId++;
        Shaders.Add(id);

        return id;
    }

    public readonly void DeleteShader(uint shader) => Shaders.Remove(shader);
    public readonly void DetachShader(uint program, uint shader) { }
    public readonly void ShaderSource(uint shader, string source) { }
    public readonly void CompileShader(uint shader) { }
    public readonly void GetShader(uint shader, uint pname, out int param) => param = 1; // Success
    public readonly string GetShaderInfoLog(uint shader) => string.Empty;

    public uint CreateProgram()
    {
        uint id = nextId++;
        Programs.Add(id);

        return id;
    }

    public readonly void DeleteProgram(uint program) => Programs.Remove(program);
    public readonly void GetProgram(uint program, uint pname, out int param) => param = 1; // Success
    public readonly void LinkProgram(uint program) { }
    public readonly void AttachShader(uint program, uint shader) { }
    public readonly void UseProgram(uint program) { }
    public readonly string GetProgramInfoLog(uint program) => string.Empty;
    public readonly unsafe void UniformMatrix4fv(int location, uint count, bool transpose, float* value) { }
    public readonly void GetProgramInterface(uint program, uint programInterface, uint pname, out int param)
    {
        if (pname is GLConst.ProgramInterfacePName_ActiveResources)
            param = 1;
        else if (pname is GLConst.ProgramInterfacePName_MaxNameLength)
            param = "uViewProj".Length;
        else
            param = 0;
    }

    public readonly void GetProgramResource(uint program, uint programInterface, uint index, ReadOnlySpan<uint> properties, out uint length, Span<int> values)
    {
        length = 1;
        values[0] = -1;
    }

    public readonly void GetProgramResourceName(uint program, uint programInterface, uint index, uint bufSize, out uint length, out string name)
    {
        name = "uViewProj";
        length = (uint)name.Length;
    }

    public readonly unsafe void MultiDrawElementsIndirect(uint mode, uint type, void* indirect, uint drawcount, uint stride)
    {
        DrawCalls.Add(new DrawCall(mode, type, drawcount, stride));
    }

    public readonly void Enable(uint cap) => Capabilities[cap] = true;
    public readonly void Disable(uint cap) => Capabilities[cap] = false;
    public readonly bool IsEnabled(uint cap) => Capabilities.TryGetValue(cap, out bool enabled) && enabled;
    public readonly void DepthFunc(uint func) { }
    public readonly void BlendFunc(uint sfactor, uint dfactor) { }
    public readonly unsafe void GetIntegerv(uint pname, int* data)
    {
        if (data != null)
            *data = 0;
    }

    public record struct DrawCall(uint Mode, uint Type, uint DrawCount, uint Stride);
}