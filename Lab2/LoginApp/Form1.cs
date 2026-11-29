using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LoginApp
{
    /// <summary>Lab 2 – Exercise 1: Login form that checks tblUsers in Lab2DB (connection string read by ConfigurationManager).</summary>
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Section I: read the connection string from App.config and test it.
            string connectionString = ConfigurationManager.ConnectionStrings["LoginDBConnectionString"].ConnectionString;
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    lblStatus.Text = "Database: connected (" + connection.Database + ")";
                }
                catch (Exception ex)
                {
                    lblStatus.Text = "Database: connection failed – " + ex.Message;
                }
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim().Length == 0 || txtPassword.Text.Length == 0)
            {
                MessageBox.Show("Please enter username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["LoginDBConnectionString"].ConnectionString;
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    const string query = "SELECT COUNT(1) FROM tblUsers WHERE Username=@Username AND Password=@Password";
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count == 1)
                            MessageBox.Show("Login successful! Welcome " + txtUsername.Text.Trim(), "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Login failed. Please check your username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();
    }
}
