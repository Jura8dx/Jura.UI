using System;
using System.Runtime.InteropServices;

namespace Jura.UI.Mathematics;

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct Color : IEquatable<Color>
{
    public byte r;

    public byte g;

    public byte b;

    public byte a;

    public Color(byte r, byte g, byte b)
    {
        this.r = r;
        this.g = g;
        this.b = b;
        a = byte.MaxValue;
    }

    public Color(byte r, byte g, byte b, byte a)
    {
        this.r = r;
        this.g = g;
        this.b = b;
        this.a = a;
    }

    public static Color white => new Color(255, 255, 255);

    public static Color black => new Color(0, 0, 0);

    public static Color clear => new Color(0, 0, 0, 0);

    public static Color red => new Color(255, 0, 0);

    public static Color green => new Color(0, 255, 0);

    public static Color blue => new Color(0, 0, 255);

    public static bool operator ==(Color l, Color r) => l.Equals(r);

    public static bool operator !=(Color l, Color r) => !l.Equals(r);

    public override readonly bool Equals(object? obj)
    {
        return obj is Color c && Equals(c);
    }

    public readonly bool Equals(Color other)
    {
        return 
            r == other.r &&
            g == other.g &&
            b == other.b &&
            a == other.a;
    }

    public override readonly int GetHashCode()
    {
        return HashCode.Combine(r, g, b, a);
    }

    public override readonly string ToString()
    {
        return $"({r}, {g}, {b}, {a})";
    }
}
