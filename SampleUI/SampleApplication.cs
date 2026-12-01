using Jura.UI;
using Jura.UI.Graphics;
using Jura.UI.Mathematics;

namespace SampleUI
{
    internal class SampleApplication : Application
    {
        public SampleApplication() : base("Jura.UI Sample", 1200, 800) { }

        protected override void BuildNodeTree()
        {
            root.Padding = (20f, 20f, 20f, 20f);
            root.FlexDirection = FlexDirection.Row;

            root.children = new()
            {
                new Node()
                {
                    Padding = (20f, 20f, 20f, 20f),
                    FlexDirection = FlexDirection.Column,
                    children = { new Node(), new Node() }
                },
                new Node()
                {
                    Padding = (20f, 20f, 20f, 20f),
                    FlexDirection = FlexDirection.Column,
                    children = { new Node(), new Node() }
                }
            };
        }
    }
}
