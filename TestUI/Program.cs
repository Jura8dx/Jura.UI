using Jura.UI;

namespace TestUI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Application application = new Application("UI Test", 1200, 800);
            application.Run();
        }
    }
}
