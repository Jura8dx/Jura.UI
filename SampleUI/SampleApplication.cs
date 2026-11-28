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

            Node leftPane = new Node()
            {
                Padding = (20f, 20f, 20f, 20f),
                FlexDirection = FlexDirection.Column
            };

            leftPane.Add(new Node());
            leftPane.Add(new Node());

            Node rightPane = new Node()
            {
                Padding = (20f, 20f, 20f, 20f),
                FlexDirection = FlexDirection.Column
            };

            rightPane.Add(new Node());
            rightPane.Add(new Node());

            root.Add(leftPane);
            root.Add(rightPane);
        }
    }
}
