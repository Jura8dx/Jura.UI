using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Jura.UI.Mathematics;

[StructLayout(LayoutKind.Sequential)]
public struct Half2 : IEquatable<Half2>
{
    public Half x = (Half)0f;

    public Half y = (Half)0f;

    public Half2(Half x, Half y)
    {
        this.x = x;
        this.y = y;
    }

    public static bool operator ==(Half2 lhs, Half2 rhs) => lhs.Equals(rhs);

    public static bool operator !=(Half2 lhs, Half2 rhs) => !lhs.Equals(rhs);

    public override readonly bool Equals(object? obj)
    {
        return obj is Half2 c && Equals(c);
    }

    public readonly bool Equals(Half2 other)
    {
        return
            x == other.x &&
            y == other.y;
    }

    public override readonly int GetHashCode()
    {
        return HashCode.Combine(x, y);
    }

    public override readonly string ToString()
    {
        return $"({x}, {y})";
    }
}
