using System;
using System.Data;
using System.Windows.Forms;

namespace StudentCRUDApp
{
    public partial class StudentEditForm : Form
    {
        public string StudentName => txtName.Text.Trim();
        public DateTime DateOfBirth => dtpDob.Value.Date;
        public string City => txtCity.Text.Trim();
        public int Age => (int)numAge.Value;
        public int YearOfEnroll => (int)numYear.Value;
        public string Major => txtMajor.Text.Trim();
        public decimal GPA => numGpa.Value;

        public StudentEditForm()
        {
            InitializeComponent();
        }

        // Edit mode: pre-fill from the selected DataGridView row
        public StudentEditForm(DataGridViewRow row) : this()
        {
            txtName.Text = row.Cells["StudentName"].Value.ToString();
            dtpDob.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
            txtCity.Text = row.Cells["City"].Value.ToString();
            numAge.Value = Convert.ToInt32(row.Cells["Age"].Value);
            numYear.Value = Convert.ToInt32(row.Cells["YearOfEnroll"].Value);
            txtMajor.Text = row.Cells["Major"].Value?.ToString() ?? string.Empty;
            numGpa.Value = row.Cells["GPA"].Value == DBNull.Value ? 0 : Convert.ToDecimal(row.Cells["GPA"].Value);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Student name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
