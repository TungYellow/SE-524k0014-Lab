using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace StudentManagementApp
{
    /// <summary>
    /// Reusable Add / Update / Delete / Refresh CRUD form driven by a table
    /// name, a primary key column and a list of editable columns. StudentsForm,
    /// CoursesForm, InstructorsForm and DepartmentsForm each just supply their
    /// own configuration to this base class - this follows the same
    /// Add/Update/Delete/Refresh + DataGridView pattern shown in the lab sheet,
    /// applied consistently to every table instead of being duplicated four times.
    /// </summary>
    public class CrudFormBase : Form
    {
        private readonly string tableName;
        private readonly string primaryKeyColumn;
        private readonly List<EditableColumn> columns;
        private readonly string connectionString;

        protected DataGridView Grid { get; }

        public CrudFormBase(string title, string tableName, string primaryKeyColumn, List<EditableColumn> columns)
        {
            this.tableName = tableName;
            this.primaryKeyColumn = primaryKeyColumn;
            this.columns = columns;
            connectionString = ConfigurationManager.ConnectionStrings["SchoolDBConnectionString"].ConnectionString;

            Text = title;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(800, 460);
            MinimumSize = new Size(600, 400);

            Grid = new DataGridView
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(12, 12),
                Size = new Size(ClientSize.Width - 24, ClientSize.Height - 90),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            Button btnAdd = new Button { Text = "Add", Location = new Point(12, ClientSize.Height - 70), Size = new Size(100, 32), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            Button btnUpdate = new Button { Text = "Update", Location = new Point(120, ClientSize.Height - 70), Size = new Size(100, 32), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            Button btnDelete = new Button { Text = "Delete", Location = new Point(228, ClientSize.Height - 70), Size = new Size(100, 32), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            Button btnRefresh = new Button { Text = "Refresh", Location = new Point(336, ClientSize.Height - 70), Size = new Size(100, 32), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            Label lblCopyright = new Label
            {
                Text = "Developed by Nguyen Tung Anh",
                ForeColor = Color.Gray,
                AutoSize = true,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Location = new Point(ClientSize.Width - 200, ClientSize.Height - 62)
            };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();

            Controls.Add(Grid);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(lblCopyright);

            Load += (s, e) => LoadData();
        }

        protected void LoadData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter($"SELECT * FROM {tableName}", connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    Grid.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (GenericEditForm frm = new GenericEditForm($"Add {tableName}", columns, null))
            {
                if (frm.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    string colList = string.Join(", ", columns.Select(c => c.ColumnName));
                    string paramList = string.Join(", ", columns.Select(c => "@" + c.ColumnName));
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        SqlCommand cmd = new SqlCommand(
                            $"INSERT INTO {tableName} ({colList}) VALUES ({paramList})", connection);
                        foreach (EditableColumn col in columns)
                            cmd.Parameters.AddWithValue("@" + col.ColumnName, frm.Values[col.ColumnName]);
                        cmd.ExecuteNonQuery();
                    }
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (Grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to update.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = Grid.SelectedRows[0];
            object keyValue = row.Cells[primaryKeyColumn].Value;

            using (GenericEditForm frm = new GenericEditForm($"Update {tableName}", columns, row))
            {
                if (frm.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    string setClause = string.Join(", ", columns.Select(c => $"{c.ColumnName}=@{c.ColumnName}"));
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        SqlCommand cmd = new SqlCommand(
                            $"UPDATE {tableName} SET {setClause} WHERE {primaryKeyColumn}=@__key", connection);
                        foreach (EditableColumn col in columns)
                            cmd.Parameters.AddWithValue("@" + col.ColumnName, frm.Values[col.ColumnName]);
                        cmd.Parameters.AddWithValue("@__key", keyValue);
                        cmd.ExecuteNonQuery();
                    }
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (Grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object keyValue = Grid.SelectedRows[0].Cells[primaryKeyColumn].Value;

            if (MessageBox.Show("Delete the selected record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand($"DELETE FROM {tableName} WHERE {primaryKeyColumn}=@__key", connection);
                    cmd.Parameters.AddWithValue("@__key", keyValue);
                    cmd.ExecuteNonQuery();
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
