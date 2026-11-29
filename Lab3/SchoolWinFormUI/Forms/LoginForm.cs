using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace SchoolWinFormUI.Forms
{
    /// <summary>Exercise 2 – Lab 2 login form rebuilt on 3 tiers: the form only calls AuthService (BLL).</summary>
    public class LoginForm : Form
    {
        private readonly AuthService _authService = new AuthService(true);
        private readonly TextBox txtUsername = new TextBox { Name = "txtUsername", Location = new Point(120, 30), Width = 210 };
        private readonly TextBox txtPassword = new TextBox { Name = "txtPassword", Location = new Point(120, 70), Width = 210, PasswordChar = '*' };
        private readonly Button btnLogin = new Button { Name = "btnLogin", Text = "Login", Location = new Point(120, 110), Size = new Size(100, 32) };
        private readonly Button btnCancel = new Button { Name = "btnCancel", Text = "Cancel", Location = new Point(230, 110), Size = new Size(100, 32) };

        public string LoggedInUser { get; private set; }

        public LoginForm()
        {
            Text = "School Management (3-Tier) – Login";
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
            try
            {
                var user = _authService.Login(txtUsername.Text, txtPassword.Text);
                LoggedInUser = user.Username;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot connect to the database: " + ex.GetBaseException().Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
