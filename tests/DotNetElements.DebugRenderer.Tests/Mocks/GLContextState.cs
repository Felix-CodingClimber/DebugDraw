namespace DotNetElements.DebugRenderer.Tests.Mocks;

internal sealed class GLContextState
{
    public Dictionary<uint, byte[]> Buffers { get; private init; } = [];
    public HashSet<uint> VertexArrays { get; private init; } = [];
    public Dictionary<uint, nint> MappedBuffers { get; private init; } = [];
    public HashSet<uint> Shaders { get; private init; } = [];
    public HashSet<uint> Programs { get; private init; } = [];
    public Dictionary<uint, bool> Capabilities { get; private init; } = [];

    public List<DrawCall> DrawCalls { get; private init; } = [];

    public uint NextBufferId { get; set; }
    public uint NextVertexArrayId { get; set; }
    public uint NextShaderId { get; set; }
    public uint NextProgramId { get; set; }
}
