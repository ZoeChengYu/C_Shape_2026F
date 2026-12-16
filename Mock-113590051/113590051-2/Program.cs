using System;
using System.Windows.Forms;

namespace PokerClubs
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();

            bool autoCapture = false;
            if (args != null)
            {
                foreach (var arg in args)
                {
                    if (arg.Equals("--test", StringComparison.OrdinalIgnoreCase) ||
                        arg.Equals("--capture", StringComparison.OrdinalIgnoreCase))
                    {
                        autoCapture = true;
                    }
                }
            }

            Application.Run(new Form1(autoCapture));
        }
    }
}
