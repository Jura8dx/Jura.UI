using Jura.UI;
using Jura.UI.Layout;
using Jura.UI.Mathematics;

namespace SampleUI
{
    internal class SampleApplication : Application
    {
        public SampleApplication() : base("Jura.UI Sample", 1200, 800) { }

        protected override void BuildNodeTree()
        {
            Node poop = new Node()
            {
                X = 0f,
                Y = 0f,
                DrawWidth = 100f,
                DrawHeight = 100f,
                backgroundColor = Color.white
            };

            poop.Add(new Node()
            {
                X = 10f,
                Y = 10f,
                DrawWidth = 80f,
                DrawHeight = 80f,
                backgroundColor = Color.red
            });

            root.Add(poop);
        }
    }
}
