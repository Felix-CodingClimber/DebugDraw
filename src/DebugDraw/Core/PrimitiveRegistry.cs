using System.Numerics;

namespace DebugDraw.Core;

internal sealed class PrimitiveRegistry
{
    public required Dictionary<int, MeshInfo> MeshMap { get; init; }
    public required List<Vector3> PackedVertices { get; init; }
    public required List<uint> PackedIndices { get; init; }
}
