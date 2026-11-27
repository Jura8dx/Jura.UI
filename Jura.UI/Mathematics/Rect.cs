using System;
using System.Runtime.InteropServices;

#nullable disable

namespace Jura.UI.Mathematics;

/// <summary>
/// A rect represents a 2D position and size with the origin point in the top-left corner.
/// </summary>
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct Rect : IEquatable<Rect>, IFormattable
{
    /// <summary>
    /// Horizontal position of this rect's origin point.
    /// </summary>
    public float x;

    /// <summary>
    /// Vertical position of this rect's origin point.
    /// </summary>
    public float y;

    /// <summary>
    /// Horizontal width of this rect.
    /// </summary>
    public float width;

    /// <summary>
    /// Vertical height of this rect.
    /// </summary>
    public float height;

    /// <summary>
    /// World-space position of this rect's origin point (top-left corner).
    /// </summary>
    public Vector2 position
    {
        readonly get => new Vector2(x, y);
        set
        {
            if (!float.IsFinite(value.x) || !float.IsFinite(value.y))
                return;

            x = value.x;
            y = value.y;
        }
    }

    /// <summary>
    /// Size delta vector of this rect.
    /// </summary>
    public Vector2 size
    {
        readonly get => new Vector2(width, height);
        set
        {
            if (!float.IsFinite(value.x) || !float.IsFinite(value.y) || value.x < 0f || value.y < 0f)
                return;

            width = value.x;
            height = value.y;
        }
    }

    public Rect(Vector2 position, Vector2 size)
    {
        x = position.x;
        y = position.y;
        width = size.x;
        height = size.y;
    }

    public Rect(float x, float y, float width, float height) : this(new Vector2(x, y), new Vector2(width, height)) { }

    public readonly bool ContainsExclusive(Vector2 point) => 
        point.x > x && point.x < x + width
        && point.y > y && point.y < y + height;

    public readonly bool ContainsInclusive(Vector2 point) => 
        point.x >= x && point.x <= x + width
        && point.y >= y && point.y <= y + height;

    public void Translate(Vector2 translation)
    {
        position += translation;
    }

    public static bool operator ==(Rect lhs, Rect rhs) => lhs.Equals(rhs);

    public static bool operator !=(Rect lhs, Rect rhs) => !lhs.Equals(rhs);

    public override bool Equals(object obj)
    {
        return obj is Rect && Equals((Rect)obj);
    }

    public readonly bool Equals(Rect other)
    {
        return x == other.x && y == other.y && 
            width == other.width && height == other.height;
    }

    public override readonly int GetHashCode()
    {
        return HashCode.Combine(x, y, width, height);
    }

    public override readonly string ToString()
    {
        return ToString(null, null);
    }

    public readonly string ToString(string format)
    {
        return ToString(format, null);
    }

    public readonly string ToString(IFormatProvider formatProvider)
    {
        return ToString(null, formatProvider);
    }

    public readonly string ToString(string format, IFormatProvider formatProvider)
    {
        return $"({x}, {y}, {width}, {height})";
    }
}
