using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StudentManagementApp
{
    /// <summary>
    /// Reusable CRUD form (Add / Update / Delete / Refresh) for one SQL Server table.
    /// Input boxes are generated from the editable columns; selecting a grid row fills them,
    /// so Update writes the values the user typed (the handout hard-coded them).
    /// All SQL is parameterised; table/column names come from code, never from user input.
    /// </summary>
    public class TableCrudForm : Form
    {
        protected readonly string connectionString =
            ConfigurationManager.ConnectionStrings["SchoolDBConnectionString"].ConnectionString;

        private readonly string table;
        private readonly string key;
        private readonly string[] columns;
        private readonly Dictionary<string, TextBox> inputs = new Dictionary<string, TextBox>();

        protected readonly DataGridView dataGridView1 = new DataGridView();
        protected readonly Button btnAdd = new Button { Text = "Add", Name = "btnAdd" };
        protected readonly Button btnUpdate = new Button { Text = "Update", Name = "btnUpdate" };
        protected readonly Button btnDelete = new Button { Text = "Delete", Name = "btnDelete" };
        protected readonly Button btnRefresh = new Button { Text = "Refresh", Name = "btnRefresh" };
        protected readonly FlowLayoutPanel buttonBar = new FlowLayoutPanel();

        public TableCrudForm() : this("tblStudents", "StudentID", new[] { "StudentName" }, "Students") { }

        public TableCrudForm(string table, string key, string[] columns, string title)
        {
            this.table = table;
            this.key = key;
            this.columns = columns;

            Text = title + " – Developed by Nguyễn Tùng Anh";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(980, 560);
            Font = new Font("Segoe UI", 9.5F);

            // Input panel (one label + textbox per editable column)
            var inputPanel = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 4, Padding = new Padding(8) };
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            foreach (var c in columns)
            {
                var tb = new TextBox { Name = "txt" + c, Dock = DockStyle.Fill };
                inputs[c] = tb;
                inputPanel.Controls.Add(new Label { Text = c, AutoSize = true, Anchor = AnchorStyles.Left });
                inputPanel.Controls.Add(tb);
            }

            buttonBar.Dock = DockStyle.Top;
            buttonBar.Height = 46;
            buttonBar.Padding = new Padding(8, 6, 8, 6);
            foreach (var b in new[] { btnAdd, btnUpdate, btnDelete, btnRefresh })
            {
                b.Size = new Size(100, 32);
                buttonBar.Controls.Add(b);
            }
            buttonBar.Controls.Add(new Label
            {
                Text = "Developed by Nguyễn Tùng Anh",
                AutoSize = true,
                Margin = new Padding(30, 8, 0, 0),
                ForeColor = Color.FromArgb(0, 84, 147),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            });

            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Controls.Add(dataGridView1);
            Controls.Add(buttonBar);
            Controls.Add(inputPanel);

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();
            dataGridView1.SelectionChanged += (s, e) => FillInputsFromSelection();
            Load += (s, e) => LoadData();
        }

        protected virtual string SelectSql => $"SELECT * FROM {table}";

        protected void LoadData()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var adapter = new SqlDataAdapter(SelectSql, connection))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot load data: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillInputsFromSelection()
        {
            if (dataGridView1.CurrentRow == null) return;
            foreach (var c in columns)
            {
                var v = dataGridView1.CurrentRow.Cells[c].Value;
                inputs[c].Text = v is DateTime d ? d.ToString("yyyy-MM-dd") : Convert.ToString(v);
            }
        }

        private bool AllFilled()
        {
            var empty = columns.FirstOrDefault(c => string.IsNullOrWhiteSpace(inputs[c].Text));
            if (empty == null) return true;
            MessageBox.Show($"Please enter {empty}.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            inputs[empty].Focus();
            return false;
        }

        private void Execute(string sql, bool withKey)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(sql, connection))
                {
                    foreach (var c in columns) cmd.Parameters.AddWithValue("@" + c, inputs[c].Text.Trim());
                    if (withKey) cmd.Parameters.AddWithValue("@" + key, dataGridView1.CurrentRow.Cells[key].Value);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!AllFilled()) return;
            Execute($"INSERT INTO {table} ({string.Join(", ", columns)}) VALUES ({string.Join(", ", columns.Select(c => "@" + c))})", false);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) { MessageBox.Show("Select a row to update."); return; }
            if (!AllFilled()) return;
            Execute($"UPDATE {table} SET {string.Join(", ", columns.Select(c => c + "=@" + c))} WHERE {key}=@{key}", true);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) { MessageBox.Show("Select a row to delete."); return; }
            if (MessageBox.Show("Delete the selected row?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Execute($"DELETE FROM {table} WHERE {key}=@{key}", true);
        }
    }
}
