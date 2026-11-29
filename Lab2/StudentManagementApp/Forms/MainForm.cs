using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentManagementApp.Forms
{
    /// <summary>Main form with MenuStrip: File, Students, Courses, Instructors, Departments.</summary>
    public class MainForm : Form
    {
        private readonly MenuStrip menuStrip1 = new MenuStrip();

        public MainForm(string user)
        {
            Text = "Student Management System – SE Lab 2";
            ClientSize = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;
            IsMdiContainer = true;

            var file = new ToolStripMenuItem("File");
            file.DropDownItems.Add(new ToolStripMenuItem("Exit", null, exitToolStripMenuItem_Click));
            var students = new ToolStripMenuItem("Students");
            students.DropDownItems.Add(new ToolStripMenuItem("View Students", null, viewStudentsToolStripMenuItem_Click));
            students.DropDownItems.Add(new ToolStripMenuItem("Student Enrollments", null, (s, e) => Open(new StudentEnrollmentsForm())));
            var courses = new ToolStripMenuItem("Courses");
            courses.DropDownItems.Add(new ToolStripMenuItem("View Courses", null, viewCoursesToolStripMenuItem_Click));
            var instructors = new ToolStripMenuItem("Instructors");
            instructors.DropDownItems.Add(new ToolStripMenuItem("View Instructors", null, viewInstructorsToolStripMenuItem_Click));
            var departments = new ToolStripMenuItem("Departments");
            departments.DropDownItems.Add(new ToolStripMenuItem("View Departments", null, viewDepartmentsToolStripMenuItem_Click));
            menuStrip1.Items.AddRange(new ToolStripItem[] { file, students, courses, instructors, departments });
            MainMenuStrip = menuStrip1;
            Controls.Add(menuStrip1);

            var status = new StatusStrip();
            status.Items.Add(new ToolStripStatusLabel($"Logged in as: {user}") { Spring = true, TextAlign = ContentAlignment.MiddleLeft });
            status.Items.Add(new ToolStripStatusLabel("Developed by Nguyễn Tùng Anh – 524K0014"));
            Controls.Add(status);
        }

        private void Open(Form f)
        {
            f.MdiParent = this;
            f.WindowState = FormWindowState.Maximized;
            f.Show();
        }

        private void viewStudentsToolStripMenuItem_Click(object sender, EventArgs e) => Open(new StudentsForm());
        private void viewCoursesToolStripMenuItem_Click(object sender, EventArgs e) => Open(new CoursesForm());
        private void viewInstructorsToolStripMenuItem_Click(object sender, EventArgs e) => Open(new InstructorsForm());
        private void viewDepartmentsToolStripMenuItem_Click(object sender, EventArgs e) => Open(new DepartmentsForm());
        private void exitToolStripMenuItem_Click(object sender, EventArgs e) => Application.Exit();
    }
}
