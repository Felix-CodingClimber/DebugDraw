// Note: The mesh calculations are nearly 100% AI generated, reviewed and adapted to our code style

using System.Numerics;
using System.Runtime.InteropServices;

namespace DotNetElements.DebugRenderer.Core.Primitives;

internal static class MeshBuilder
{
    private static readonly Dictionary<int, MeshInfo> meshMap = [];
    private static readonly List<Vector3> packedVertices = [];
    private static readonly List<uint> packedIndices = [];

    // Tessellation
    private const int SphereSegments = 16;
    private const int SphereRings = 12;
    private const int CylinderSegments = 16;
    private const int ConeSegments = 16;

    public static PrimitiveRegistry BuildPrimitives()
    {
        meshMap.Clear();
        packedVertices.Clear();
        packedIndices.Clear();

        BuildBox();
        BuildSphere();
        BuildCylinder();
        BuildCone();
        BuildCapsule();
        BuildLine();

        return new PrimitiveRegistry
        {
            MeshMap = meshMap,
            PackedVertices = packedVertices,
            PackedIndices = packedIndices
        };
    }

    // todo maybe use record struct instead of tuple
    public static (List<Vector3> vertices, List<uint> indices) BuildGrid(float width, float height, float spacing)
    {
        List<Vector3> vertices = [];
        List<uint> indices = [];

        int halfLinesX = (int)(width / spacing / 2f);
        int halfLinesZ = (int)(height / spacing / 2f);

        for (int i = -halfLinesX; i <= halfLinesX; i++)
        {
            float x = i * spacing;

            vertices.Add(new Vector3(x, 0f, -halfLinesZ * spacing));
            vertices.Add(new Vector3(x, 0f, halfLinesZ * spacing));

            uint baseIndex = (uint)(vertices.Count - 2);

            indices.Add(baseIndex);
            indices.Add(baseIndex + 1);
        }

        for (int i = -halfLinesZ; i <= halfLinesZ; i++)
        {
            float z = i * spacing;

            vertices.Add(new Vector3(-halfLinesX * spacing, 0f, z));
            vertices.Add(new Vector3(halfLinesX * spacing, 0f, z));

            uint baseIndex = (uint)(vertices.Count - 2);

            indices.Add(baseIndex);
            indices.Add(baseIndex + 1);
        }

        return (vertices, indices);
    }

    // Box vertices [-0.5..0.5]
    private static void BuildBox()
    {
        List<Vector3> vertices =
        [
            new Vector3(-0.5f,  0.5f, -0.5f),
            new Vector3(-0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f,  0.5f, -0.5f),
            new Vector3(-0.5f,  0.5f,  0.5f),
            new Vector3(-0.5f, -0.5f,  0.5f),
            new Vector3( 0.5f, -0.5f,  0.5f),
            new Vector3( 0.5f,  0.5f,  0.5f),
        ];

        uint[] triangleIndices =
        [
            0,1,2, 2,3,0,
            4,7,6, 6,5,4,
            0,4,5, 5,1,0,
            3,2,6, 6,7,3,
            0,3,7, 7,4,0,
            1,5,6, 6,2,1
        ];

        uint[] lineIndices =
        [
            0,1, 1,2, 2,3, 3,0,
            4,5, 5,6, 6,7, 7,4,
            0,4, 1,5, 2,6, 3,7
        ];

        AddMesh(PrimitiveTypeId.Box, Topology.TriangleList, CollectionsMarshal.AsSpan(vertices), triangleIndices);
        AddMesh(PrimitiveTypeId.BoxWire, Topology.LineList, CollectionsMarshal.AsSpan(vertices), lineIndices);
    }

