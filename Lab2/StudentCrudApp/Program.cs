using System;
using System.Windows.Forms;

namespace StudentCrudApp
{
    /// <summary>Lab 2 – Exercise 2: DataGridView CRUD on tblStudents (SchoolDB).</summary>
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new TableCrudForm("tblStudents", "StudentID",
                new[] { "StudentName", "DateOfBirth", "City", "Age", "YearOfEnroll", "Major", "GPA" },
                "Students (Lab 2 – Exercise 2)"));
        }
    }
}
