using System.Numerics;

namespace DotNetElements.DebugRenderer.Core.Primitives;

internal sealed class PrimitiveRegistry
{
    public required Dictionary<int, MeshInfo> MeshMap { get; init; }
    public required List<Vector3> PackedVertices { get; init; }
    public required List<uint> PackedIndices { get; init; }
}