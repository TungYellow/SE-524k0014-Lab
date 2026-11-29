using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DAL;

namespace SchoolWinFormUI.Forms
{
    /// <summary>Homework – Lab 2 School Management System rebuilt on 3 tiers (UI → BLL → DAL/EF).</summary>
    public class MainForm : Form
    {
        public MainForm(string user)
        {
            Text = "School Management System – 3-Tier (SE Lab 3 Homework)";
            ClientSize = new Size(1000, 620);
            StartPosition = FormStartPosition.CenterScreen;
            IsMdiContainer = true;

            var menu = new MenuStrip();
            var file = new ToolStripMenuItem("File");
            file.DropDownItems.Add("Exit", null, (s, e) => Application.Exit());
            var students = new ToolStripMenuItem("Students");
            students.DropDownItems.Add("View Students", null, (s, e) => Open(StudentsForm()));
            students.DropDownItems.Add("Student Enrollments", null, (s, e) => Open(new StudentEnrollmentsForm()));
            var courses = new ToolStripMenuItem("Courses");
            courses.DropDownItems.Add("View Courses", null, (s, e) => Open(CoursesForm()));
            var instructors = new ToolStripMenuItem("Instructors");
            instructors.DropDownItems.Add("View Instructors", null, (s, e) => Open(InstructorsForm()));
            var departments = new ToolStripMenuItem("Departments");
            departments.DropDownItems.Add("View Departments", null, (s, e) => Open(DepartmentsForm()));
            menu.Items.AddRange(new ToolStripItem[] { file, students, courses, instructors, departments });
            MainMenuStrip = menu;
            Controls.Add(menu);

            var status = new StatusStrip();
            status.Items.Add(new ToolStripStatusLabel("Logged in as: " + user) { Spring = true, TextAlign = ContentAlignment.MiddleLeft });
            status.Items.Add(new ToolStripStatusLabel("Developed by Nguyễn Tùng Anh – 524K0014"));
            Controls.Add(status);
        }

        private void Open(Form f)
        {
            f.MdiParent = this;
            f.WindowState = FormWindowState.Maximized;
            f.Show();
        }

        private static Form StudentsForm()
        {
            var svc = new StudentService();
            return new EntityCrudForm("Students", () => svc.GetAll(), () => new Student { YearOfEnroll = DateTime.Now.Year, Age = 18 },
                o => svc.Add((Student)o), o => svc.Update((Student)o), o => svc.Delete(((Student)o).StudentID));
        }

        private static Form CoursesForm()
        {
            var svc = new CourseService();
            return new EntityCrudForm("Courses", () => svc.GetAll(), () => new Course { Credits = 3, DepartmentID = 1, InstructorID = 1 },
                o => svc.Add((Course)o), o => svc.Update((Course)o), o => svc.Delete(((Course)o).CourseID));
        }

        private static Form InstructorsForm()
        {
            var svc = new InstructorService();
            return new EntityCrudForm("Instructors", () => svc.GetAll(), () => new Instructor { DepartmentID = 1 },
                o => svc.Add((Instructor)o), o => svc.Update((Instructor)o), o => svc.Delete(((Instructor)o).InstructorID));
        }

        private static Form DepartmentsForm()
        {
            var svc = new DepartmentService();
            return new EntityCrudForm("Departments", () => svc.GetAll(), () => new Department(),
                o => svc.Add((Department)o), o => svc.Update((Department)o), o => svc.Delete(((Department)o).DepartmentID));
        }
    }
}
