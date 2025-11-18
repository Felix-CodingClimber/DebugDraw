namespace DebugDraw.Core;

/// <summary>
/// Graphics backend abstraction for DebugDraw
/// </summary>
public interface IDebugDrawContext
{
    // Buffer operations
    uint CreateBuffer();
    void DeleteBuffer(uint buffer);
    void BindBuffer(uint target, uint buffer);
    void BindBufferBase(uint target, uint index, uint buffer);
    unsafe void BufferData(uint target, nuint size, void* data, uint usage);
    unsafe void BufferStorage(uint target, nuint size, void* data, uint flags);
    unsafe void* MapBufferRange(uint target, nint offset, nuint length, uint access);
    void UnmapBuffer(uint target);

    // Vertex array operations
    uint CreateVertexArray();
    void DeleteVertexArray(uint vao);
    void BindVertexArray(uint vao);

    // Shader operations
    uint CreateShader(uint type);
    void DeleteShader(uint shader);
    void ShaderSource(uint shader, string source);
    void CompileShader(uint shader);
    bool GetShaderCompileStatus(uint shader, out string infoLog);
    uint CreateProgram();
    void DeleteProgram(uint program);
    void AttachShader(uint program, uint shader);
    void LinkProgram(uint program);
    bool GetProgramLinkStatus(uint program, out string infoLog);
    void UseProgram(uint program);
    int GetUniformLocation(uint program, string name);
    unsafe void UniformMatrix4fv(int location, uint count, bool transpose, float* value);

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