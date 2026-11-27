using System.Runtime.InteropServices;
using Jura.UI.Mathematics;

namespace Jura.UI.Graphics
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Vertex
    {
        public Vector2 position;
        public Color32 color;
    }
}
