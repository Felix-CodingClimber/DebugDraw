namespace DotNetElements.DebugRenderer.Core.Primitives;

internal sealed record MeshInfo(Topology Topo, int VertexBase, int VertexCount, int IndexBase, int IndexCount);