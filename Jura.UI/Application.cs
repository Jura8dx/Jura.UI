using System;
using System.IO;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Jura.UI.Graphics;
using Jura.UI.Resources;
using Jura.UI.Rendering;
using Jura.UI.Mathematics;

namespace Jura.UI
{
    public abstract class Application(string title, int width, int height) 
        : GameWindow(GameWindowSettings.Default, new NativeWindowSettings()
        {
            ClientSize = (width, height),
            Title = title,
            Vsync = VSyncMode.On
        })
    {
        public Node root { get; } = [];

        protected virtual void BuildNodeTree() { }

        protected virtual void CreateApplicationResources() { }

        protected override void OnLoad()
        {
            base.OnLoad();
            RecalculateViewport(FramebufferSize.X, FramebufferSize.Y);

            GL.Disable(EnableCap.DepthTest);
            GL.ClearColor(0f, 0f, 0f, 1f);

            Renderer.Initialize();
            CreateApplicationResources_Internal();
            BuildNodeTree();
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);

            if (KeyboardState.IsKeyPressed(Keys.Space))
                InvalidateRecursive(root);
        }

        private void InvalidateRecursive(Node node)
        {
            node.Invalidate();
            foreach (Node child in node)
                InvalidateRecursive(child);
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            Renderer.RenderFrame(root);
            SwapBuffers();
        }

        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);
            RecalculateViewport(e.Width, e.Height);
        }

        private void RecalculateViewport(int x, int y)
        {
            GL.Viewport(0, 0, x, y);
            root.X = 0f;
            root.Y = 0f;
            root.Width = x;
            root.Height = y;
            InvalidateRecursive(root);
            Renderer.UpdateViewport(x, y);
        }

        private void CreateApplicationResources_Internal()
        {
            string shaders = Path.Combine(AppContext.BaseDirectory, @"Datafiles\Shaders");
            string textures = Path.Combine(AppContext.BaseDirectory, @"Datafiles\Textures");

            ApplicationResources.shaders.Add("ui-default", Shader.Load(shaders, "ui-default"));
            ApplicationResources.textures.Add("white-pixel", Texture.Load(textures, "white-pixel.png"));

            CreateApplicationResources();
        }
    }
}
