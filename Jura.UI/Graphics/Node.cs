using System;
using System.Collections;
using System.Collections.Generic;
using Jura.UI.Mathematics;

namespace Jura.UI.Graphics
{
    public class Node : IEnumerable<Node>
    {
        public int vertexOffset { get; set; } = -1;

        public bool dirty { get; set; } = true;

        public List<Node> children = [];

        public Node? parent { get; internal set; }

        public Node root => parent == null ? this : parent.root;

        #region Layout Settings

        private float x;
        public float X { get { return x; } set { if (value != x) x = value; } }

        private float y;
        public float Y { get { return y; } set { if (value != y) y = value; } }

        private float width;
        public float Width { get { return width; } set { if (value != width) width = value; } }

        private float height;
        public float Height { get { return height; } set { if (value != height) height = value; } }

        private Vector4 padding;
        public Vector4 Padding { get { return padding; } set { if (padding != value) padding = value; } }

        private Vector4 margin;

        public Vector4 Margin { get { return margin; } set { if (margin != value) margin = value; } }

        private FlexDirection flexDirection;
        public FlexDirection FlexDirection { get { return flexDirection; } set { if (flexDirection != value) flexDirection = value; } }

        public Color backgroundColor = RandomBackgroundColor();

        public static Color RandomBackgroundColor()
        {
            Random random = new Random();
            byte r = (byte)Mathf.Round(random.NextSingle() * 255f);
            byte g = (byte)Mathf.Round(random.NextSingle() * 255f);
            byte b = (byte)Mathf.Round(random.NextSingle() * 255f);
            return new Color(r, g, b);
        }

        #endregion

        #region IEnumerable

        public Node this[int i] => children[i];

        public IEnumerator<Node> GetEnumerator()
        {
            foreach (Node node in children)
                yield return node;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        #endregion

        public void Add(Node child)
        {
            ArgumentNullException.ThrowIfNull(child);

            if (child == this)
                throw new InvalidOperationException("A node may not be its own child.");

            for(Node? node = this; node != null; node = node.parent)
            {
                if (node == child)
                    throw new InvalidOperationException("A node may not be added to one of its own descendants.");
            }

            child.parent?.Remove(child);
            child.parent = this;
            children.Add(child);

            Invalidate();
            child.Invalidate();
        }

        public void Remove(Node child)
        {
            if (children.Remove(child))
            {
                child.parent = null;
                Invalidate();
                child.Invalidate();
            }
        }

        internal void BuildGeometry(Span<Vertex> slice)
        {
            slice[0] = new Vertex(x, y, backgroundColor, 0f, 1f);
            slice[1] = new Vertex(x + width, y, backgroundColor, 1f, 1f);
            slice[2] = new Vertex(x + width, y + height, backgroundColor, 1f, 0f);
            slice[3] = new Vertex(x, y + height, backgroundColor, 0f, 0f);
        }

        internal void Invalidate() => dirty = true;

        internal void Validate() => dirty = false;
    }
}
