using System.Numerics;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace DebugDraw.Examples.Silk.Net;

internal sealed class GameWindow : IDisposable
{
	public GL GLApi { get; private set; } = null!;

	public FirstPersonCamera Camera { get; private init; } = new(new Vector3(-2, 6, -2));

	private const float movementSpeed = 4.0f;

	private IWindow? nativeWindow;
	private IInputContext? inputContext;
	private IKeyboard keyboard = null!;
	private IMouse mouse = null!;

	private Vector2 mouseDelta;
	private Vector2 lastMousePosition;
	private bool hasMouseMoved;

	// FPS tracking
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

		// Set initial framebuffer size
		Camera.UpdateProjectionMatrix(nativeWindow.FramebufferSize.X, nativeWindow.FramebufferSize.Y);

		onLoad.Invoke();
	}

	private void OnUpdate(double deltaTime)
	{
		if (keyboard.IsKeyPressed(Key.Escape))
		{
			nativeWindow?.Close();
			return;
		}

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
		GLApi.ClearColor(System.Drawing.Color.DarkGray);
		GLApi.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

		GLApi.Enable(GLEnum.DepthTest);
		GLApi.Enable(GLEnum.Blend);
		GLApi.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

		onRender.Invoke();
	}

	private void OnFramebufferResize(Vector2D<int> size)
	{
		GLApi.Viewport(size);
		Camera.UpdateProjectionMatrix(size.X, size.Y);
	}

	private void OnClosing()
	{
		onClose.Invoke();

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