    // Sphere (latitude-longitude)
    private static void BuildSphere()
    {
        List<Vector3> vertices = [];
        List<uint> triangleIndices = [];
        List<uint> lineIndices = [];

        for (int r = 0; r <= SphereRings; r++)
        {
            float v = (float)r / SphereRings;
            float phi = v * MathF.PI;

            for (int s = 0; s <= SphereSegments; s++)
            {
                float u = (float)s / SphereSegments;
                float theta = u * MathF.PI * 2f;
                float x = MathF.Sin(phi) * MathF.Cos(theta);
                float y = MathF.Cos(phi);
                float z = MathF.Sin(phi) * MathF.Sin(theta);

                vertices.Add(new Vector3(x, y, z));
            }
        }

        uint sphereSegmentsPlusOne = SphereSegments + 1;

        for (uint r = 0; r < SphereRings; r++)
        {
            for (uint s = 0; s < SphereSegments; s++)
            {
                uint a = r * sphereSegmentsPlusOne + s;
                uint b = a + 1;
                uint c = a + sphereSegmentsPlusOne;
                uint d = c + 1;

                // Triangles
                triangleIndices.Add(a);
                triangleIndices.Add(c);
                triangleIndices.Add(b);

                triangleIndices.Add(b);
                triangleIndices.Add(c);
                triangleIndices.Add(d);

                // Lines
                lineIndices.Add(a);
                lineIndices.Add(b);
                lineIndices.Add(a);
                lineIndices.Add(c);
            }
        }

        AddMesh(PrimitiveTypeId.Sphere, Topology.TriangleList, CollectionsMarshal.AsSpan(vertices), CollectionsMarshal.AsSpan(triangleIndices));
        AddMesh(PrimitiveTypeId.SphereWire, Topology.LineList, CollectionsMarshal.AsSpan(vertices), CollectionsMarshal.AsSpan(lineIndices));
    }

    // Cylinder (unit radius, y in [-0.5..0.5], height = 1 -> scale handles actual)
    private static void BuildCylinder()
    {
        List<Vector3> vertices = [];
        List<uint> triangleIndices = [];
        List<uint> lineIndices = [];

        for (int y = -1; y <= 1; y += 2)
        {
            float yy = 0.5f * y;

            for (int s = 0; s < CylinderSegments; s++)
            {
                float a = MathF.PI * 2f * s / CylinderSegments;
                float x = MathF.Cos(a);
                float z = MathF.Sin(a);

                vertices.Add(new Vector3(x, yy, z));
            }
        }

        uint bottomStart = 0;
        uint topStart = CylinderSegments;

        // Lines
        for (uint i = 0; i < CylinderSegments; i++)
        {
            uint a = i;
            uint b = (i + 1) % CylinderSegments;
            lineIndices.Add(bottomStart + a); lineIndices.Add(bottomStart + b);
            lineIndices.Add(topStart + a); lineIndices.Add(topStart + b);
            lineIndices.Add(bottomStart + a); lineIndices.Add(topStart + a);
        }
        // Triangles (sides)
        for (uint i = 0; i < CylinderSegments; i++)
        {
            uint a = i;
            uint b = (i + 1) % CylinderSegments;
            uint bl = bottomStart + a;
            uint br = bottomStart + b;
            uint tl = topStart + a;
            uint tr = topStart + b;

            triangleIndices.Add(bl);
            triangleIndices.Add(tl);
            triangleIndices.Add(br);

            triangleIndices.Add(br);
            triangleIndices.Add(tl);
            triangleIndices.Add(tr);
        }

        // Caps
        for (uint i = 1; i + 1 < CylinderSegments; i++)
        {
            triangleIndices.Add(bottomStart + 0);
            triangleIndices.Add(bottomStart + i + 1);
            triangleIndices.Add(bottomStart + i);
        }

        for (uint i = 1; i + 1 < CylinderSegments; i++)
        {
            triangleIndices.Add(topStart + 0);
            triangleIndices.Add(topStart + i);
            triangleIndices.Add(topStart + i + 1);
        }

        AddMesh(PrimitiveTypeId.Cylinder, Topology.TriangleList, CollectionsMarshal.AsSpan(vertices), CollectionsMarshal.AsSpan(triangleIndices));
        AddMesh(PrimitiveTypeId.CylinderWire, Topology.LineList, CollectionsMarshal.AsSpan(vertices), CollectionsMarshal.AsSpan(lineIndices));
    }

