using System;
using System.Windows.Forms;
using SchoolWinFormUI.Forms;

namespace SchoolWinFormUI
{
    /// <summary>SE Lab 3 – Homework: School Management System with 3-Tier Architecture.</summary>
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) return;
                Application.Run(new MainForm(login.LoggedInUser));
            }
        }
    }
}
