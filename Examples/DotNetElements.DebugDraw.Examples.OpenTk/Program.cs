using System.Numerics;
using DotNetElements.DebugDraw.Core;
using DotNetElements.DebugDraw.Core.Primitives;
using DotNetElements.DebugDraw.Examples.OpenTk;
using DotNetElements.DebugDraw.Silk.Net;
using OpenTK.Windowing.Common;

uint DebugColorGridLines = DebugColor.FromRGBA(77, 77, 77, 255);
uint DebugColorXAxis = DebugColor.FromRGBA(246, 54, 82, 255);
uint DebugColorYAxis = DebugColor.FromRGBA(112, 164, 28, 255);
uint DebugColorZAxis = DebugColor.FromRGBA(47, 132, 227, 255);

int GridSmallId = 1;
int GridLargeId = 2;

// Setup DebugDraw and OpenTK window
DebugDrawRenderer<OpenTkContext> debugDrawRenderer = null!;

Console.WriteLine("Hello from OpenTK example");

Window gameWindow = new Window();
gameWindow.Load += OnLoad;
gameWindow.UpdateFrame += OnUpdate;
gameWindow.RenderFrame += OnRender;
gameWindow.Unload += OnClose;

gameWindow.Run();

gameWindow.Dispose();

// Event handlers
void OnLoad()
{
    debugDrawRenderer = new(new OpenTkContext(), OnRegisterCustomDebugMesh);
}

void OnRegisterCustomDebugMesh()
{
    // Register custom meshes at load time
    DebugDraw.RegisterGridMesh(GridSmallId, 1.3f, 1.3f, 0.1f);
    DebugDraw.RegisterGridMesh(GridLargeId, 100, 100, 1f);
}

void OnUpdate(FrameEventArgs args)
{

}

void OnRender(FrameEventArgs args)
{
    debugDrawRenderer.BeginRender(gameWindow.Camera.View * gameWindow.Camera.Projection);

    // Render debug geometry here

    // Grids
    DebugDraw.Grid(GridLargeId, new(0, -0.05f, 0), GridPlane.XZ, DebugColorGridLines);
    DebugDraw.Grid(GridSmallId, new(1.5f, 0, 3.5f), GridPlane.XZ, DebugColorGridLines);
    DebugDraw.Grid(GridSmallId, new(5.0f, 0.5f, 3.5f), GridPlane.YZ, DebugColorGridLines);

    // Arrows
    Origin(Vector3.Zero, 1.0f);
    DebugDraw.Arrow(new(5.0f, 0.5f, 3.5f), Vector3.UnitX, 0.4f, DebugColorXAxis, 0.2f, wireframe: false);

    // Boxes
    DebugDraw.Box(new(4.5f, 0.5f, 0.5f), Quaternion.Identity, 1.0f, 1.0f, 1.0f, DebugColor.Green);
    DebugDraw.AxisAlignedBox(new(-1.0f, 0, -1.0f), new(-4.0f, 1.0f, -2.0f), DebugColor.Yellow);

    // Lines
    DebugDraw.Line(new(4.0f, 1.0f, 0.0f), new(4.0f, 1.3f, 0.0f), DebugColor.Blue);
    DebugDraw.Line(new(5.0f, 1.0f, 0.0f), new(5.0f, 1.3f, 0.0f), DebugColor.Blue);
    DebugDraw.Line(new(4.0f, 1.0f, 1.0f), new(4.0f, 1.3f, 1.0f), DebugColor.Blue);
    DebugDraw.Line(new(5.0f, 1.0f, 1.0f), new(5.0f, 1.3f, 1.0f), DebugColor.Blue);

    // Spheres
    DebugDraw.Sphere(new(-1.0f, 1.0f, 3.0f), 0.25f, DebugColor.Cyan, wireframe: false);
    DebugDraw.Sphere(new(-1.0f, 1.0f, 3.0f), 0.27f, DebugColor.BlackWithAlpha(80), wireframe: true);
    DebugDraw.Sphere(new(-4.0f, 1.0f, 2.0f), 1.0f, DebugColor.Magenta, wireframe: true);

    // Capsules
    DebugDraw.Capsule(new(3.0f, 0.5f, 4.0f), Vector3.UnitY, 0.5f, 1.5f, DebugColor.Orange);

    // Cylinders
    DebugDraw.Cylinder(new(1.5f, 0, -4.5f), Vector3.UnitY, 0.6f, 2.0f, DebugColor.Purple);

    // Cones
    DebugDraw.Cone(new(-2.0f, 0.0f, 5.0f), Vector3.UnitY, 1.0f, 0.5f, DebugColor.Brown);

    debugDrawRenderer.EndRender();
}

void OnClose()
{
    debugDrawRenderer.Dispose();
}

void Origin(Vector3 position, float scale = 1.0f, bool wireframe = false)
{
    DebugDraw.Arrow(position, Vector3.UnitX, 1.0f * scale, DebugColorXAxis, scale, wireframe);
    DebugDraw.Arrow(position, Vector3.UnitY, 1.0f * scale, DebugColorYAxis, scale, wireframe);
    DebugDraw.Arrow(position, Vector3.UnitZ, 1.0f * scale, DebugColorZAxis, scale, wireframe);
}
