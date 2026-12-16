using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace _113590051_2
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            var form = new Form1();
            if (args.Length > 0 && args[0] == "--screenshot")
            {
                try
                {
                    using var bmp = new Bitmap(form.ClientSize.Width, form.ClientSize.Height);
                    form.RenderToBitmap(bmp);
                    string outPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshot.png");
                    bmp.Save(outPath, System.Drawing.Imaging.ImageFormat.Png);
                    File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshot.txt"), "OK: " + outPath);
                }
                catch (Exception ex)
                {
                    File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error.txt"), ex.ToString());
                }
                return;
            }
            Application.Run(form);
        }
    }
}
