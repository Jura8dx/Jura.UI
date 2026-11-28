using System;
using System.Collections;
using System.Collections.Generic;
using Jura.UI.Graphics;
using Jura.UI.Mathematics;

namespace Jura.UI.Layout
{
    public class Node : IEnumerable<Node>
    {
        internal int vertexOffset { get; set; } = -1;

        internal bool dirty { get; private set; } = true;

        internal readonly List<Node> children = [];

        /// <summary>
        /// This value may only be null if this node is a <see cref="NodeTree"/>
        /// </summary>
        public Node? parent { get; internal set; }

        public Node root => parent == null ? this : parent.root;

        #region Layout Settings

        private float x;

        public float X
        {
            get => x;
            set
            {
                if (x == value)
                    return;

                x = value;
                Invalidate(this);
            }
        }

        private float y;

        public float Y
        {
            get => y;
            set
            {
                if (y == value)
                    return;

                y = value;
                Invalidate(this);
            }
        }

        private float zvalue;

        public float ZValue
        {
            get => zvalue;
            set
            {
                if (zvalue == value)
                    return;

                zvalue = value;
                Invalidate(this);
            }
        }

        public Vector2 DrawPosition => new Vector2(x, y);

        private float width;

        public float DrawWidth
        {
            get => width;
            set
            {
                if (width == value)
                    return;

                width = value;
                Invalidate(this);
            }
        }

        private float height;

        public float DrawHeight
        {
            get => height;
            set
            {
                if (height == value)
                    return;

                height = value;
                Invalidate(this);
            }
        }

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

            // Super ugly line of code, can't think of a better way to do this check
            for(Node? node = this; node != null; node = node.parent)
            {
                if (node == child)
                    throw new InvalidOperationException("A node may not be added to one of its own descendants.");
            }

            child.parent?.Remove(child);
            child.parent = this;
            children.Add(child);

            Invalidate(this);
            Invalidate(child);
        }

        public void Remove(Node child)
        {
            if (children.Remove(child))
            {
                child.parent = null;
                Invalidate(this);
                Invalidate(child);
            }
        }

        internal void BuildGeometry(Span<Vertex> slice)
        {
            slice[0] = new Vertex(x, y, backgroundColor, 0f, 1f);
            slice[1] = new Vertex(x + width, y, backgroundColor, 1f, 1f);
            slice[2] = new Vertex(x + width, y + height, backgroundColor, 1f, 0f);
            slice[3] = new Vertex(x, y + height, backgroundColor, 0f, 0f);
        }

        internal static void Invalidate(Node node) => node.dirty = true;

        internal static void Validate(Node node) => node.dirty = false;
    }
}
