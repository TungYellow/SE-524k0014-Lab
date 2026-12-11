namespace StudentCRUDApp
{
    partial class StudentEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblDob = new System.Windows.Forms.Label();
            this.dtpDob = new System.Windows.Forms.DateTimePicker();
            this.lblCity = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.numAge = new System.Windows.Forms.NumericUpDown();
            this.lblYear = new System.Windows.Forms.Label();
            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.lblMajor = new System.Windows.Forms.Label();
            this.txtMajor = new System.Windows.Forms.TextBox();
            this.lblGpa = new System.Windows.Forms.Label();
            this.numGpa = new System.Windows.Forms.NumericUpDown();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGpa)).BeginInit();
            this.SuspendLayout();

            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(20, 20);
            this.lblName.Text = "Student Name";
            this.txtName.Location = new System.Drawing.Point(150, 17);
            this.txtName.Size = new System.Drawing.Size(200, 20);

            this.lblDob.AutoSize = true;
            this.lblDob.Location = new System.Drawing.Point(20, 55);
            this.lblDob.Text = "Date Of Birth";
            this.dtpDob.Location = new System.Drawing.Point(150, 50);
            this.dtpDob.Size = new System.Drawing.Size(200, 20);
            this.dtpDob.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.lblCity.AutoSize = true;
            this.lblCity.Location = new System.Drawing.Point(20, 90);
            this.lblCity.Text = "City";
            this.txtCity.Location = new System.Drawing.Point(150, 85);
            this.txtCity.Size = new System.Drawing.Size(200, 20);

            this.lblAge.AutoSize = true;
            this.lblAge.Location = new System.Drawing.Point(20, 125);
            this.lblAge.Text = "Age";
            this.numAge.Location = new System.Drawing.Point(150, 120);
            this.numAge.Minimum = 0;
            this.numAge.Maximum = 120;
            this.numAge.Size = new System.Drawing.Size(80, 20);

            this.lblYear.AutoSize = true;
            this.lblYear.Location = new System.Drawing.Point(20, 160);
            this.lblYear.Text = "Year Of Enroll";
            this.numYear.Location = new System.Drawing.Point(150, 155);
            this.numYear.Minimum = 1990;
            this.numYear.Maximum = 2100;
            this.numYear.Value = 2024;
            this.numYear.Size = new System.Drawing.Size(80, 20);

            this.lblMajor.AutoSize = true;
            this.lblMajor.Location = new System.Drawing.Point(20, 195);
            this.lblMajor.Text = "Major";
            this.txtMajor.Location = new System.Drawing.Point(150, 190);
            this.txtMajor.Size = new System.Drawing.Size(200, 20);

            this.lblGpa.AutoSize = true;
            this.lblGpa.Location = new System.Drawing.Point(20, 230);
            this.lblGpa.Text = "GPA";
            this.numGpa.Location = new System.Drawing.Point(150, 225);
            this.numGpa.DecimalPlaces = 2;
            this.numGpa.Increment = 0.1M;
            this.numGpa.Maximum = 4.0M;
            this.numGpa.Size = new System.Drawing.Size(80, 20);

            this.btnOK.Location = new System.Drawing.Point(150, 270);
            this.btnOK.Size = new System.Drawing.Size(90, 30);
            this.btnOK.Text = "OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);

            this.btnCancel.Location = new System.Drawing.Point(260, 270);
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 320);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblDob);
            this.Controls.Add(this.dtpDob);
            this.Controls.Add(this.lblCity);
            this.Controls.Add(this.txtCity);
            this.Controls.Add(this.lblAge);
            this.Controls.Add(this.numAge);
            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.numYear);
            this.Controls.Add(this.lblMajor);
            this.Controls.Add(this.txtMajor);
            this.Controls.Add(this.lblGpa);
            this.Controls.Add(this.numGpa);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Student Details";
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGpa)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblDob;
        private System.Windows.Forms.DateTimePicker dtpDob;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.NumericUpDown numAge;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.Label lblMajor;
        private System.Windows.Forms.TextBox txtMajor;
        private System.Windows.Forms.Label lblGpa;
        private System.Windows.Forms.NumericUpDown numGpa;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
