using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace StudentManagementApp.Forms
{
    /// <summary>
    /// Sub-form: enrollments of the course chosen in comboBoxCourses (loaded by stored procedure GetCourses).
    /// Improvements on the handout: the student is chosen from a ComboBox (no hard-coded StudentID = 1),
    /// and Update/Delete use the full key (StudentID, CourseID) so only one enrollment row is touched.
    /// </summary>
    public class StudentEnrollmentsForm : Form
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["SchoolDBConnectionString"].ConnectionString;
        private readonly ComboBox comboBoxCourses = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        private readonly ComboBox comboBoxStudents = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
        private readonly DataGridView dataGridView1 = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        private bool loading;

        public StudentEnrollmentsForm()
        {
            Text = "Student Enrollments – Developed by Nguyễn Tùng Anh";
            ClientSize = new Size(900, 500);
            Font = new Font("Segoe UI", 9.5F);

            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 90, Padding = new Padding(8) };
            top.Controls.Add(new Label { Text = "Course:", AutoSize = true, Margin = new Padding(3, 8, 3, 0) });
            top.Controls.Add(comboBoxCourses);
            top.Controls.Add(new Label { Text = "Student:", AutoSize = true, Margin = new Padding(15, 8, 3, 0) });
            top.Controls.Add(comboBoxStudents);
            top.SetFlowBreak(comboBoxStudents, true);
            AddButton(top, "Add", btnAdd_Click);
            AddButton(top, "Update", btnUpdate_Click);
            AddButton(top, "Delete", btnDelete_Click);
            AddButton(top, "Refresh", btnRefresh_Click);
            top.Controls.Add(new Label { Text = "Developed by Nguyễn Tùng Anh", AutoSize = true, Margin = new Padding(25, 8, 0, 0),
                ForeColor = Color.FromArgb(0, 84, 147), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) });

            Controls.Add(dataGridView1);
            Controls.Add(top);
            Load += StudentEnrollmentsForm_Load;
            comboBoxCourses.SelectedIndexChanged += comboBoxCourses_SelectedIndexChanged;
        }

        private static void AddButton(Control parent, string text, EventHandler handler)
        {
            var b = new Button { Text = text, Name = "btn" + text, Size = new Size(95, 32) };
            b.Click += handler;
            parent.Controls.Add(b);
        }

        private void StudentEnrollmentsForm_Load(object sender, EventArgs e)
        {
            try
            {
                loading = true;
                LoadCourses();
                LoadStudents();
                loading = false;
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot load data: " + ex.Message);
            }
        }

        private void LoadCourses()
        {
            using (var connection = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("GetCourses", connection) { CommandType = CommandType.StoredProcedure })
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);
                comboBoxCourses.DisplayMember = "CourseName";
                comboBoxCourses.ValueMember = "CourseID";
                comboBoxCourses.DataSource = table;
            }
        }

        private void LoadStudents()
        {
            using (var connection = new SqlConnection(connectionString))
            using (var adapter = new SqlDataAdapter("SELECT StudentID, StudentName FROM tblStudents ORDER BY StudentName", connection))
            {
                var table = new DataTable();
                adapter.Fill(table);
                comboBoxStudents.DisplayMember = "StudentName";
                comboBoxStudents.ValueMember = "StudentID";
                comboBoxStudents.DataSource = table;
            }
        }

        private void LoadData()
        {
            if (loading || comboBoxCourses.SelectedValue == null) return;
            int courseID = Convert.ToInt32(comboBoxCourses.SelectedValue);
            using (var connection = new SqlConnection(connectionString))
            using (var adapter = new SqlDataAdapter(
                "SELECT sc.StudentID, s.StudentName, sc.CourseID, c.CourseName FROM tblStudentCourses sc " +
                "JOIN tblStudents s ON s.StudentID = sc.StudentID JOIN tblCourses c ON c.CourseID = sc.CourseID " +
                "WHERE sc.CourseID=@CourseID", connection))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@CourseID", courseID);
                var table = new DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table;
            }
        }

        private void Run(string sql, params (string, object)[] ps)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(sql, connection))
                {
                    foreach (var p in ps) cmd.Parameters.AddWithValue(p.Item1, p.Item2);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadData();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("This student is already enrolled in that course.", Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, Text);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (comboBoxCourses.SelectedValue == null || comboBoxStudents.SelectedValue == null) return;
            Run("INSERT INTO tblStudentCourses (StudentID, CourseID) VALUES (@StudentID, @CourseID)",
                ("@StudentID", comboBoxStudents.SelectedValue), ("@CourseID", comboBoxCourses.SelectedValue));
        }

        // Moves the selected enrollment to the course currently chosen in the ComboBox.
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || comboBoxCourses.SelectedValue == null) return;
            using (var pick = new CoursePicker(connectionString))
            {
                if (pick.ShowDialog(this) != DialogResult.OK) return;
                Run("UPDATE tblStudentCourses SET CourseID=@NewCourseID WHERE StudentID=@StudentID AND CourseID=@CourseID",
                    ("@NewCourseID", pick.CourseID),
                    ("@StudentID", dataGridView1.CurrentRow.Cells["StudentID"].Value),
                    ("@CourseID", dataGridView1.CurrentRow.Cells["CourseID"].Value));
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            if (MessageBox.Show("Remove this enrollment?", Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Run("DELETE FROM tblStudentCourses WHERE StudentID=@StudentID AND CourseID=@CourseID",
                ("@StudentID", dataGridView1.CurrentRow.Cells["StudentID"].Value),
                ("@CourseID", dataGridView1.CurrentRow.Cells["CourseID"].Value));
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();
        private void comboBoxCourses_SelectedIndexChanged(object sender, EventArgs e) => LoadData();

        /// <summary>Small dialog to choose the new course for Update.</summary>
        private class CoursePicker : Form
        {
            private readonly ComboBox cbo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(20, 20), Width = 280 };
            public object CourseID => cbo.SelectedValue;

            public CoursePicker(string cs)
            {
                Text = "Move to course";
                ClientSize = new Size(320, 110);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(200, 60) };
                Controls.AddRange(new Control[] { cbo, ok });
                AcceptButton = ok;
                using (var con = new SqlConnection(cs))
                using (var ad = new SqlDataAdapter("SELECT CourseID, CourseName FROM tblCourses", con))
                {
                    var t = new DataTable();
                    ad.Fill(t);
                    cbo.DisplayMember = "CourseName";
                    cbo.ValueMember = "CourseID";
                    cbo.DataSource = t;
                }
            }
        }
    }
}