    // Cone - unit base radius = 1 at y=0, tip at y=1 (we will scale by height)
    private static void BuildCone()
    {
        List<Vector3> vertices = [];
        List<uint> triangleIndices = [];
        List<uint> lineIndices = [];

        for (int s = 0; s < ConeSegments; s++)
        {
            float a = MathF.PI * 2f * s / ConeSegments;
            float x = MathF.Cos(a);
            float z = MathF.Sin(a);

            vertices.Add(new Vector3(x, 0f, z));
        }

        uint tipIndex = (uint)vertices.Count;
        vertices.Add(new Vector3(0f, 1f, 0f)); // Tip

        for (uint i = 0; i < ConeSegments; i++)
        {
            uint a = i;
            uint b = (i + 1u) % ConeSegments;

            lineIndices.Add(a);
            lineIndices.Add(b);
            lineIndices.Add(a);
            lineIndices.Add(tipIndex);
        }

        for (uint i = 1; i + 1 < ConeSegments; i++)
        {
            triangleIndices.Add(0);
            triangleIndices.Add(i + 1);
            triangleIndices.Add(i);
        }

        for (uint i = 0; i < ConeSegments; i++)
        {
            uint a = i;
            uint b = (i + 1u) % ConeSegments;

            triangleIndices.Add(a);
            triangleIndices.Add(b);
            triangleIndices.Add(tipIndex);
        }

        AddMesh(PrimitiveTypeId.Cone, Topology.TriangleList, CollectionsMarshal.AsSpan(vertices), CollectionsMarshal.AsSpan(triangleIndices));
        AddMesh(PrimitiveTypeId.ConeWire, Topology.LineList, CollectionsMarshal.AsSpan(vertices), CollectionsMarshal.AsSpan(lineIndices));
    }

