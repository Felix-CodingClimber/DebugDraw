using System.Numerics;
using System.Runtime.InteropServices;
using DotNetElements.DebugRenderer.Core.Primitives;

namespace DotNetElements.DebugRenderer.Core;

public static class DebugDraw
{
    private static readonly int CustomMeshStartId = Enum.GetValues<PrimitiveTypeId>().Cast<int>().Max() + 1;

    private static DebugDrawRendererBase renderer = null!;

    internal static void SetRenderer(DebugDrawRendererBase renderer)
    {
        DebugDraw.renderer = renderer;
    }

    // Draw helpers
    public static void AxisAlignedBox(Vector3 center, float sizeX, float sizeY, float sizeZ, uint color, bool wireframe = true)
    {
        Box(center, Quaternion.Identity, sizeX, sizeY, sizeZ, color, wireframe);
    }

    public static void AxisAlignedBox(Vector3 min, Vector3 max, uint color, bool wireframe = true)
    {
        Vector3 center = (min + max) * 0.5f;
        Vector3 size = max - min;

        Box(center, Quaternion.Identity, size.X, size.Y, size.Z, color, wireframe);
    }

    public static void Cylinder(Vector3 start, Vector3 direction, float radius, float length, uint color, bool wireframe = true)
    {
        DebugDrawException.ThrowIf.IsTrue(direction.LengthSquared() == 0f, "Direction vector cannot be zero.");

        Vector3 normalizedDirection = Vector3.Normalize(direction);
        Quaternion orientation = FromToRotation(Vector3.UnitY, normalizedDirection);

        // Mesh is centered on its local Y axis, so compute center from base point.
        Vector3 center = start + normalizedDirection * (length * 0.5f);

        Matrix4x4 model = Matrix4x4.CreateScale(radius, length, radius) * Matrix4x4.CreateFromQuaternion(orientation) * Matrix4x4.CreateTranslation(center);

        renderer.AddInstance(wireframe ? (int)PrimitiveTypeId.CylinderWire : (int)PrimitiveTypeId.Cylinder, model, color);
    }

    public static void Arrow(Vector3 start, Vector3 direction, float length, uint color, float scale = 1.0f, bool wireframe = true)
    {
        DebugDrawException.ThrowIf.IsTrue(direction.LengthSquared() == 0f, "Direction vector cannot be zero.");

        Vector3 normalizedDirection = Vector3.Normalize(direction);

        // Proportions
        float shaftRadius = 0.05f * scale;
        float arrowHeadLength = 1.0f * scale;
        float arrowHeadRadius = 0.25f * scale;

        // Shaft end position
        Vector3 end = start + normalizedDirection * length;

        // Draw shaft (cylinder) from start to end
        Cylinder(start, normalizedDirection, shaftRadius, length, color, wireframe);

        // Draw arrowhead as a cone appended at the shaft end
        Cone(end, normalizedDirection, arrowHeadLength, arrowHeadRadius, color, wireframe);
    }

    public static void Origin(Vector3 position, float scale = 1.0f, bool wireframe = false)
    {
        Arrow(position, Vector3.UnitX, 1.0f * scale, DebugColor.Red, scale, wireframe);
        Arrow(position, Vector3.UnitY, 1.0f * scale, DebugColor.Green, scale, wireframe);
        Arrow(position, Vector3.UnitZ, 1.0f * scale, DebugColor.Blue, scale, wireframe);
    }

    public static void Grid(int meshId, Vector3 center, GridPlane plane, uint color)
    {
        Quaternion orientation = plane switch
        {
            GridPlane.XZ => Quaternion.Identity,
            GridPlane.XY => Quaternion.CreateFromAxisAngle(Vector3.UnitX, MathF.PI / 2),
            GridPlane.YZ => Quaternion.CreateFromAxisAngle(Vector3.UnitZ, MathF.PI / 2),
            _ => throw new NotImplementedException(nameof(plane))
        };

        Matrix4x4 model = Matrix4x4.CreateFromQuaternion(orientation) * Matrix4x4.CreateTranslation(center);

        renderer.AddInstance(meshId + CustomMeshStartId, model, color);
    }

    // Primitive drawing methods
    public static void Box(Vector3 center, Quaternion orientation, float width, float height, float depth, uint color, bool wireframe = true)
    {
        Matrix4x4 model = Matrix4x4.CreateScale(width, height, depth) * Matrix4x4.CreateFromQuaternion(orientation) * Matrix4x4.CreateTranslation(center);

        renderer.AddInstance(wireframe ? (int)PrimitiveTypeId.BoxWire : (int)PrimitiveTypeId.Box, model, color);
    }

    public static void Sphere(Vector3 center, float radius, uint color, bool wireframe = true)
    {
        Matrix4x4 model = Matrix4x4.CreateScale(radius) * Matrix4x4.CreateTranslation(center);

        renderer.AddInstance(wireframe ? (int)PrimitiveTypeId.SphereWire : (int)PrimitiveTypeId.Sphere, model, color);
    }

    public static void Cylinder(Vector3 center, Quaternion orientation, float radius, float length, uint color, bool wireframe = true)
    {
        Matrix4x4 model = Matrix4x4.CreateScale(radius, length, radius) * Matrix4x4.CreateFromQuaternion(orientation) * Matrix4x4.CreateTranslation(center);

        renderer.AddInstance(wireframe ? (int)PrimitiveTypeId.CylinderWire : (int)PrimitiveTypeId.Cylinder, model, color);
    }

