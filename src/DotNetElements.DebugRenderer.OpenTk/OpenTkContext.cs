using System.Runtime.InteropServices;
using DotNetElements.DebugRenderer.Core;
using OpenTK.Graphics.OpenGL4;

namespace DotNetElements.DebugRenderer.OpenTk;

public readonly struct OpenTkContext : IDebugDrawContext
{
    // Buffer operations
    public void CreateBuffers(uint n, out uint buffer) => GL.CreateBuffers((int)n, out buffer);

    public unsafe void NamedBufferStorage<T>(uint buffer, nuint size, ReadOnlySpan<T> data, uint usage)
        where T : unmanaged
    {
        fixed (T* dataPtr = data)
        {
            GL.NamedBufferStorage(buffer, (nint)size, (nint)dataPtr, (BufferStorageFlags)usage);
        }
    }

    public unsafe void NamedBufferStorage(uint buffer, nuint size, void* data, uint usage) => GL.NamedBufferStorage(buffer, (nint)size, (nint)data, (BufferStorageFlags)usage);

    public unsafe void NamedBufferData<T>(uint buffer, nuint size, ReadOnlySpan<T> data, uint usage)
         where T : unmanaged
    {
        fixed (T* dataPtr = data)
        {
            GL.NamedBufferData(buffer, (nint)size, (nint)dataPtr, (BufferUsageHint)usage);
        }
    }

    public unsafe void NamedBufferSubData<T>(uint buffer, nint offset, nuint size, ReadOnlySpan<T> data)
         where T : unmanaged
    {
        fixed (T* dataPtr = data)
        {
            GL.NamedBufferSubData(buffer, offset, (nint)size, (nint)dataPtr);
        }
    }

    public unsafe nint MapNamedBufferRange(uint buffer, nint offset, nuint length, uint access) => GL.MapNamedBufferRange(buffer, offset, (nint)length, (BufferAccessMask)access);
    public void UnmapNamedBuffer(uint buffer) => GL.UnmapNamedBuffer(buffer);
    public void DeleteBuffers(uint n, uint[] buffers) => GL.DeleteBuffers((int)n, buffers);
    public void BindBufferBase(uint target, uint index, uint buffer) => GL.BindBufferBase((BufferRangeTarget)target, index, buffer);
    public void BindBuffer(uint target, uint buffer) => GL.BindBuffer((BufferTarget)target, buffer);

    // Vertex array operations
    public void CreateVertexArrays(uint n, out uint array) => GL.CreateVertexArrays((int)n, out array);
    public void DeleteVertexArrays(uint n, uint[] arrays) => GL.DeleteVertexArrays((int)n, arrays);
    public void VertexArrayElementBuffer(uint vaobj, uint buffer) => GL.VertexArrayElementBuffer(vaobj, buffer);
    public void BindVertexArray(uint vao) => GL.BindVertexArray(vao);

    // Shader operations
    public uint CreateShader(uint type) => (uint)GL.CreateShader((ShaderType)type);
    public void DeleteShader(uint shader) => GL.DeleteShader(shader);
    public void DetachShader(uint program, uint shader) => GL.DetachShader(program, shader);
    public void ShaderSource(uint shader, string source) => GL.ShaderSource((int)shader, source);
    public void CompileShader(uint shader) => GL.CompileShader(shader);
    public void GetShader(uint shader, uint pname, out int param) => GL.GetShader(shader, (ShaderParameter)pname, out param);
    public string GetShaderInfoLog(uint shader) => GL.GetShaderInfoLog((int)shader);
    public uint CreateProgram() => (uint)GL.CreateProgram();
    public void DeleteProgram(uint program) => GL.DeleteProgram(program);
    public void GetProgram(uint program, uint pname, out int param) => GL.GetProgram(program, (GetProgramParameterName)pname, out param);
    public void LinkProgram(uint program) => GL.LinkProgram(program);
    public void AttachShader(uint program, uint shader) => GL.AttachShader(program, shader);
    public void UseProgram(uint program) => GL.UseProgram(program);
    public string GetProgramInfoLog(uint program) => GL.GetProgramInfoLog((int)program);
    public unsafe void UniformMatrix4fv(int location, uint count, bool transpose, float* value) => GL.UniformMatrix4(location, (int)count, transpose, value);
    public void GetProgramInterface(uint program, uint programInterface, uint pname, out int param)
        => GL.GetProgramInterface(program, (ProgramInterface)programInterface, (ProgramInterfaceParameter)pname, out param);

    public void GetProgramResource(uint program, uint programInterface, uint index, ReadOnlySpan<uint> properties, out uint length, Span<int> values)
    {
        ProgramProperty[] props = MemoryMarshal.Cast<uint, ProgramProperty>(properties).ToArray();

        int[] results = new int[values.Length];

        GL.GetProgramResource((int)program, (ProgramInterface)programInterface, (int)index, properties.Length, props, results.Length, out int lengthResult, results);

        length = (uint)lengthResult;
        results.CopyTo(values);
    }

    public void GetProgramResourceName(uint program, uint programInterface, uint index, uint bufSize, out uint length, out string name)
    {
        GL.GetProgramResourceName(program, (ProgramInterface)programInterface, index, (int)bufSize, out int lengthResult, out name);

        length = (uint)lengthResult;
    }

    // Drawing operations
    public unsafe void MultiDrawElementsIndirect(uint mode, uint type, void* indirect, uint drawcount, uint stride)
        => GL.MultiDrawElementsIndirect((PrimitiveType)mode, (DrawElementsType)type, (nint)indirect, (int)drawcount, (int)stride);

    // State management
    public void Enable(uint cap) => GL.Enable((EnableCap)cap);
    public void Disable(uint cap) => GL.Disable((EnableCap)cap);
    public bool IsEnabled(uint cap) => GL.IsEnabled((EnableCap)cap);
    public void DepthFunc(uint func) => GL.DepthFunc((DepthFunction)func);
    public void BlendFunc(uint sfactor, uint dfactor) => GL.BlendFunc((BlendingFactor)sfactor, (BlendingFactor)dfactor);
    public unsafe void GetIntegerv(uint pname, int* data) => GL.GetInteger((GetPName)pname, data);
}