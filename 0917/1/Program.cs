using System;
using System.Windows.Forms;

namespace GuessNumberGame
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            PlayGuessAB game = new PlayGuessAB();
            bool autoCapture = false;

            if (args != null)
            {
                foreach (var arg in args)
                {
                    if (arg.Equals("--capture", StringComparison.OrdinalIgnoreCase) ||
                        arg.Equals("--auto", StringComparison.OrdinalIgnoreCase))
                    {
                        autoCapture = true;
                    }
                    else if (game.validNumber(arg))
                    {
                        game.Number = arg;
                    }
                }
            }

            Application.Run(new Form1(game, autoCapture));
        }
    }
}
