using System.Numerics;
using System.Runtime.InteropServices;
using DotNetElements.DebugDraw.Core.Primitives;
using ImGuiNET;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace DotNetElements.DebugDraw.Examples.OpenTk;

internal sealed class Window : GameWindow
{
    public FirstPersonCamera Camera { get; private init; } = new(new Vector3(-2, 6, -2));

    private const float movementSpeed = 4.0f;

    // Mouse input
    private Vector2 mouseDelta;
    private Vector2 lastMousePosition;
    private bool hasMouseMoved;

    // Viewport size
    private float viewportWidth;
    private float viewportHeight;

    // FPS
    private double frameTimeAccumulator = 0.0;
    private int frameCount = 0;
    private float currentFps = 0.0f;
    private const double fpsUpdateInterval = 0.5; // Update FPS display every 0.5 seconds

    private static readonly OpenTK.Mathematics.Color4 DebugColorBackground = new(63, 63, 63, 255);

    public Window(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
        : base(gameWindowSettings, nativeWindowSettings)
    {
    }

    protected override void OnLoad()
    {
        GL.DebugMessageCallback(DebugProcCallback, IntPtr.Zero);
        GL.Enable(EnableCap.DebugOutput);
        GL.Enable(EnableCap.DebugOutputSynchronous);

        GL.ClearColor(DebugColorBackground);

        ImGui.CreateContext();
        ImGuiController.Init(this);
        ImGuiBackend.Init();

        CursorState = CursorState.Grabbed;
        RawMouseInput = true;

        OnFramebufferResize(new FramebufferResizeEventArgs(FramebufferSize.X, FramebufferSize.Y));

        base.OnLoad();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ImGuiBackend.Shutdown();
            ImGuiController.Shutdown();
        }

        base.Dispose(disposing);
    }

    protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
    {
        GL.Viewport(0, 0, Size.X, Size.Y);
        Camera.UpdateProjectionMatrix(e.Width, e.Height);

        viewportWidth = e.Width;
        viewportHeight = e.Height;

        base.OnFramebufferResize(e);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        if (KeyboardState.IsKeyDown(Keys.Escape))
        {
            Close();
        }

        UpdateMouseInput();
        HandleCameraInput((float)args.Time);

        // Update FPS calculation
        frameTimeAccumulator += (float)args.Time;
        frameCount++;

        if (frameTimeAccumulator >= fpsUpdateInterval)
        {
            currentFps = (float)(frameCount / frameTimeAccumulator);
            frameTimeAccumulator = 0.0;
            frameCount = 0;
        }

        base.OnUpdateFrame(args);
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        GL.Enable(EnableCap.DepthTest);
        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        ImGuiBackend.NewFrame();
        ImGuiController.NewFrame();
        ImGui.NewFrame();

        base.OnRenderFrame(args);

        ImDrawListPtr drawList = ImGui.GetBackgroundDrawList();

        // Draw crosshair in the center of the screen
        const float size = 6f;
        float centerX = viewportWidth / 2f;
        float centerY = viewportHeight / 2f;

        drawList.AddLine(new Vector2(centerX - size, centerY), new Vector2(centerX + size, centerY), DebugColor.Black);
        drawList.AddLine(new Vector2(centerX, centerY - size), new Vector2(centerX, centerY + size), DebugColor.Black);

        // Draw FPS in the top-left corner
        drawList.AddText(new Vector2(10, 10), DebugColor.White, $"FPS: {currentFps:F1}");

        ImGui.Render();
        ImGuiBackend.RenderDrawData(ImGui.GetDrawData());

        SwapBuffers();
    }

    private void UpdateMouseInput()
    {
        Vector2 currentMousePosition = (Vector2)MousePosition;
        mouseDelta = currentMousePosition - lastMousePosition;
        lastMousePosition = currentMousePosition;
        hasMouseMoved = mouseDelta.LengthSquared() > 0.001f;
    }

    private void HandleCameraInput(float deltaTime)
    {
        float velocity = movementSpeed * deltaTime;

        // Keyboard
        if (KeyboardState.IsKeyDown(Keys.W))
            Camera.Position += velocity * Camera.Front;
        if (KeyboardState.IsKeyDown(Keys.S))
            Camera.Position -= velocity * Camera.Front;
        if (KeyboardState.IsKeyDown(Keys.A))
            Camera.Position -= Vector3.Normalize(Vector3.Cross(Camera.Front, Camera.Up)) * velocity;
        if (KeyboardState.IsKeyDown(Keys.D))
            Camera.Position += Vector3.Normalize(Vector3.Cross(Camera.Front, Camera.Up)) * velocity;
        if (KeyboardState.IsKeyDown(Keys.E))
            Camera.Position += velocity * Camera.Up;
        if (KeyboardState.IsKeyDown(Keys.Q))
            Camera.Position -= velocity * Camera.Up;

        // Mouse
        if (hasMouseMoved)
        {
            Camera.Pitch -= mouseDelta.Y * 0.4f; // Reversed since y-coordinates range from bottom to top
            Camera.Yaw = WrapAngle360(Camera.Yaw + mouseDelta.X * 0.4f); // Make sure yaw angle stays in a range of 0 to 360

            // We don't want to be able to look behind us by going over our head or under our feet so make sure it stays within these bounds
            Camera.Pitch = Math.Clamp(Camera.Pitch, -89.9f, 89.9f);

            Camera.UpdateDirection();
        }

        // Update view matrix
        Camera.UpdateViewMatrix();
    }

    private static float WrapAngle360(float angle)
    {
        angle %= 360f;

        if (angle < 0)
            angle += 360f;

        return angle;
    }

    public readonly static DebugProc DebugProcCallback = Window_DebugProc;
    private static void Window_DebugProc(DebugSource source, DebugType type, int id, DebugSeverity severity, int length, IntPtr messagePtr, IntPtr userParam)
    {
        string message = Marshal.PtrToStringAnsi(messagePtr, length);

        bool showMessage = true;

        switch (source)
        {
            case DebugSource.DebugSourceApplication:
                showMessage = false;
                break;
            case DebugSource.DontCare:
            case DebugSource.DebugSourceApi:
            case DebugSource.DebugSourceWindowSystem:
            case DebugSource.DebugSourceShaderCompiler:
            case DebugSource.DebugSourceThirdParty:
            case DebugSource.DebugSourceOther:
            default:
                showMessage = true;
                break;
        }

        if (showMessage)
        {
            switch (severity)
            {
                case DebugSeverity.DontCare:
                    Console.WriteLine($"[DontCare] [{source}] {message}");
                    break;
                case DebugSeverity.DebugSeverityNotification:
                    //Logger?.LogDebug($"[{source}] {message}");
                    break;
                case DebugSeverity.DebugSeverityHigh:
                    Console.Error.WriteLine($"Error: [{source}] {message}");
                    break;
                case DebugSeverity.DebugSeverityMedium:
                    Console.WriteLine($"Warning: [{source}] {message}");
                    break;
                case DebugSeverity.DebugSeverityLow:
                    Console.WriteLine($"Info: [{source}] {message}");
                    break;
                default:
                    Console.WriteLine($"[default] [{source}] {message}");
                    break;
            }
        }
    }
}