    // Capsule: unit capsule with cylinder section centered on Y and hemispheres attached.
    // Local geometry spans Y in [-1.0, +1.0] and uses radius = 0.5.
    private static void BuildCapsule()
    {
        const float halfRadius = 0.5f;
        int hemiRings = SphereRings / 2; // Number of rings for each hemisphere
        int segments = SphereSegments;
        int segPlusOne = segments + 1;

        List<Vector3> vertices = [];
        List<uint> triangleIndices = [];
        List<uint> lineIndices = [];

        // Top hemisphere (from pole at y = +1 down to y = +0.5)
        for (int r = 0; r <= hemiRings; r++)
        {
            float t = (float)r / hemiRings; // 0..1
            float phi = t * (MathF.PI * 0.5f); // 0..pi/2
            float sinPhi = MathF.Sin(phi);
            float cosPhi = MathF.Cos(phi);

            float y = halfRadius * cosPhi + halfRadius; // +0.5 .. +1.0
            float ringRadius = halfRadius * sinPhi;     // 0 .. 0.5

            for (int s = 0; s <= segments; s++)
            {
                float theta = (float)s / segments * MathF.PI * 2f;
                float x = ringRadius * MathF.Cos(theta);
                float z = ringRadius * MathF.Sin(theta);

                vertices.Add(new Vector3(x, y, z));
            }
        }

        // Top cylinder ring at y = +0.5
        for (int s = 0; s <= segments; s++)
        {
            float theta = (float)s / segments * MathF.PI * 2f;
            float x = halfRadius * MathF.Cos(theta);
            float z = halfRadius * MathF.Sin(theta);

            vertices.Add(new Vector3(x, halfRadius, z));
        }

        // Bottom cylinder ring at y = -0.5
        for (int s = 0; s <= segments; s++)
        {
            float theta = (float)s / segments * MathF.PI * 2f;
            float x = halfRadius * MathF.Cos(theta);
            float z = halfRadius * MathF.Sin(theta);

            vertices.Add(new Vector3(x, -halfRadius, z));
        }

        // Bottom hemisphere (from y = -0.5 down to y = -1.0)
        for (int r = hemiRings; r >= 0; r--)
        {
            float t = (float)r / hemiRings; // 0..1
            float phi = t * (MathF.PI * 0.5f); // 0..pi/2
            float sinPhi = MathF.Sin(phi);
            float cosPhi = MathF.Cos(phi);

            float y = -halfRadius - halfRadius * cosPhi; // -0.5 .. -1.0
            float ringRadius = halfRadius * sinPhi;      // 0 .. 0.5

            for (int s = 0; s <= segments; s++)
            {
                float theta = (float)s / segments * MathF.PI * 2f;
                float x = ringRadius * MathF.Cos(theta);
                float z = ringRadius * MathF.Sin(theta);

                vertices.Add(new Vector3(x, y, z));
            }
        }

        // Build indices between consecutive rings
        // Number of rings: top hemi (hemiRings+1) + 1 (top cyl) + 1 (bottom cyl) + (hemiRings+1)
        int ringsCount = hemiRings + 1 + 1 + 1 + hemiRings + 1;
        int vertsPerRing = segPlusOne;
        // Total vertices = ringsCount * vertsPerRing

        for (int ring = 0; ring < ringsCount - 1; ring++)
        {
            int baseA = ring * vertsPerRing;
            int baseB = (ring + 1) * vertsPerRing;

            for (int s = 0; s < segments; s++)
            {
                uint a = (uint)(baseA + s);
                uint b = (uint)(baseA + s + 1);
                uint c = (uint)(baseB + s);
                uint d = (uint)(baseB + s + 1);

                // Triangles (a,c,b) and (b,c,d)
                triangleIndices.Add(a);
                triangleIndices.Add(c);
                triangleIndices.Add(b);

                triangleIndices.Add(b);
                triangleIndices.Add(c);
                triangleIndices.Add(d);

                // Lines along rings and between rings
                lineIndices.Add(a);
                lineIndices.Add(b);
                lineIndices.Add(a);
                lineIndices.Add(c);
            }

            int sLast = segments;
            uint aLast = (uint)(baseA + sLast);
            uint cLast = (uint)(baseB + sLast);

            lineIndices.Add(aLast);
            lineIndices.Add(cLast);
        }

        AddMesh(PrimitiveTypeId.Capsule, Topology.TriangleList, CollectionsMarshal.AsSpan(vertices), CollectionsMarshal.AsSpan(triangleIndices));
        AddMesh(PrimitiveTypeId.CapsuleWire, Topology.LineList, CollectionsMarshal.AsSpan(vertices), CollectionsMarshal.AsSpan(lineIndices));
    }

    // Unit line centered on origin along Y: from (0,-0.5,0) to (0,0.5,0)
    private static void BuildLine()
    {
        List<Vector3> vertices =
        [
            new Vector3(0f, -0.5f, 0f),
            new Vector3(0f,  0.5f, 0f)
        ];

        uint[] lineIndices = [0, 1];

        AddMesh(PrimitiveTypeId.Line, Topology.LineList, CollectionsMarshal.AsSpan(vertices), lineIndices);
    }

    private static void AddMesh(PrimitiveTypeId primitiveType, Topology topology, ReadOnlySpan<Vector3> vertices, ReadOnlySpan<uint> indices)
    {
        int vertexBase = packedVertices.Count;
        packedVertices.AddRange(vertices);

        int indexBase = packedIndices.Count;
        packedIndices.AddRange(indices);

        meshMap[(int)primitiveType] = new MeshInfo(topology, vertexBase, vertices.Length, indexBase, indices.Length);
    }
}