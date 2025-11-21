namespace DotNetElements.DebugRenderer.Core;

/// <summary>
/// Graphics backend abstraction for DebugDraw
/// </summary>
public interface IDebugDrawContext
{
    // Buffer operations
    void CreateBuffers(uint n, out uint buffer);
    void NamedBufferStorage<T>(uint buffer, nuint size, ReadOnlySpan<T> data, uint usage)
         where T : unmanaged;
    unsafe void NamedBufferStorage(uint buffer, nuint size, void* data, uint usage);
    void NamedBufferData<T>(uint buffer, nuint size, ReadOnlySpan<T> data, uint usage)
         where T : unmanaged;
    void NamedBufferSubData<T>(uint buffer, nint offset, nuint size, ReadOnlySpan<T> data)
         where T : unmanaged;
    nint MapNamedBufferRange(uint buffer, nint offset, nuint length, uint access);
    void UnmapNamedBuffer(uint buffer);
    void DeleteBuffers(uint n, uint[] buffers);
    void BindBufferBase(uint target, uint index, uint buffer);
    void BindBuffer(uint target, uint buffer);

    // Vertex array operations
    void CreateVertexArrays(uint n, out uint array);
    void DeleteVertexArrays(uint n, uint[] arrays);
    void VertexArrayElementBuffer(uint vaobj, uint buffer);
    void BindVertexArray(uint vao);

    // Shader operations
    uint CreateShader(uint type);
    void DeleteShader(uint shader);
    void DetachShader(uint program, uint shader);
    void ShaderSource(uint shader, string source);
    void CompileShader(uint shader);
    void GetShader(uint shader, uint pname, out int param);
    string GetShaderInfoLog(uint shader);
    uint CreateProgram();
    void DeleteProgram(uint program);
    void GetProgram(uint program, uint pname, out int param);
    void LinkProgram(uint program);
    void AttachShader(uint program, uint shader);
    void UseProgram(uint program);
    string GetProgramInfoLog(uint program);
    unsafe void UniformMatrix4fv(int location, uint count, bool transpose, float* value);
    void GetProgramInterface(uint program, uint programInterface, uint pname, out int param);
    void GetProgramResource(uint program, uint programInterface, uint index, ReadOnlySpan<uint> properties, out uint length, Span<int> values);
    void GetProgramResourceName(uint program, uint programInterface, uint index, uint bufSize, out uint length, out string name);

    // Drawing operations
    unsafe void MultiDrawElementsIndirect(uint mode, uint type, void* indirect, uint drawcount, uint stride);

    // State management
    void Enable(uint cap);
    void Disable(uint cap);
    bool IsEnabled(uint cap);
    void DepthFunc(uint func);
    void BlendFunc(uint sfactor, uint dfactor);
    unsafe void GetIntegerv(uint pname, int* data);
}