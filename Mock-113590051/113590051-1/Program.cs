using System;
using System.Windows.Forms;

namespace Bingo7x7
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();

            bool autoCapture = false;
            bool startWithFixed = false;

            if (args != null)
            {
                foreach (var arg in args)
                {
                    if (arg.Equals("--test", StringComparison.OrdinalIgnoreCase) ||
                        arg.Equals("--capture", StringComparison.OrdinalIgnoreCase))
                    {
                        autoCapture = true;
                    }
                    else if (arg.Equals("--fixed", StringComparison.OrdinalIgnoreCase))
                    {
                        startWithFixed = true;
                    }
                }
            }

            Application.Run(new Form1(autoCapture, startWithFixed));
        }
    }
}
