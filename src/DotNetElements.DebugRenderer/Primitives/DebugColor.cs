namespace DotNetElements.DebugRenderer.Core.Primitives;

public static class DebugColor
{
    public static uint FromRGBA(byte r, byte g, byte b, byte a)
    {
        uint ret = a;
        ret <<= 8;
        ret += b;
        ret <<= 8;
        ret += g;
        ret <<= 8;
        ret += r;

        return ret;
    }

    public static readonly uint White = FromRGBA(255, 255, 255, 255);
    public static uint WhiteWithAlpha(byte alpha) => FromRGBA(255, 255, 255, alpha);

    public static readonly uint Black = FromRGBA(0, 0, 0, 255);
    public static uint BlackWithAlpha(byte alpha) => FromRGBA(0, 0, 0, alpha);

    public static readonly uint Red = FromRGBA(255, 0, 0, 255);
    public static uint RedWithAlpha(byte alpha) => FromRGBA(255, 0, 0, alpha);

    public static readonly uint Green = FromRGBA(0, 255, 0, 255);
    public static uint GreenWithAlpha(byte alpha) => FromRGBA(0, 255, 0, alpha);

    public static readonly uint Blue = FromRGBA(0, 0, 255, 255);
    public static uint BlueWithAlpha(byte alpha) => FromRGBA(0, 0, 255, alpha);

    public static readonly uint Yellow = FromRGBA(255, 255, 0, 255);
    public static uint YellowWithAlpha(byte alpha) => FromRGBA(255, 255, 0, alpha);

    public static readonly uint Cyan = FromRGBA(0, 255, 255, 255);
    public static uint CyanWithAlpha(byte alpha) => FromRGBA(0, 255, 255, alpha);

    public static readonly uint Magenta = FromRGBA(255, 0, 255, 255);
    public static uint MagentaWithAlpha(byte alpha) => FromRGBA(255, 0, 255, alpha);

    public static readonly uint Orange = FromRGBA(255, 128, 0, 255);
    public static uint OrangeWithAlpha(byte alpha) => FromRGBA(255, 128, 0, alpha);

    public static readonly uint Purple = FromRGBA(128, 0, 128, 255);
    public static uint PurpleWithAlpha(byte alpha) => FromRGBA(128, 0, 128, alpha);

    public static readonly uint Brown = FromRGBA(153, 77, 0, 255);
    public static uint BrownWithAlpha(byte alpha) => FromRGBA(153, 77, 0, alpha);

    public static readonly uint Gray = FromRGBA(128, 128, 128, 255);
    public static uint GrayWithAlpha(byte alpha) => FromRGBA(128, 128, 128, alpha);

    public static readonly uint Lime = FromRGBA(191, 255, 0, 255);
    public static uint LimeWithAlpha(byte alpha) => FromRGBA(191, 255, 0, alpha);

    public static readonly uint Teal = FromRGBA(0, 128, 128, 255);
    public static uint TealWithAlpha(byte alpha) => FromRGBA(0, 128, 128, alpha);

    public static readonly uint Pink = FromRGBA(255, 102, 179, 255);
    public static uint PinkWithAlpha(byte alpha) => FromRGBA(255, 102, 179, alpha);

    public static readonly uint Amber = FromRGBA(255, 191, 0, 255);
    public static uint AmberWithAlpha(byte alpha) => FromRGBA(255, 191, 0, alpha);

    public static readonly uint[] All =
    [
        White, Black, Red, Green, Blue, Yellow, Cyan, Magenta,
        Orange, Purple, Brown, Gray, Lime, Teal, Pink, Amber
    ];
}