namespace DotNetElements.DebugRenderer.Examples.Silk.Net;

internal static class Radians
{
    /// <summary>
    /// Converts Degrees to Radians.
    /// </summary>
    /// <param name="degrees">Degrees</param>
    /// <returns>Radians</returns>
    public static float DegToRad(float degrees)
    {
        return degrees / 180 * MathF.PI;
    }

    /// <summary>
    /// Converts Radians to Degrees.
    /// </summary>
    /// <param name="radians">Radians</param>
    /// <returns>Degrees</returns>
    public static float RadToDeg(float radians)
    {
        return radians / MathF.PI * 180;
    }

    // todo add comment
    public static float WrapAngle(float angle)
    {
        while (angle < -MathF.PI)
            angle += MathF.Tau;

        while (angle > MathF.PI)
            angle -= MathF.Tau;

        return angle;
    }
}