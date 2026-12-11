using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsStudentApp
{
    /// <summary>
    /// Small student list used to practise Git in Visual Studio: create → commit → push,
    /// then (Exercise 3) both collaborators edit this form and resolve the merge conflict.
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly BindingList<Student> students = new BindingList<Student>
        {
            new Student { StudentID = "524K0014", FullName = "Nguyễn Tùng Anh", Major = "Computer Science", GPA = 3.6 },
            new Student { StudentID = "524K0036", FullName = "Đoàn Đức Nam", Major = "Computer Science", GPA = 3.5 }
        };

        public Form1()
        {
            InitializeComponent();
            dgvStudents.DataSource = students;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Student ID and name are required.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(txtGpa.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double gpa) || gpa < 0 || gpa > 4)
            {
                MessageBox.Show("GPA must be a number from 0 to 4 (e.g. 3.5).", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (students.Any(s => s.StudentID.Equals(txtId.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("This Student ID already exists.", Text);
                return;
            }
            students.Add(new Student { StudentID = txtId.Text.Trim(), FullName = txtName.Text.Trim(), Major = txtMajor.Text.Trim(), GPA = gpa });
            txtId.Clear(); txtName.Clear(); txtMajor.Clear(); txtGpa.Clear();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow?.DataBoundItem is Student s) students.Remove(s);
        }
    }
}
