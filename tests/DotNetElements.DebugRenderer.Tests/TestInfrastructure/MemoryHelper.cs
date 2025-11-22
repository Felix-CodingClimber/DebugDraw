namespace DotNetElements.DebugRenderer.Tests.TestHelpers;

internal static class MemoryHelper
{
    public static unsafe T ByteArrayToStruct<T>(ReadOnlySpan<byte> buffer)
        where T : unmanaged
    {
        T result = new T();

        buffer.CopyTo(new Span<byte>(&result, sizeof(T)));

        return result;
    }
}
