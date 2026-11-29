using System;
using System.Drawing;
using System.Windows.Forms;
using Lab1_WinFormsControls.Exercises;

namespace Lab1_WinFormsControls
{
    /// <summary>Launcher: one button per exercise (1–20).</summary>
    public class MainForm : ExerciseForm
    {
        private readonly FlowLayoutPanel panel = new FlowLayoutPanel();

        public MainForm() : base("SE Lab 1 – Windows Forms Controls")
        {
            ClientSize = new Size(780, 470);
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(12);
            panel.AutoScroll = true;
            Controls.Add(panel);
            panel.BringToFront();

            Add(1, "Simple Form", () => new Ex01SimpleForm());
            Add(2, "Button Click", () => new Ex02ButtonClick());
            Add(3, "TextBox + MessageBox", () => new Ex03TextBoxMessage());
            Add(4, "Simple Calculator", () => new Ex04Calculator());
            Add(5, "ListBox & ComboBox", () => new Ex05ListCombo());
            Add(6, "DataGridView", () => new Ex06to09DataGrid(6));
            Add(7, "Add rows", () => new Ex06to09DataGrid(7));
            Add(8, "Edit / Delete rows", () => new Ex06to09DataGrid(8));
            Add(9, "ComboBox column", () => new Ex06to09DataGrid(9));
            Add(10, "DateTimePicker & ProgressBar", () => new Ex10DateProgress());
            Add(11, "TreeView", () => new Ex11TreeView());
            Add(12, "ListView", () => new Ex12ListView());
            Add(13, "TabControl", () => new Ex13TabControl());
            Add(14, "MenuStrip", () => new Ex14MenuStrip());
            Add(15, "ContextMenuStrip", () => new Ex15ContextMenu());
            Add(16, "ToolStrip", () => new Ex16ToolStrip());
            Add(17, "StatusStrip", () => new Ex17StatusStrip());
            Add(18, "SplitContainer", () => new Ex18SplitContainer());
            Add(19, "FlowLayoutPanel", () => new Ex19FlowLayout());
            Add(20, "TableLayoutPanel", () => new Ex20TableLayout());
        }

        private void Add(int no, string caption, Func<Form> factory)
        {
            var b = new Button
            {
                Text = $"Exercise {no}\r\n{caption}",
                Size = new Size(190, 58),
                Margin = new Padding(6),
                BackColor = no >= 11 ? Color.FromArgb(232, 241, 251) : SystemColors.Control
            };
            b.Click += (s, e) => factory().Show();
            panel.Controls.Add(b);
        }
    }
}
