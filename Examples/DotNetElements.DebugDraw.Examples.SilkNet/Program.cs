using System.Numerics;
using DotNetElements.DebugDraw.Core;
using DotNetElements.DebugDraw.Core.Primitives;
using DotNetElements.DebugDraw.Examples.Silk.Net;
using DotNetElements.DebugDraw.Silk.Net;

uint DebugColorGridLines = DebugColor.FromRGBA(77, 77, 77, 255);
uint DebugColorXAxis = DebugColor.FromRGBA(246, 54, 82, 255);
uint DebugColorYAxis = DebugColor.FromRGBA(112, 164, 28, 255);
uint DebugColorZAxis = DebugColor.FromRGBA(47, 132, 227, 255);

int GridSmallId = 1;
int GridLargeId = 2;

// Setup DebugDraw and Silk.NET window
DebugDrawRenderer<SilkNetContext> debugDrawRenderer = null!;

Console.WriteLine("Hello from Silk.NET example");

GameWindow gameWindow = new();
gameWindow.Init(OnLoad, OnUpdate, OnRender, OnClose);

gameWindow.Run();

gameWindow.Dispose();

// Event handlers
void OnLoad()
{
    debugDrawRenderer = new(new SilkNetContext(gameWindow.GLApi), OnRegisterCustomDebugMesh);
}

void OnRegisterCustomDebugMesh()
{
    DebugDraw.RegisterGridMesh(GridSmallId, 10, 10, 0.1f);
    DebugDraw.RegisterGridMesh(GridLargeId, 100, 100, 1f);
}

void OnUpdate(double deltaTime)
{

}

void OnRender()
{
    debugDrawRenderer.BeginRender(gameWindow.Camera.View * gameWindow.Camera.Projection);

    // Render debug geometry here

    DebugDraw.Grid(GridLargeId, new(0, -0.05f, 0), GridPlane.XZ, DebugColorGridLines);
    Origin(Vector3.Zero, 1.0f);
    DebugDraw.Box(new(3.5f, 0.5f, 0.5f), Quaternion.Identity, 1.0f, 1.0f, 1.0f, DebugColor.Green);
    DebugDraw.AxisAlignedBox(new(-1.0f, 0, -1.0f), new(-4.0f, 1.0f, -2.0f), DebugColor.Yellow);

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
