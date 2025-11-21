using System.Numerics;
using DotNetElements.DebugDraw.Core;

namespace DotNetElements.DebugRenderer.Core.Graphics;

internal sealed class Shader<TContext> : IDisposable
    where TContext : struct, IDebugDrawContext
{
    public string Name { get; private init; }

    private uint rendererID;
    private readonly Dictionary<string, int> uniformLocations = [];

    private readonly TContext glContext;

    public Shader(TContext glContext, string name, string vertexSrc, string fragmentSrc)
    {
        this.glContext = glContext;
        Name = name;

        Compile(new Dictionary<uint, string>() { { GLConst.ShaderType_VertexShader, vertexSrc }, { GLConst.ShaderType_FragmentShader, fragmentSrc } });

        if (!QueryUniforms())
        {
            Dispose();
            throw new DebugDrawException($"Failed to read uniforms from shader '{name}' from source");
        }
    }

    public void Dispose()
    {
        glContext.DeleteProgram(rendererID);
    }

    private void Compile(Dictionary<uint, string> shaders)
    {
        uint[] shaderIDs = new uint[shaders.Count];
        int shaderIndex = 0;

        foreach (KeyValuePair<uint, string> shader in shaders)
        {
            uint shaderID = glContext.CreateShader(shader.Key);
            glContext.ShaderSource(shaderID, shader.Value);
            glContext.CompileShader(shaderID);

            if (!IsShaderCompiled(shaderID, shader.Key.ToString(), out string? compileInfoLog))
            {
                glContext.DeleteShader(shaderID);
                throw new DebugDrawException($"Failed to compile {shader.Key} for shader '{Name}':\n{compileInfoLog}");
            }
            else
            {
                shaderIDs[shaderIndex] = shaderID;
            }

            shaderIndex++;
        }

        // Create & link program
        rendererID = glContext.CreateProgram();

        foreach (uint shaderID in shaderIDs)
            glContext.AttachShader(rendererID, shaderID);

        glContext.LinkProgram(rendererID);

        if (!IsProgramLinked(rendererID, out string? linkInfoLog))
        {
            glContext.DeleteProgram(rendererID);

            foreach (uint shaderID in shaderIDs)
                glContext.DeleteShader(shaderID);

            throw new DebugDrawException($"Failed to link shader program '{Name}':\n{linkInfoLog}");
        }

        foreach (uint shaderID in shaderIDs)
            glContext.DetachShader(rendererID, shaderID);
    }

    private unsafe bool IsShaderCompiled(uint shader, string shaderName, out string? infoLog)
    {
        glContext.GetShader(shader, GLConst.ShaderParameterName_CompileStatus, out int isCompiled);

        if (isCompiled is GLConst.GLFalse)
        {
            infoLog = glContext.GetShaderInfoLog(shader);
            return false;
        }

        infoLog = null;
        return true;
    }

    private bool IsProgramLinked(uint program, out string? infoLog)
    {
        glContext.GetProgram(program, GLConst.ProgramPropertyARB_LinkStatus, out int isLinked);

        if (isLinked is GLConst.GLFalse)
        {
            infoLog = glContext.GetProgramInfoLog(program);
            return false;
        }

        infoLog = null;
        return true;
    }

    public void Bind()
    {
        glContext.UseProgram(rendererID);
    }

    public void Unbind()
    {
        glContext.UseProgram(0);
    }

    public unsafe void UploadMat4(string uniformName, Matrix4x4 value, bool transpose = false)
    {
        if (!uniformLocations.TryGetValue(uniformName, out int location))
            throw new DebugDrawException($"Uniform '{uniformName}' not found in shader '{Name}'");

        glContext.UniformMatrix4fv(location, 1, transpose, (float*)&value);
    }

    private bool QueryUniforms()
    {
        // Get the number of uniforms
        glContext.GetProgramInterface(rendererID, GLConst.ProgramInterface_Uniform, GLConst.ProgramInterfacePName_ActiveResources, out int numUniforms);
        // Get the length of the longest uniform name
        glContext.GetProgramInterface(rendererID, GLConst.ProgramInterface_Uniform, GLConst.ProgramInterfacePName_MaxNameLength, out int maxNameLength);

        // Info about each uniform we want to retrieve
        ReadOnlySpan<uint> properties = [
            GLConst.ProgramResourceProperty_BlockIndex,
            GLConst.ProgramResourceProperty_NameLength​,
            GLConst.ProgramResourceProperty_Location
        ];

        // Initialize uniform location map
        uniformLocations.EnsureCapacity(numUniforms);

        Span<int> valuesBuffer = stackalloc int[properties.Length];

        // Retrieve information for each uniform
        for (uint uniform = 0; uniform < numUniforms; uniform++)
        {
            glContext.GetProgramResource(rendererID, GLConst.ProgramInterface_Uniform, uniform, properties, out uint length, valuesBuffer);

            // Skip any uniforms that are in a block
            if (valuesBuffer[0] != -1)
                continue;

            // Get uniform name
            glContext.GetProgramResourceName(rendererID, GLConst.ProgramInterface_Uniform, uniform, (uint)maxNameLength, out uint uniformNameLength, out string uniformName);
            uniformLocations.Add(uniformName[..(int)uniformNameLength], valuesBuffer[2]);
        }

        return true;
    }
}