using System;
using System.Windows.Forms;
using WinFormUI.Forms;

namespace WinFormUI
{
    /// <summary>
    /// SE Lab 3 – Exercise 1–3 (Presentation layer). Start: LoginForm (Ex 2) → MainForm (Ex 3) → CustomerForm (Ex 1), Products, Suppliers.
    /// Run with argument "customer" to open only Exercise 1's CustomerForm.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length > 0 && args[0] == "customer") { Application.Run(new CustomerForm()); return; }
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) return;
                Application.Run(new MainForm(login.LoggedInUser));
            }
        }
    }
}
