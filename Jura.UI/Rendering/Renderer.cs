using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Jura.UI.Graphics;
using Jura.UI.Mathematics;
using Jura.UI.Resources;

namespace Jura.UI.Rendering
{
    public static partial class Renderer
    {
        public const int J_MAX_QUADS_PER_SCENE = 16384;

        internal static readonly Vertex[] vertices = new Vertex[J_MAX_QUADS_PER_SCENE * 4];

        internal static readonly uint[] indices = new uint[J_MAX_QUADS_PER_SCENE * 6];

        private static int nextOffset = 0;

        private static Matrix4 currentViewportProjection;

        private static bool viewportDirty = true;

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
            GL.BufferData(BufferTarget.ElementArrayBuffer, (IntPtr)(indices.Length * sizeof(uint)), indices, BufferUsageHint.StaticDraw);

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

        public static void RenderFrame(Node tree)
        {
            Layout.Calculate(tree);

            int min = int.MaxValue;
            int max = int.MinValue;

            UpdateNodeRecursive(tree, ref min, ref max);

            if(min < max)
            {
                int stride = Unsafe.SizeOf<Vertex>();
                int count = max - min;
                ReadOnlySpan<Vertex> slice = vertices.AsSpan(min, count);

                GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
                GL.BufferSubData(BufferTarget.ArrayBuffer, min * stride, count * stride, ref MemoryMarshal.GetReference(slice));
            }

            int activeQuadCount = nextOffset / 4;
            if(activeQuadCount > 0)
            {
                ApplicationResources.textures["white-pixel"].Use(TextureUnit.Texture0);
                Shader shader = ApplicationResources.shaders["ui-default"];
                shader.Use();

                if (viewportDirty)
                {
                    GL.UniformMatrix4(shader["ViewportProj"], false, ref currentViewportProjection);
                    viewportDirty = false;
                }

                GL.BindVertexArray(VertexArrayObject);
                GL.DrawElements(PrimitiveType.Triangles, activeQuadCount * 6, DrawElementsType.UnsignedInt, 0);
            }
        }

        private static void UpdateNodeRecursive(Node node, ref int min, ref int max)
        {
            // If vertexOffset is -1, this is the first time the renderer has seen it, create new geometry
            if (node.vertexOffset == -1)
            {
                // If one more quad would exceed the buffer's capacity
                if (nextOffset + 4 > J_MAX_QUADS_PER_SCENE * 4)
                    throw new InvalidOperationException("Maximum vertex capacity exceeded. Consider increasing the buffer size.");

                node.vertexOffset = nextOffset;
                nextOffset += 4;
                node.Invalidate();
            }

            if (node.dirty)
            {
                Span<Vertex> slice = vertices.AsSpan(node.vertexOffset, 4);
                node.BuildGeometry(slice);

                min = Mathf.Min(min, node.vertexOffset);
                max = Mathf.Max(min, node.vertexOffset + 4);

                node.Validate();
            }

            foreach(Node n in node)
                UpdateNodeRecursive(n, ref min, ref max);
        }

        public static void UpdateViewport(float x, float y)
        {
            Matrix4.CreateOrthographicOffCenter(0f, x, y, 0f, -1f, 1f, out currentViewportProjection);
            viewportDirty = true;
        }
    }
}
