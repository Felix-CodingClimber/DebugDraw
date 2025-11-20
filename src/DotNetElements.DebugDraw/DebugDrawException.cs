using System.Diagnostics.CodeAnalysis;

namespace DotNetElements.DebugDraw.Core;

public sealed class DebugDrawException : Exception
{
    public DebugDrawException()
    {
    }

    public DebugDrawException(string message)
        : base(message)
    {
    }

    public DebugDrawException(string message, Exception inner)
        : base(message, inner)
    {
    }

    public static class ThrowIf
    {
        public static void IsTrue([DoesNotReturnIf(true)] bool condition, string message)
        {
            if (condition)
                throw new DebugDrawException(message);
        }

        public static void IsFalse([DoesNotReturnIf(false)] bool condition, string message)
        {
            if (!condition)
                throw new DebugDrawException(message);
        }
    }
}
