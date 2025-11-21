using System.Numerics;

namespace DotNetElements.DebugRenderer.Examples.Silk.Net;

internal sealed class FirstPersonCamera
{
    public Matrix4x4 Projection { get; private set; }
    public Matrix4x4 View { get; private set; }

    public Vector3 Up => Vector3.UnitY;
    public Vector3 Front { get; private set; }

    // Position relative to entity transform
    public Vector3 RelativePosition { get; set; }
    public Vector3 Position { get; set; }
    public Vector3 Direction { get; private set; }
    public float Zoom { get; set; }
    public float Pitch { get; set; }
    public float Yaw { get; set; }

    public FirstPersonCamera(Vector3 relativePosition)
    {
        Projection = Matrix4x4.Identity;
        View = Matrix4x4.Identity;

        Front = Vector3.Zero;
        RelativePosition = relativePosition;
        Position = relativePosition;
        Direction = Vector3.Zero;
        Zoom = 45f;
        Pitch = 0f;
        Yaw = 0;

        UpdateDirection();
    }

    public void UpdateDirection()
    {
        Direction = new(
            MathF.Cos(Radians.DegToRad(Yaw)) * MathF.Cos(Radians.DegToRad(Pitch)),
            MathF.Sin(Radians.DegToRad(Pitch)),
            MathF.Sin(Radians.DegToRad(Yaw)) * MathF.Cos(Radians.DegToRad(Pitch))
        );

        Front = Vector3.Normalize(Direction);
    }

    public void UpdateProjectionMatrix(int width, int height)
    {
        float aspectRatio = (float)width / height;
        Projection = Matrix4x4.CreatePerspectiveFieldOfView(Radians.DegToRad(Zoom), aspectRatio, 0.1f, 100.0f);
    }

    public void UpdateViewMatrix()
    {
        View = Matrix4x4.CreateLookAt(Position, Position + Front, Up);
    }

    public override string ToString()
    {
        return $"FPS Camera: Pos. {Position}, Dir. {Direction}";
    }
}