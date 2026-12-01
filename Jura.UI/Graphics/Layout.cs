using Jura.UI.Mathematics;
using System;

namespace Jura.UI.Graphics
{
    internal static class Layout
    {
        internal static void Calculate(Node node)
        {
            if (!node.dirty)
                return;

            Console.WriteLine("Layout Recalculated");

            LayoutChildren(node);
        }

        private static void LayoutChildren(Node node)
        {
            if (node.children.Count == 0)
                return;

            Vector2 availableSpace = new Vector2(node.Width - node.Padding.y - node.Padding.w, node.Height - node.Padding.x - node.Padding.z);
            float x = node.X + node.Padding.w;
            float y = node.Y + node.Padding.x;

            if (node.FlexDirection == FlexDirection.Column)
            {
                float height = availableSpace.y / node.children.Count;

                for(int i = 0; i < node.children.Count; i++)
                {
                    node[i].Width = availableSpace.x;
                    node[i].Height = height;
                    node[i].X = x;
                    node[i].Y = y + height * i;

                    LayoutChildren(node[i]);
                }
            }
            else if (node.FlexDirection == FlexDirection.Row)
            {
                float width = availableSpace.x / node.children.Count;

                for (int i = 0; i < node.children.Count; i++)
                {
                    node[i].Width = width;
                    node[i].Height = availableSpace.y;
                    node[i].X = x + width * i;
                    node[i].Y = y;

                    LayoutChildren(node[i]);
                }
            }
        }
    }
}
