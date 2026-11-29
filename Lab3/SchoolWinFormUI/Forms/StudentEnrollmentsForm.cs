using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BLL;

namespace SchoolWinFormUI.Forms
{
    /// <summary>Sub-form: enrollments per course, using EnrollmentService (BLL) instead of inline SQL.</summary>
    public class StudentEnrollmentsForm : Form
    {
        private readonly EnrollmentService _enrollments = new EnrollmentService();
        private readonly StudentService _students = new StudentService();
        private readonly CourseService _courses = new CourseService();
        private readonly ComboBox comboBoxCourses = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        private readonly ComboBox comboBoxStudents = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
        private readonly ComboBox comboBoxMoveTo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
        private readonly DataGridView dataGridView1 = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        public StudentEnrollmentsForm()
        {
            Text = "Student Enrollments – Developed by Nguyễn Tùng Anh";
            ClientSize = new Size(950, 520);
            Font = new Font("Segoe UI", 9.5F);
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 92, Padding = new Padding(8) };
            top.Controls.AddRange(new Control[] { Lbl("Course:"), comboBoxCourses, Lbl("Student:"), comboBoxStudents, Lbl("Move to:"), comboBoxMoveTo });
            top.SetFlowBreak(comboBoxMoveTo, true);
            top.Controls.Add(Btn("Add", (s, e) => Run(() => _enrollments.Enroll((int)comboBoxStudents.SelectedValue, CourseId))));
            top.Controls.Add(Btn("Update", (s, e) => WithRow(id => _enrollments.Move(id, CourseId, (int)comboBoxMoveTo.SelectedValue))));
            top.Controls.Add(Btn("Delete", (s, e) => WithRow(id => _enrollments.Remove(id, CourseId))));
            top.Controls.Add(Btn("Refresh", (s, e) => LoadData()));
            top.Controls.Add(new Label { Text = "Developed by Nguyễn Tùng Anh", AutoSize = true, Margin = new Padding(25, 8, 0, 0),
                ForeColor = Color.FromArgb(0, 84, 147), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) });
            Controls.Add(dataGridView1);
            Controls.Add(top);
            Load += (s, e) => Init();
        }

        private int CourseId => (int)comboBoxCourses.SelectedValue;
        private static Label Lbl(string t) => new Label { Text = t, AutoSize = true, Margin = new Padding(6, 8, 3, 0) };
        private static Button Btn(string t, EventHandler h) { var b = new Button { Text = t, Size = new Size(95, 32) }; b.Click += h; return b; }

        private void Init()
        {
            try
            {
                var courses = _courses.GetAll();
                comboBoxCourses.DisplayMember = comboBoxMoveTo.DisplayMember = "CourseName";
                comboBoxCourses.ValueMember = comboBoxMoveTo.ValueMember = "CourseID";
                comboBoxMoveTo.DataSource = courses.ToList();
                comboBoxStudents.DisplayMember = "StudentName";
                comboBoxStudents.ValueMember = "StudentID";
                comboBoxStudents.DataSource = _students.GetAll();
                comboBoxCourses.DataSource = courses;
                comboBoxCourses.SelectedIndexChanged += (s, e) => LoadData();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Cannot load data: " + ex.GetBaseException().Message); }
        }

        private void LoadData()
        {
            if (comboBoxCourses.SelectedValue == null) return;
            var students = _students.GetAll().ToDictionary(s => s.StudentID, s => s.StudentName);
            dataGridView1.DataSource = _enrollments.GetByCourse(CourseId)
                .Select(x => new { x.StudentID, StudentName = students.TryGetValue(x.StudentID, out var n) ? n : "?", x.CourseID, Course = comboBoxCourses.Text })
                .ToList();
        }

        private void WithRow(Action<int> action)
        {
            if (dataGridView1.CurrentRow == null) { MessageBox.Show("Select an enrollment first."); return; }
            int studentId = (int)dataGridView1.CurrentRow.Cells["StudentID"].Value;
            Run(() => action(studentId));
        }

        private void Run(Action action)
        {
            try { action(); LoadData(); }
            catch (BusinessException ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.GetBaseException().Message, Text); }
        }
    }
}