    public static void Cone(Vector3 baseCenter, Vector3 direction, float height, float baseRadius, uint color, bool wireframe = true)
    {
        DebugDrawException.ThrowIf.IsTrue(direction.LengthSquared() == 0f, "Direction vector cannot be zero.");

        Quaternion orientation = FromToRotation(Vector3.UnitY, Vector3.Normalize(direction));
        Matrix4x4 model = Matrix4x4.CreateFromQuaternion(orientation) * Matrix4x4.CreateTranslation(baseCenter);
        // We store height and baseRadius in scale.x/scale.z and height in y by convention when building mesh
        model = Matrix4x4.CreateScale(baseRadius, height, baseRadius) * model;

        renderer.AddInstance(wireframe ? (int)PrimitiveTypeId.ConeWire : (int)PrimitiveTypeId.Cone, model, color);
    }

    public static void Capsule(Vector3 start, Vector3 direction, float radius, float length, uint color, bool wireframe = true)
    {
        DebugDrawException.ThrowIf.IsTrue(direction.LengthSquared() == 0f, "Direction vector cannot be zero.");
        DebugDrawException.ThrowIf.IsTrue(radius <= 0f, "Radius must be greater than zero.");
        DebugDrawException.ThrowIf.IsTrue(length <= 0f, "Length must be greater than zero.");

        Vector3 normalized = Vector3.Normalize(direction);

        // Degenerate case: too short to fit two hemispheres + cylinder -> draw a single sphere
        if (length <= 2f * radius)
        {
            Vector3 center = start + normalized * (length * 0.5f);
            Sphere(center, length * 0.5f, color, wireframe);
            return;
        }

        // Orientation: mesh local +Y is capsule axis
        Quaternion orientation = FromToRotation(Vector3.UnitY, normalized);

        // Mesh in MeshBuilder spans local Y = [-1..+1] with radius = 0.5.
        // To make world-space total height == length and radius == requested radius:
        // scaleY = length * 0.5f  (2 * scaleY => length)
        Vector3 centerPoint = start + normalized * (length * 0.5f);
        Matrix4x4 model = Matrix4x4.CreateScale(radius, length * 0.5f, radius)
                         * Matrix4x4.CreateFromQuaternion(orientation)
                         * Matrix4x4.CreateTranslation(centerPoint);

        renderer.AddInstance(wireframe ? (int)PrimitiveTypeId.CapsuleWire : (int)PrimitiveTypeId.Capsule, model, color);
    }

    public static void Line(Vector3 start, Vector3 end, uint color)
    {
        Vector3 direction = end - start;

        DebugDrawException.ThrowIf.IsTrue(direction.LengthSquared() == 0f, "Line start and end cannot be the same.");

        float length = direction.Length();
        Vector3 normalizedDirection = Vector3.Normalize(direction);
        Quaternion orientation = FromToRotation(Vector3.UnitY, normalizedDirection);

        Vector3 center = start + normalizedDirection * (length * 0.5f);

        // Unit line goes from (0,0,0) to (0,1,0) -> scale Y by length
        Matrix4x4 model = Matrix4x4.CreateScale(1f, length, 1f) * Matrix4x4.CreateFromQuaternion(orientation) * Matrix4x4.CreateTranslation(center);

        renderer.AddInstance((int)PrimitiveTypeId.Line, model, color);
    }

    public static void Grid(int meshId, Vector3 center, Quaternion orientation, uint color)
    {
        Matrix4x4 model = Matrix4x4.CreateFromQuaternion(orientation) * Matrix4x4.CreateTranslation(center);

        renderer.AddInstance(meshId + CustomMeshStartId, model, color);
    }

    public static void CustomMesh(int meshId, Matrix4x4 model, uint color)
    {
        renderer.AddInstance(meshId + CustomMeshStartId, model, color);
    }

    // Mesh registration methods
    public static void RegisterGridMesh(int meshId, float width, float height, float spacing)
    {
        (List<Vector3> vertices, List<uint> indices) = MeshBuilder.BuildGrid(width, height, spacing);

        renderer.RegisterMesh(meshId + CustomMeshStartId, Topology.LineList, CollectionsMarshal.AsSpan(vertices), CollectionsMarshal.AsSpan(indices));
    }

    public static void RegisterCustomMesh(int meshId, Topology topology, ReadOnlySpan<Vector3> vertices, ReadOnlySpan<uint> indices)
    {
        renderer.RegisterMesh(meshId + CustomMeshStartId, topology, vertices, indices);
    }

    // Helper used by cone / cylinders
    private static Quaternion FromToRotation(Vector3 from, Vector3 to)
    {
        Vector3 f = Vector3.Normalize(from);
        Vector3 t = Vector3.Normalize(to);

        float cos = Vector3.Dot(f, t);

        if (cos >= 0.999999f)
            return Quaternion.Identity;

        if (cos <= -0.999999f)
        {
            Vector3 ortho = Vector3.Cross(f, Vector3.UnitX);
            if (ortho.LengthSquared() < 1e-6f)
                ortho = Vector3.Cross(f, Vector3.UnitY);
            ortho = Vector3.Normalize(ortho);

            return Quaternion.CreateFromAxisAngle(ortho, MathF.PI);
        }

        Vector3 axis = Vector3.Cross(f, t);
        axis = Vector3.Normalize(axis);
        float angle = MathF.Acos(Math.Clamp(cos, -1f, 1f));

        return Quaternion.CreateFromAxisAngle(axis, angle);
    }
}