// File: C:\Users\ChengYu\Desktop\C#\0930\3\Program.cs
using System;
using System.Windows.Forms;

namespace _3
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // .NET 6+ 的 Windows Forms 預設初始化
            ApplicationConfiguration.Initialize();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new BingoForm());
        }
    }
}
