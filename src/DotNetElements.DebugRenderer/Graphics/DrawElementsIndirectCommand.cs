using System.Runtime.InteropServices;

namespace DotNetElements.DebugRenderer.Core.Graphics;

/// <summary>
/// Data structure holding draw elements commands. Used by glMultiDrawElementsIndirect.
/// </summary>
[StructLayout(LayoutKind.Explicit)]
internal struct DrawElementsIndirectCommand
{
    /// <summary>
    /// Number of indices (in an instance) to be drawn.
    /// </summary>
    [FieldOffset(0)]
    public uint Count;

    /// <summary>
    /// Number of instance to be drawn.
    /// </summary>
    [FieldOffset(4)]
    public uint InstanceCount;

    /// <summary>
    /// Starting index in the enabled arrays.
    /// </summary>
    [FieldOffset(8)]
    public uint First;

    /// <summary>
    /// Additional offset added to each index in the index buffer.
    /// </summary>
    [FieldOffset(12)]
    public int BaseVertex;

    /// <summary>
    /// Base instance for use in fetching instanced vertex attributes.
    /// When not using attributes, this can be used to pass additional per-draw data.
    /// </summary>
    [FieldOffset(16)]
    public uint BaseInstance;
}