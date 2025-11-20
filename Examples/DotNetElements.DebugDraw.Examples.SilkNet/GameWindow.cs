using System.Numerics;
using DotNetElements.DebugDraw.Core.Primitives;
using ImGuiNET;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.OpenGL.Extensions.ImGui;
using Silk.NET.Windowing;

namespace DotNetElements.DebugDraw.Examples.Silk.Net;

internal sealed class GameWindow : IDisposable
{
    public GL GLApi { get; private set; } = null!;

    public FirstPersonCamera Camera { get; private init; } = new(new Vector3(-2, 6, -2));

    private const float movementSpeed = 4.0f;

    private IWindow? nativeWindow;
    private IInputContext? inputContext;
    private IKeyboard keyboard = null!;
    private IMouse mouse = null!;

    private ImGuiController imGuiController = null!;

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

    private readonly WindowOptions windowOptions = WindowOptions.Default with
    {
        Size = new Vector2D<int>(1280, 720),
        Title = "DebugDraw Silk.NET example",
        API = new GraphicsAPI(ContextAPI.OpenGL, ContextProfile.Core, ContextFlags.Debug, new APIVersion(4, 6)),
        PreferredDepthBufferBits = 24,
        VSync = true
    };

    private static readonly Vector4D<float> DebugColorBackground = new(63f, 63f, 63f, 255f);

    private Action onLoad = null!;
    private Action<double> onUpdate = null!;
    private Action onRender = null!;
    private Action onClose = null!;

    public void Init(Action onLoad, Action<double> onUpdate, Action onRender, Action onClose)
    {
        this.onLoad = onLoad;
        this.onUpdate = onUpdate;
        this.onRender = onRender;
        this.onClose = onClose;

        InitWindow();
    }

    public void Dispose()
    {
        nativeWindow?.Dispose();
    }

    public void Run()
    {
        ArgumentNullException.ThrowIfNull(nativeWindow);

        nativeWindow.Run();
    }

    private bool InitWindow()
    {
        nativeWindow = Window.Create(windowOptions);

        nativeWindow.Load += OnLoad;
        nativeWindow.FramebufferResize += OnFramebufferResize;
        nativeWindow.Update += OnUpdate;
        nativeWindow.Render += OnRender;
        nativeWindow.Closing += OnClosing;

        return true;
    }

    private void OnLoad()
    {
        ArgumentNullException.ThrowIfNull(nativeWindow);

        GLApi = nativeWindow.CreateOpenGL();
        inputContext = nativeWindow.CreateInput();

        ArgumentNullException.ThrowIfNull(inputContext);

        // Get keyboard and mouse
        keyboard = inputContext.Keyboards[0];
        mouse = inputContext.Mice[0];
        mouse.Cursor.CursorMode = CursorMode.Raw;

        // Init ImGui controller
        imGuiController = new ImGuiController(GLApi, nativeWindow, inputContext, () => ImGui.GetIO().ConfigFlags |= ImGuiConfigFlags.DockingEnable);

        // Set initial framebuffer size
        OnFramebufferResize(nativeWindow.FramebufferSize);

        onLoad.Invoke();
    }

    private void OnUpdate(double deltaTime)
    {
        if (keyboard.IsKeyPressed(Key.Escape))
        {
            nativeWindow?.Close();
            return;
        }

        imGuiController.Update((float)deltaTime);

        UpdateMouseInput();
        HandleCameraInput((float)deltaTime);

        // Update FPS calculation
        frameTimeAccumulator += deltaTime;
        frameCount++;

        if (frameTimeAccumulator >= fpsUpdateInterval)
        {
            currentFps = (float)(frameCount / frameTimeAccumulator);
            frameTimeAccumulator = 0.0;
            frameCount = 0;
        }

        onUpdate.Invoke(deltaTime);
    }

    private void OnRender(double deltaTime)
    {
        GLApi.ClearColor(DebugColorBackground);
        GLApi.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        GLApi.Enable(GLEnum.DepthTest);
        GLApi.Enable(GLEnum.Blend);
        GLApi.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        onRender.Invoke();

        ImDrawListPtr drawList = ImGui.GetBackgroundDrawList();

        // Draw crosshair in the center of the screen
        const float size = 6f;
        float centerX = viewportWidth / 2f;
        float centerY = viewportHeight / 2f;

        drawList.AddLine(new Vector2(centerX - size, centerY), new Vector2(centerX + size, centerY), DebugColor.Black);
        drawList.AddLine(new Vector2(centerX, centerY - size), new Vector2(centerX, centerY + size), DebugColor.Black);

        drawList.AddText(new Vector2(10, 10), DebugColor.White, $"FPS: {currentFps:F1}");

        imGuiController.Render();
    }

    private void OnFramebufferResize(Vector2D<int> size)
    {
        GLApi.Viewport(size);
        Camera.UpdateProjectionMatrix(size.X, size.Y);

        viewportWidth = size.X;
        viewportHeight = size.Y;
    }

    private void OnClosing()
    {
        onClose.Invoke();

        imGuiController?.Dispose();
        inputContext?.Dispose();
        GLApi?.Dispose();
    }

    private void UpdateMouseInput()
    {
        Vector2 currentMousePosition = mouse.Position;
        mouseDelta = currentMousePosition - lastMousePosition;
        lastMousePosition = currentMousePosition;
        hasMouseMoved = mouseDelta.LengthSquared() > 0.001f;
    }

    private void HandleCameraInput(float deltaTime)
    {
        ArgumentNullException.ThrowIfNull(inputContext);

        float velocity = movementSpeed * deltaTime;

        // Keyboard
        if (keyboard.IsKeyPressed(Key.W))
            Camera.Position += velocity * Camera.Front;
        if (keyboard.IsKeyPressed(Key.S))
            Camera.Position -= velocity * Camera.Front;
        if (keyboard.IsKeyPressed(Key.A))
            Camera.Position -= Vector3.Normalize(Vector3.Cross(Camera.Front, Camera.Up)) * velocity;
        if (keyboard.IsKeyPressed(Key.D))
            Camera.Position += Vector3.Normalize(Vector3.Cross(Camera.Front, Camera.Up)) * velocity;
        if (keyboard.IsKeyPressed(Key.E))
            Camera.Position += velocity * Camera.Up;
        if (keyboard.IsKeyPressed(Key.Q))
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
}
