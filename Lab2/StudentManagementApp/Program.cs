using System;
using System.Windows.Forms;
using StudentManagementApp.Forms;

namespace StudentManagementApp
{
    /// <summary>Lab 2 – Homework: Student Management (Login → MainForm with menu → CRUD forms + enrollment sub-form).</summary>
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
