using System.Numerics;
using System.Runtime.InteropServices;

namespace DotNetElements.DebugRenderer.Core.Graphics;

/// <summary>
/// Instance data for debug rendering.
/// Must match std430 layout: struct size must be multiple of largest member alignment(16 for mat4).
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 80)]
internal readonly struct InstanceData
{
    [FieldOffset(0)]
    public readonly Matrix4x4 Model;

    [FieldOffset(64)]
    public readonly uint Color;

    public InstanceData(Matrix4x4 model, uint color)
    {
        Model = model;
        Color = color;
    }
}