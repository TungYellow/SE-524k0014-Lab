using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace StudentManagementApp.Forms
{
    public class LoginForm : Form
    {
        private readonly TextBox txtUsername = new TextBox { Name = "txtUsername", Location = new Point(120, 30), Width = 210 };
        private readonly TextBox txtPassword = new TextBox { Name = "txtPassword", Location = new Point(120, 70), Width = 210, PasswordChar = '*' };
        private readonly Button btnLogin = new Button { Name = "btnLogin", Text = "Login", Location = new Point(120, 110), Size = new Size(100, 32) };
        private readonly Button btnCancel = new Button { Name = "btnCancel", Text = "Cancel", Location = new Point(230, 110), Size = new Size(100, 32) };

        public string LoggedInUser { get; private set; }

        public LoginForm()
        {
            Text = "Student Management – Login";
            ClientSize = new Size(380, 210);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);
            Controls.AddRange(new Control[]
            {
                new Label { Text = "Username", Location = new Point(30, 33), AutoSize = true },
                new Label { Text = "Password", Location = new Point(30, 73), AutoSize = true },
                txtUsername, txtPassword, btnLogin, btnCancel,
                new Label { Text = "Developed by Nguyễn Tùng Anh", Location = new Point(30, 165), AutoSize = true,
                            ForeColor = Color.FromArgb(0, 84, 147), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) }
            });
            AcceptButton = btnLogin;
            CancelButton = btnCancel;
            btnLogin.Click += btnLogin_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SchoolDBConnectionString"].ConnectionString;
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
                        if (Convert.ToInt32(cmd.ExecuteScalar()) == 1)
                        {
                            LoggedInUser = txtUsername.Text.Trim();
                            DialogResult = DialogResult.OK;   // Program.cs then opens MainForm
                            Close();
                        }
                        else
                        {
                            MessageBox.Show("Login failed. Please check your username and password.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
