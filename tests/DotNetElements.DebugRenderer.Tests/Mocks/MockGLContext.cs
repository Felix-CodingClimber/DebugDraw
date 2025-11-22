using System.Runtime.InteropServices;
using DotNetElements.DebugRenderer.Core;
using DotNetElements.DebugRenderer.Core.Graphics;

namespace DotNetElements.DebugRenderer.Tests.Mocks;

/// <summary>
/// Mock OpenGL context for testing without actual GPU/OpenGL dependency
/// </summary>
internal readonly struct MockGLContext : IDebugDrawContext
{
    private readonly GLContextState state;

    public MockGLContext(GLContextState state)
    {
        this.state = state;
    }

    public void CreateBuffers(uint n, out uint buffer)
    {
        buffer = state.NextBufferId++;
        state.Buffers[buffer] = [];
    }

    public unsafe void NamedBufferStorage<T>(uint buffer, nuint size, ReadOnlySpan<T> data, uint usage)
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

        state.Buffers[buffer] = storage;
    }

    public unsafe void NamedBufferStorage(uint buffer, nuint size, void* data, uint usage)
    {
        byte[] storage = new byte[size];

        fixed (byte* dst = storage)
        {
            Buffer.MemoryCopy(data, dst, size, size);
        }

        state.Buffers[buffer] = storage;
    }

    public unsafe void NamedBufferData<T>(uint buffer, nuint size, ReadOnlySpan<T> data, uint usage)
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

        state.Buffers[buffer] = storage;
    }

    public unsafe void NamedBufferSubData<T>(uint buffer, nint offset, nuint size, ReadOnlySpan<T> data)
        where T : unmanaged
    {
        if (!state.Buffers.TryGetValue(buffer, out byte[]? storage))
            throw new InvalidOperationException($"Buffer {buffer} not found");

        fixed (T* src = data)
        fixed (byte* dst = &storage[offset])
        {
            Buffer.MemoryCopy(src, dst, size, size);
        }
    }

    // Simulate mapping by allocating unmanaged memory
    // Note: This is different than real OpenGL behavior
    //       In OpenGL, mapping returns a pointer to buffer memory
    public unsafe nint MapNamedBufferRange(uint buffer, nint offset, nuint length, uint access)
    {
        if (!state.Buffers.ContainsKey(buffer))
            throw new InvalidOperationException($"Buffer {buffer} not found");

        nint ptr = Marshal.AllocHGlobal((int)length);
        state.MappedBuffers[buffer] = ptr;

        return ptr;
    }

    public void UnmapNamedBuffer(uint buffer)
    {
        if (!state.MappedBuffers.TryGetValue(buffer, out nint ptr))
            throw new InvalidOperationException($"Buffer {buffer} is not mapped");

        Marshal.FreeHGlobal(ptr);
        state.MappedBuffers.Remove(buffer);
    }

    public void DeleteBuffers(uint n, uint[] bufferIds)
    {
        foreach (uint id in bufferIds)
        {
            state.Buffers.Remove(id);

            if (!state.MappedBuffers.TryGetValue(id, out nint ptr))
                continue;

            Marshal.FreeHGlobal(ptr);
            state.MappedBuffers.Remove(id);
        }
    }

    public void BindBufferBase(uint target, uint index, uint buffer) { }
    public void BindBuffer(uint target, uint buffer) { }

    public void CreateVertexArrays(uint n, out uint array)
    {
        array = state.NextVertexArrayId++;
        state.VertexArrays.Add(array);
    }

    public void DeleteVertexArrays(uint n, uint[] arrays)
    {
        foreach (uint id in arrays)
            state.VertexArrays.Remove(id);
    }

    public void VertexArrayElementBuffer(uint vaobj, uint buffer) { }
    public void BindVertexArray(uint vao) { }

    public uint CreateShader(uint type)
    {
        uint id = state.NextShaderId++;
        state.Shaders.Add(id);

        return id;
    }

    public void DeleteShader(uint shader) => state.Shaders.Remove(shader);
    public void DetachShader(uint program, uint shader) { }
    public void ShaderSource(uint shader, string source) { }
    public void CompileShader(uint shader) { }
    public void GetShader(uint shader, uint pname, out int param) => param = 1; // Success
    public string GetShaderInfoLog(uint shader) => string.Empty;

    public uint CreateProgram()
    {
        uint id = state.NextProgramId++;
        state.Programs.Add(id);

        return id;
    }

    public void DeleteProgram(uint program) => state.Programs.Remove(program);
    public void GetProgram(uint program, uint pname, out int param) => param = 1; // Success
    public void LinkProgram(uint program) { }
    public void AttachShader(uint program, uint shader) { }
    public void UseProgram(uint program) { }
    public string GetProgramInfoLog(uint program) => string.Empty;
    public unsafe void UniformMatrix4fv(int location, uint count, bool transpose, float* value) { }
    public void GetProgramInterface(uint program, uint programInterface, uint pname, out int param)
    {
        if (pname is GLConst.ProgramInterfacePName_ActiveResources)
            param = 1;
        else if (pname is GLConst.ProgramInterfacePName_MaxNameLength)
            param = "uViewProj".Length;
        else
            param = 0;
    }

    public void GetProgramResource(uint program, uint programInterface, uint index, ReadOnlySpan<uint> properties, out uint length, Span<int> values)
    {
        length = 1;
        values[0] = -1;
    }

    public void GetProgramResourceName(uint program, uint programInterface, uint index, uint bufSize, out uint length, out string name)
    {
        name = "uViewProj";
        length = (uint)name.Length;
    }

    public unsafe void MultiDrawElementsIndirect(uint mode, uint type, void* indirect, uint drawcount, uint stride)
    {
        state.DrawCalls.Add(new DrawCall(mode, type, drawcount, stride));
    }

    public void Enable(uint cap) => state.Capabilities[cap] = true;
    public void Disable(uint cap) => state.Capabilities[cap] = false;
    public bool IsEnabled(uint cap) => state.Capabilities.TryGetValue(cap, out bool enabled) && enabled;
    public void DepthFunc(uint func) { }
    public void BlendFunc(uint sfactor, uint dfactor) { }
    public unsafe void GetIntegerv(uint pname, int* data)
    {
        if (data != null)
            *data = 0;
    }
}