using System;
using System.Runtime.InteropServices;
using Jura.UI.Mathematics;

namespace Jura.UI.Graphics
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Vertex
    {
        public Vector2 position;
        public uint color;
        public Half2 uv0;

        public Vertex(Vector2 position, Half2 uv0)
        {
            this.position = position;
            color = uint.MaxValue; // White
            this.uv0 = uv0;
        }

        public Vertex(Vector2 position, Color color, Half2 uv0)
        {
            this.position = position;
            this.color = (uint)((color.a << 24) | (color.b << 16) | (color.g << 8) | color.r);
            this.uv0 = uv0;
        }

        public Vertex(float x, float y, Color color, float u, float v) : this(new Vector2(x, y), color, new Half2((Half)u, (Half)v)) { }
    }
}
