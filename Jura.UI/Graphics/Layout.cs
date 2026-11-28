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

            float vertical = node.height - node.Padding.x - node.Padding.z;
            float horizontal = node.width - node.Padding.y - node.Padding.w;
            float x = node.x + node.Padding.w;
            float y = node.y + node.Padding.x;

            if (node.FlexDirection == FlexDirection.Column)
            {
                float height = vertical / node.children.Count;

                for(int i = 0; i < node.children.Count; i++)
                {
                    node[i].width = horizontal;
                    node[i].height = height;
                    node[i].x = x;
                    node[i].y = y + height * i;

                    LayoutChildren(node[i]);
                }
            }
            else if (node.FlexDirection == FlexDirection.Row)
            {
                float width = horizontal / node.children.Count;

                for (int i = 0; i < node.children.Count; i++)
                {
                    node[i].width = width;
                    node[i].height = vertical;
                    node[i].x = x + width * i;
                    node[i].y = y;

                    LayoutChildren(node[i]);
                }
            }
        }
    }
}
