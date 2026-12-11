using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentCRUDApp
{
    public partial class Form1 : Form
    {
        private readonly string connectionString;

        public Form1()
        {
            InitializeComponent();
            connectionString =
                ConfigurationManager.ConnectionStrings["SchoolDBConnectionString"].ConnectionString;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM tblStudents", connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (StudentEditForm frm = new StudentEditForm())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();
                            SqlCommand cmd = new SqlCommand(
                                "INSERT INTO tblStudents (StudentName, DateOfBirth, City, Age, YearOfEnroll, Major, GPA) " +
                                "VALUES (@StudentName, @DateOfBirth, @City, @Age, @YearOfEnroll, @Major, @GPA)", connection);
                            cmd.Parameters.AddWithValue("@StudentName", frm.StudentName);
                            cmd.Parameters.AddWithValue("@DateOfBirth", frm.DateOfBirth);
                            cmd.Parameters.AddWithValue("@City", frm.City);
                            cmd.Parameters.AddWithValue("@Age", frm.Age);
                            cmd.Parameters.AddWithValue("@YearOfEnroll", frm.YearOfEnroll);
                            cmd.Parameters.AddWithValue("@Major", frm.Major);
                            cmd.Parameters.AddWithValue("@GPA", frm.GPA);
                            cmd.ExecuteNonQuery();
                        }
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error adding student: " + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to update.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            int studentID = Convert.ToInt32(row.Cells["StudentID"].Value);

            using (StudentEditForm frm = new StudentEditForm(row))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();
                            SqlCommand cmd = new SqlCommand(
                                "UPDATE tblStudents SET StudentName=@StudentName, DateOfBirth=@DateOfBirth, " +
                                "City=@City, Age=@Age, YearOfEnroll=@YearOfEnroll, Major=@Major, GPA=@GPA " +
                                "WHERE StudentID=@StudentID", connection);
                            cmd.Parameters.AddWithValue("@StudentID", studentID);
                            cmd.Parameters.AddWithValue("@StudentName", frm.StudentName);
                            cmd.Parameters.AddWithValue("@DateOfBirth", frm.DateOfBirth);
                            cmd.Parameters.AddWithValue("@City", frm.City);
                            cmd.Parameters.AddWithValue("@Age", frm.Age);
                            cmd.Parameters.AddWithValue("@YearOfEnroll", frm.YearOfEnroll);
                            cmd.Parameters.AddWithValue("@Major", frm.Major);
                            cmd.Parameters.AddWithValue("@GPA", frm.GPA);
                            cmd.ExecuteNonQuery();
                        }
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error updating student: " + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int studentID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["StudentID"].Value);

            if (MessageBox.Show("Delete the selected student?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM tblStudents WHERE StudentID=@StudentID", connection);
                    cmd.Parameters.AddWithValue("@StudentID", studentID);
                    cmd.ExecuteNonQuery();
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting student: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
