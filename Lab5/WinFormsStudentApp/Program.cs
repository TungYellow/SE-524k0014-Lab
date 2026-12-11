using System;
using System.Windows.Forms;

namespace WinFormsStudentApp
{
    internal static class Program
    {
        /// <summary>SE Lab 5 – the Windows Forms project published to GitHub (Exercises 1–3).</summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
