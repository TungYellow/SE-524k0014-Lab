using System;
using System.Windows.Forms;

namespace Lab1_WinFormsControls
{
    internal static class Program
    {
        /// <summary>SE Lab 1 – Windows Forms controls (Exercises 1–20). Developed by Nguyễn Tùng Anh – 524K0014.</summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
