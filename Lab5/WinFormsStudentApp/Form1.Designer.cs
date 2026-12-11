namespace WinFormsStudentApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtMajor = new System.Windows.Forms.TextBox();
            this.txtGpa = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lblId = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblMajor = new System.Windows.Forms.Label();
            this.lblGpa = new System.Windows.Forms.Label();
            this.lblDeveloped = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();
            // labels
            this.lblId.AutoSize = true; this.lblId.Location = new System.Drawing.Point(20, 20); this.lblId.Text = "Student ID";
            this.lblName.AutoSize = true; this.lblName.Location = new System.Drawing.Point(20, 55); this.lblName.Text = "Full name";
            this.lblMajor.AutoSize = true; this.lblMajor.Location = new System.Drawing.Point(330, 20); this.lblMajor.Text = "Major";
            this.lblGpa.AutoSize = true; this.lblGpa.Location = new System.Drawing.Point(330, 55); this.lblGpa.Text = "GPA";
            // inputs
            this.txtId.Location = new System.Drawing.Point(110, 17); this.txtId.Size = new System.Drawing.Size(190, 22); this.txtId.Name = "txtId";
            this.txtName.Location = new System.Drawing.Point(110, 52); this.txtName.Size = new System.Drawing.Size(190, 22); this.txtName.Name = "txtName";
            this.txtMajor.Location = new System.Drawing.Point(390, 17); this.txtMajor.Size = new System.Drawing.Size(190, 22); this.txtMajor.Name = "txtMajor";
            this.txtGpa.Location = new System.Drawing.Point(390, 52); this.txtGpa.Size = new System.Drawing.Size(80, 22); this.txtGpa.Name = "txtGpa";
            // buttons
            this.btnAdd.Location = new System.Drawing.Point(610, 15); this.btnAdd.Size = new System.Drawing.Size(100, 30); this.btnAdd.Text = "Add"; this.btnAdd.Name = "btnAdd";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnRemove.Location = new System.Drawing.Point(610, 50); this.btnRemove.Size = new System.Drawing.Size(100, 30); this.btnRemove.Text = "Remove"; this.btnRemove.Name = "btnRemove";
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // grid
            this.dgvStudents.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.Location = new System.Drawing.Point(20, 95);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(690, 260);
            // developed by
            this.lblDeveloped.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.lblDeveloped.AutoSize = true;
            this.lblDeveloped.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDeveloped.ForeColor = System.Drawing.Color.FromArgb(0, 84, 147);
            this.lblDeveloped.Location = new System.Drawing.Point(500, 365);
            this.lblDeveloped.Text = "Developed by Nguyễn Tùng Anh";
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(730, 395);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblId, this.lblName, this.lblMajor, this.lblGpa, this.txtId, this.txtName, this.txtMajor, this.txtGpa, this.btnAdd, this.btnRemove, this.dgvStudents, this.lblDeveloped });
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Windows Forms Student App – SE Lab 5";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.TextBox txtId, txtName, txtMajor, txtGpa;
        private System.Windows.Forms.Button btnAdd, btnRemove;
        private System.Windows.Forms.Label lblId, lblName, lblMajor, lblGpa, lblDeveloped;
    }
}
