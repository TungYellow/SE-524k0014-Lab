using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab1_WinFormsControls.Exercises
{
    /// <summary>Exercises 6–9 build on each other, so one form shows the features up to <c>level</c>.</summary>
    public class Ex06to09DataGrid : ExerciseForm
    {
        private readonly DataGridView dataGridView1 = new DataGridView();
        private readonly TextBox textBoxID = new TextBox { Width = 60 };
        private readonly TextBox textBoxName = new TextBox { Width = 160 };
        private readonly TextBox textBoxAge = new TextBox { Width = 60 };
        private readonly Button addButton = new Button { Text = "Add row", AutoSize = true };
        private readonly Button deleteButton = new Button { Text = "Delete selected", AutoSize = true };
        private readonly int level;

        public Ex06to09DataGrid(int level) : base($"Exercise {level} – DataGridView")
        {
            this.level = level;
            ClientSize = new Size(760, 420);
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = level >= 8;
            dataGridView1.AllowUserToDeleteRows = level >= 8;
            Controls.Add(dataGridView1);
            dataGridView1.BringToFront();

            if (level >= 7)
            {
                var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(6) };
                top.Controls.AddRange(new Control[] { new Label { Text = "ID", AutoSize = true, Margin = new Padding(3, 8, 3, 0) }, textBoxID,
                    new Label { Text = "Name", AutoSize = true, Margin = new Padding(3, 8, 3, 0) }, textBoxName,
                    new Label { Text = "Age", AutoSize = true, Margin = new Padding(3, 8, 3, 0) }, textBoxAge, addButton });
                if (level >= 8) top.Controls.Add(deleteButton);
                Controls.Add(top);
                top.BringToFront();
                dataGridView1.BringToFront();
                addButton.Click += addButton_Click;
                deleteButton.Click += deleteButton_Click;
            }
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 3;
            dataGridView1.Columns[0].Name = "ID";
            dataGridView1.Columns[1].Name = "Name";
            dataGridView1.Columns[2].Name = "Age";
            dataGridView1.Rows.Add("1", "Nguyễn Tùng Anh", "20");
            dataGridView1.Rows.Add("2", "Ky-Trung Pham", "30");

            if (level >= 9)
            {
                var comboBoxColumn = new DataGridViewComboBoxColumn { HeaderText = "Options", Name = "Options" };
                comboBoxColumn.Items.AddRange("Option 1", "Option 2", "Option 3");
                dataGridView1.Columns.Add(comboBoxColumn);
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxID.Text) || string.IsNullOrWhiteSpace(textBoxName.Text) || !int.TryParse(textBoxAge.Text, out _))
            {
                MessageBox.Show("ID and Name are required; Age must be a number.");
                return;
            }
            dataGridView1.Rows.Add(textBoxID.Text, textBoxName.Text, textBoxAge.Text);
            textBoxID.Clear(); textBoxName.Clear(); textBoxAge.Clear();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0 && !dataGridView1.SelectedRows[0].IsNewRow)
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
        }
    }

    // Exercise 10 – DateTimePicker + ProgressBar driven by a Timer
    public class Ex10DateProgress : ExerciseForm
    {
        private readonly DateTimePicker dateTimePicker1 = new DateTimePicker { Location = new Point(40, 40), Width = 260 };
        private readonly ProgressBar progressBar1 = new ProgressBar { Location = new Point(40, 90), Width = 400, Height = 26 };
        private readonly Button startButton = new Button { Text = "Start", Location = new Point(40, 135), Size = new Size(120, 34) };
        private readonly Timer timer = new Timer { Interval = 100 };

        public Ex10DateProgress() : base("Exercise 10 – DateTimePicker and ProgressBar")
        {
            Controls.AddRange(new Control[] { dateTimePicker1, progressBar1, startButton });
            startButton.Click += startButton_Click;
            timer.Tick += (s, args) =>
            {
                if (progressBar1.Value < 100) progressBar1.Value += 10;
                else
                {
                    timer.Stop();
                    startButton.Enabled = true;
                    MessageBox.Show($"Progress complete! Selected date: {dateTimePicker1.Value:dd/MM/yyyy}");
                }
            };
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            progressBar1.Value = 0;
            startButton.Enabled = false;
            timer.Start();
        }
    }
}
