using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Jura.UI.Graphics;
using Jura.UI.Mathematics;
using Jura.UI.Layout;
using Jura.UI.Resources;

namespace Jura.UI.Rendering
{
    public static class Renderer
    {
        private static int nextOffset = 0;

        private static Matrix4 currentViewportProjection;

        public static void RenderFrame(Node tree, float viewportX, float viewportY)
        {
            // Calculate layout

            int min = int.MaxValue;
            int max = int.MinValue;

            UpdateNodeRecursive(tree, ref min, ref max);

            if(min < max)
            {
                int stride = Unsafe.SizeOf<Vertex>();
                int count = max - min;
                ReadOnlySpan<Vertex> slice = Allocator.vertices.AsSpan(min, count);

                GL.BindBuffer(BufferTarget.ArrayBuffer, Allocator.VertexBufferObject);
                GL.BufferSubData(BufferTarget.ArrayBuffer, min * stride, count * stride, ref MemoryMarshal.GetReference(slice));
            }

            int activeQuadCount = nextOffset / 4;
            if(activeQuadCount > 0)
            {
                ApplicationResources.textures["white-pixel"].Use(TextureUnit.Texture0);
                Shader shader = ApplicationResources.shaders["ui-default"];
                shader.Use();

                Matrix4.CreateOrthographicOffCenter(0f, viewportX, viewportY, 0f, -1f, 1f, out currentViewportProjection);
                GL.UniformMatrix4(shader["ViewportProj"], false, ref currentViewportProjection);

                GL.BindVertexArray(Allocator.VertexArrayObject);
                GL.DrawElements(PrimitiveType.Triangles, activeQuadCount * 6, DrawElementsType.UnsignedInt, 0);
            }
        }

        private static void UpdateNodeRecursive(Node node, ref int min, ref int max)
        {
            // If vertexOffset is -1, this is the first time the renderer has seen it, create new geometry
            if (node.vertexOffset == -1)
            {
                // If one more quad would exceed the buffer's capacity
                if (nextOffset + 4 > Allocator.J_MAX_QUADS_PER_SCENE * 4)
                    throw new InvalidOperationException("Maximum vertex capacity exceeded. Consider increasing the buffer size.");

                node.vertexOffset = nextOffset;
                nextOffset += 4;
                Node.Invalidate(node);
            }

            if (node.dirty)
            {
                Console.WriteLine("BUILD GEOMETRY");
                Span<Vertex> slice = Allocator.vertices.AsSpan(node.vertexOffset, 4);
                node.BuildGeometry(slice);

                min = Mathf.Min(min, node.vertexOffset);
                max = Mathf.Max(min, node.vertexOffset + 4);

                Node.Validate(node);
            }

            foreach(Node n in node)
                UpdateNodeRecursive(n, ref min, ref max);
        }
    }
}
