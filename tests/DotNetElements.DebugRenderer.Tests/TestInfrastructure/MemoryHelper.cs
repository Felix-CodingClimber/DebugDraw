namespace DotNetElements.DebugRenderer.Tests.TestInfrastructure;

internal static class MemoryHelper
{
    public static unsafe T ByteArrayToStruct<T>(ReadOnlySpan<byte> buffer)
        where T : unmanaged
    {
        T result = new T();

        buffer.CopyTo(new Span<byte>(&result, sizeof(T)));

        return result;
    }

    public static unsafe T PtrToStruct<T>(nint ptr)
        where T : unmanaged
    {
        return *(T*)ptr;
    }
}
