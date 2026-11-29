using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace SchoolWinFormUI.Forms
{
    /// <summary>
    /// Presentation-layer CRUD screen for any entity: the grid lists rows from the BLL, the PropertyGrid
    /// edits the selected (or new) entity, and the buttons call the BLL service. No SQL / EF code here.
    /// </summary>
    public class EntityCrudForm : Form
    {
        private readonly Func<IList> load;
        private readonly Func<object> create;
        private readonly Action<object> add, update, delete;
        private readonly DataGridView grid = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        private readonly PropertyGrid editor = new PropertyGrid { Dock = DockStyle.Fill, ToolbarVisible = false, HelpVisible = false };
        private readonly Label lblMode = new Label { Dock = DockStyle.Top, Height = 28, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
        private bool isNew;

        public EntityCrudForm() : this("Entity", () => new ArrayList(), () => new object(), o => { }, o => { }, o => { }) { }

        public EntityCrudForm(string title, Func<IList> load, Func<object> create, Action<object> add, Action<object> update, Action<object> delete)
        {
            this.load = load; this.create = create; this.add = add; this.update = update; this.delete = delete;
            Text = title + " – Developed by Nguyễn Tùng Anh";
            ClientSize = new Size(1000, 560);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);

            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 640 };
            split.Panel1.Controls.Add(grid);
            split.Panel2.Controls.Add(editor);
            split.Panel2.Controls.Add(lblMode);

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(8, 6, 8, 6) };
            AddButton(bar, "New", (s, e) => NewEntity());
            AddButton(bar, "Save", (s, e) => SaveEntity());
            AddButton(bar, "Delete", (s, e) => DeleteEntity());
            AddButton(bar, "Refresh", (s, e) => LoadData());
            bar.Controls.Add(new Label { Text = "Developed by Nguyễn Tùng Anh", AutoSize = true, Margin = new Padding(30, 8, 0, 0),
                ForeColor = Color.FromArgb(0, 84, 147), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) });

            Controls.Add(split);
            Controls.Add(bar);
            grid.SelectionChanged += (s, e) =>
            {
                if (grid.CurrentRow?.DataBoundItem == null) return;
                isNew = false;
                editor.SelectedObject = grid.CurrentRow.DataBoundItem;
                lblMode.Text = "  Editing selected row";
            };
            Load += (s, e) => LoadData();
        }

        private static void AddButton(Control parent, string text, EventHandler h)
        {
            var b = new Button { Text = text, Size = new Size(95, 32) };
            b.Click += h;
            parent.Controls.Add(b);
        }

        private void LoadData()
        {
            try { grid.DataSource = load(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void NewEntity()
        {
            isNew = true;
            grid.ClearSelection();
            editor.SelectedObject = create();
            lblMode.Text = "  New record – fill in and press Save";
        }

        private void SaveEntity()
        {
            if (editor.SelectedObject == null) return;
            try
            {
                if (isNew) add(editor.SelectedObject); else update(editor.SelectedObject);
                MessageBox.Show("Saved successfully.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                isNew = false;
                LoadData();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void DeleteEntity()
        {
            if (isNew || editor.SelectedObject == null) return;
            if (MessageBox.Show("Delete the selected record?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { delete(editor.SelectedObject); LoadData(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void ShowError(Exception ex)
        {
            if (ex is BusinessException) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var inner = ex; while (inner.InnerException != null) inner = inner.InnerException;
            MessageBox.Show("Error: " + inner.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
