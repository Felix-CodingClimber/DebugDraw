using System.Numerics;
using DebugDraw.Core;
using DebugDraw.Core.Primitives;
using DebugDraw.Examples.Silk.Net;
using DebugDraw.Silk.Net;

using Draw = DebugDraw.Core.DebugDraw;

DebugDrawRenderer<SilkNetContext> debugDrawRenderer = null!;

Console.WriteLine("Hello from Silk.NET example");

GameWindow gameWindow = new();
gameWindow.Init(OnLoad, OnUpdate, OnRender, OnClose);
gameWindow.Run();

gameWindow.Dispose();

void OnLoad()
{
	Draw.RegisterGridMesh(1, 10, 10, 0.5f);

	debugDrawRenderer = new(new SilkNetContext(gameWindow.GLApi));
}

void OnUpdate(double deltaTime)
{

}

void OnRender()
{
	debugDrawRenderer.BeginRender(gameWindow.Camera.View * gameWindow.Camera.Projection);

	// Render debug geometry here
	Draw.Box(Vector3.Zero, Quaternion.Identity, 1.0f, 1.0f, 1.0f, DebugColor.Red);

	debugDrawRenderer.EndRender();
}

void OnClose()
{
	debugDrawRenderer.Dispose();
}
