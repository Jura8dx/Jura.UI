using System;
using System.Runtime.CompilerServices;
using OpenTK.Graphics.OpenGL4;
using Jura.UI.Graphics;

namespace Jura.UI.Rendering
{
    [Serializable]
    internal static class Allocator
    {
        public const int J_MAX_QUADS_PER_SCENE = 16384;

        internal static readonly Vertex[] vertices = new Vertex[J_MAX_QUADS_PER_SCENE * 4];

        internal static readonly uint[] indices = new uint[J_MAX_QUADS_PER_SCENE * 6];

        internal static int VertexBufferObject { get; private set; }

        internal static int VertexArrayObject { get; private set; }

        internal static int ElementBufferObject { get; private set; }

        internal static void Initialize()
        {
            for (uint i = 0, j = 0, k = 0; i < J_MAX_QUADS_PER_SCENE; i++)
            {
                indices[k + 0] = j + 0;
                indices[k + 1] = j + 1;
                indices[k + 2] = j + 2;
                indices[k + 3] = j + 2;
                indices[k + 4] = j + 3;
                indices[k + 5] = j + 0;

                j += 4;
                k += 6;
            }

            int stride = Unsafe.SizeOf<Vertex>();

            VertexArrayObject = GL.GenVertexArray();
            GL.BindVertexArray(VertexArrayObject);

            VertexBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * stride, IntPtr.Zero, BufferUsageHint.DynamicDraw);

            ElementBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ElementBufferObject);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.StaticDraw);

            // Position
            GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, stride, 0);
            GL.EnableVertexAttribArray(0);

            // Color
            GL.VertexAttribPointer(1, 4, VertexAttribPointerType.UnsignedByte, true, stride, 2 * sizeof(float));
            GL.EnableVertexAttribArray(1);

            // UV0
            GL.VertexAttribPointer(2, 2, VertexAttribPointerType.HalfFloat, false, stride, 2 * sizeof(float) + 4 * sizeof(byte));
            GL.EnableVertexAttribArray(2);

            GL.BindVertexArray(0);
        }
    }
}
