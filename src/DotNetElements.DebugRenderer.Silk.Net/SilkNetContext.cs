using System.Runtime.InteropServices;
using DotNetElements.DebugRenderer.Core;
using Silk.NET.OpenGL;

namespace DotNetElements.DebugRenderer.Silk.Net;

public readonly struct SilkNetContext : IDebugDrawContext
{
    private readonly GL gl;

    public SilkNetContext(GL gl)
    {
        this.gl = gl;
    }

    // Buffer operations
    public void CreateBuffers(uint n, out uint buffer) => gl.CreateBuffers(n, out buffer);

    public void NamedBufferStorage<T>(uint buffer, nuint size, ReadOnlySpan<T> data, uint usage)
        where T : unmanaged
    {
        gl.NamedBufferStorage(buffer, size, data, usage);
    }

    public unsafe void NamedBufferStorage(uint buffer, nuint size, void* data, uint usage) => gl.NamedBufferStorage(buffer, size, data, usage);

    public void NamedBufferData<T>(uint buffer, nuint size, ReadOnlySpan<T> data, uint usage)
         where T : unmanaged
    {
        gl.NamedBufferData(buffer, size, data, (VertexBufferObjectUsage)usage);
    }

    public void NamedBufferSubData<T>(uint buffer, nint offset, nuint size, ReadOnlySpan<T> data)
         where T : unmanaged
    {
        gl.NamedBufferSubData(buffer, offset, size, data);
    }

    public unsafe nint MapNamedBufferRange(uint buffer, nint offset, nuint length, uint access) => (nint)gl.MapNamedBufferRange(buffer, offset, length, access);
    public void UnmapNamedBuffer(uint buffer) => gl.UnmapNamedBuffer(buffer);
    public void DeleteBuffers(uint n, uint[] buffers) => gl.DeleteBuffers(n, buffers);
    public void BindBufferBase(uint target, uint index, uint buffer) => gl.BindBufferBase((BufferTargetARB)target, index, buffer);
    public void BindBuffer(uint target, uint buffer) => gl.BindBuffer((BufferTargetARB)target, buffer);

    // Vertex array operations
    public void CreateVertexArrays(uint n, out uint array) => gl.CreateVertexArrays(n, out array);
    public void DeleteVertexArrays(uint n, uint[] arrays) => gl.DeleteVertexArrays(n, arrays);
    public void VertexArrayElementBuffer(uint vaobj, uint buffer) => gl.VertexArrayElementBuffer(vaobj, buffer);
    public void BindVertexArray(uint vao) => gl.BindVertexArray(vao);

    // Shader operations
    public uint CreateShader(uint type) => gl.CreateShader((ShaderType)type);
    public void DeleteShader(uint shader) => gl.DeleteShader(shader);
    public void DetachShader(uint program, uint shader) => gl.DetachShader(program, shader);
    public void ShaderSource(uint shader, string source) => gl.ShaderSource(shader, source);
    public void CompileShader(uint shader) => gl.CompileShader(shader);
    public void GetShader(uint shader, uint pname, out int param) => gl.GetShader(shader, (ShaderParameterName)pname, out param);
    public string GetShaderInfoLog(uint shader) => gl.GetShaderInfoLog(shader);
    public uint CreateProgram() => gl.CreateProgram();
    public void DeleteProgram(uint program) => gl.DeleteProgram(program);
    public void GetProgram(uint program, uint pname, out int param) => gl.GetProgram(program, (ProgramPropertyARB)pname, out param);
    public void LinkProgram(uint program) => gl.LinkProgram(program);
    public void AttachShader(uint program, uint shader) => gl.AttachShader(program, shader);
    public void UseProgram(uint program) => gl.UseProgram(program);
    public string GetProgramInfoLog(uint program) => gl.GetProgramInfoLog(program);
    public unsafe void UniformMatrix4fv(int location, uint count, bool transpose, float* value) => gl.UniformMatrix4(location, count, transpose, value);
    public void GetProgramInterface(uint program, uint programInterface, uint pname, out int param)
        => gl.GetProgramInterface(program, (ProgramInterface)programInterface, (ProgramInterfacePName)pname, out param);
    public void GetProgramResource(uint program, uint programInterface, uint index, ReadOnlySpan<uint> properties, out uint length, Span<int> values) =>
        gl.GetProgramResource(program, (ProgramInterface)programInterface, index, MemoryMarshal.Cast<uint, ProgramResourceProperty>(properties), out length, values);
    public void GetProgramResourceName(uint program, uint programInterface, uint index, uint bufSize, out uint length, out string name)
        => gl.GetProgramResourceName(program, (ProgramInterface)programInterface, index, bufSize, out length, out name);

    // Drawing operations
    public unsafe void MultiDrawElementsIndirect(uint mode, uint type, void* indirect, uint drawcount, uint stride)
        => gl.MultiDrawElementsIndirect((PrimitiveType)mode, (DrawElementsType)type, indirect, drawcount, stride);

    // State management
    public void Enable(uint cap) => gl.Enable((EnableCap)cap);
    public void Disable(uint cap) => gl.Disable((EnableCap)cap);
    public bool IsEnabled(uint cap) => gl.IsEnabled((EnableCap)cap);
    public void DepthFunc(uint func) => gl.DepthFunc((DepthFunction)func);
    public void BlendFunc(uint sfactor, uint dfactor) => gl.BlendFunc((BlendingFactor)sfactor, (BlendingFactor)dfactor);
    public unsafe void GetIntegerv(uint pname, int* data) => gl.GetInteger((GetPName)pname, data);
}