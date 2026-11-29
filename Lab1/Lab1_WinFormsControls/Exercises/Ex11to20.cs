using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Lab1_WinFormsControls.Exercises
{
    // Exercise 11 – TreeView: hierarchical data (a faculty → course → lab tree) + AfterSelect
    public class Ex11TreeView : ExerciseForm
    {
        private readonly TreeView treeView1 = new TreeView { Dock = DockStyle.Fill };
        private readonly Label lblSelected = new Label { Dock = DockStyle.Bottom, Height = 30, Text = "Selected: (none)", TextAlign = ContentAlignment.MiddleLeft };

        public Ex11TreeView() : base("Exercise 11 – TreeView")
        {
            Controls.Add(treeView1); Controls.Add(lblSelected);
            treeView1.BringToFront();
            Load += Form1_Load;
            treeView1.AfterSelect += (s, e) => lblSelected.Text = "Selected: " + e.Node.FullPath;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TreeNode rootNode = new TreeNode("TDTU – Faculty of IT");
            TreeNode se = new TreeNode("Software Engineering");
            for (int i = 1; i <= 10; i++) se.Nodes.Add("Lab " + i);
            TreeNode web = new TreeNode("Web Programming");
            web.Nodes.Add("Final project");
            rootNode.Nodes.Add(se);
            rootNode.Nodes.Add(web);
            treeView1.Nodes.Add(rootNode);
            rootNode.Expand();
        }
    }

    // Exercise 12 – ListView with switchable views
    public class Ex12ListView : ExerciseForm
    {
        private readonly ListView listView1 = new ListView { Dock = DockStyle.Fill, FullRowSelect = true, GridLines = true };
        private readonly ComboBox cboView = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };

        public Ex12ListView() : base("Exercise 12 – ListView")
        {
            Controls.Add(listView1); Controls.Add(cboView);
            listView1.BringToFront();
            cboView.Items.AddRange(new object[] { View.Details, View.LargeIcon, View.SmallIcon, View.List, View.Tile });
            cboView.SelectedIndexChanged += (s, e) => listView1.View = (View)cboView.SelectedItem;
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listView1.View = View.Details;
            listView1.Columns.Add("Student", 180, HorizontalAlignment.Left);
            listView1.Columns.Add("Course", 180, HorizontalAlignment.Left);
            listView1.Columns.Add("Score", 80, HorizontalAlignment.Right);
            string[][] data = { new[] { "Nguyễn Tùng Anh", "Software Engineering", "9.0" }, new[] { "Student B", "Web Programming", "8.5" }, new[] { "Student C", "Machine Learning", "8.0" } };
            foreach (var row in data) listView1.Items.Add(new ListViewItem(row));
            cboView.SelectedIndex = 0;
        }
    }

    // Exercise 13 – TabControl created at runtime
    public class Ex13TabControl : ExerciseForm
    {
        private readonly TabControl tabControl1 = new TabControl { Dock = DockStyle.Fill };
        public Ex13TabControl() : base("Exercise 13 – TabControl")
        {
            Controls.Add(tabControl1); tabControl1.BringToFront();
            Load += Form1_Load;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            TabPage tabPage1 = new TabPage("Profile");
            TabPage tabPage2 = new TabPage("Settings");
            tabPage1.Controls.Add(new Label { Text = "Name: Nguyễn Tùng Anh\r\nStudent ID: 524K0014", Location = new Point(20, 20), AutoSize = true });
            tabPage2.Controls.Add(new CheckBox { Text = "Dark mode", Location = new Point(20, 20), AutoSize = true });
            tabPage2.Controls.Add(new CheckBox { Text = "Notifications", Location = new Point(20, 50), AutoSize = true, Checked = true });
            tabControl1.TabPages.Add(tabPage1);
            tabControl1.TabPages.Add(tabPage2);
        }
    }

    // Exercise 14 – MenuStrip with working Open/Save/Exit
    public class Ex14MenuStrip : ExerciseForm
    {
        private readonly MenuStrip menuStrip1 = new MenuStrip();
        private readonly TextBox txtEditor = new TextBox { Multiline = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical };

        public Ex14MenuStrip() : base("Exercise 14 – MenuStrip")
        {
            Controls.Add(txtEditor); Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            txtEditor.BringToFront();
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var fileMenu = new ToolStripMenuItem("File");
            var openItem = new ToolStripMenuItem("Open", null, (s, a) => OpenFile()) { ShortcutKeys = Keys.Control | Keys.O };
            var saveItem = new ToolStripMenuItem("Save", null, (s, a) => SaveFile()) { ShortcutKeys = Keys.Control | Keys.S };
            var exitItem = new ToolStripMenuItem("Exit", null, (s, a) => Close());
            fileMenu.DropDownItems.AddRange(new ToolStripItem[] { openItem, saveItem, new ToolStripSeparator(), exitItem });
            var helpMenu = new ToolStripMenuItem("Help");
            helpMenu.DropDownItems.Add("About", null, (s, a) => MessageBox.Show("Menu demo – Developed by " + Author));
            menuStrip1.Items.Add(fileMenu);
            menuStrip1.Items.Add(helpMenu);
        }

        private void OpenFile()
        {
            using (var dlg = new OpenFileDialog { Filter = "Text files|*.txt|All files|*.*" })
                if (dlg.ShowDialog() == DialogResult.OK) txtEditor.Text = File.ReadAllText(dlg.FileName);
        }

        private void SaveFile()
        {
            using (var dlg = new SaveFileDialog { Filter = "Text files|*.txt" })
                if (dlg.ShowDialog() == DialogResult.OK) File.WriteAllText(dlg.FileName, txtEditor.Text);
        }
    }

    // Exercise 15 – ContextMenuStrip (Cut / Copy / Paste) on a TextBox
    public class Ex15ContextMenu : ExerciseForm
    {
        private readonly ContextMenuStrip contextMenuStrip1 = new ContextMenuStrip();
        private readonly TextBox textBox1 = new TextBox { Multiline = true, Location = new Point(30, 30), Size = new Size(440, 200), Text = "Right-click here to see the context menu." };

        public Ex15ContextMenu() : base("Exercise 15 – ContextMenuStrip")
        {
            Controls.Add(textBox1);
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            contextMenuStrip1.Items.Add(new ToolStripMenuItem("Cut", null, (s, a) => textBox1.Cut()));
            contextMenuStrip1.Items.Add(new ToolStripMenuItem("Copy", null, (s, a) => textBox1.Copy()));
            contextMenuStrip1.Items.Add(new ToolStripMenuItem("Paste", null, (s, a) => textBox1.Paste()));
            contextMenuStrip1.Items.Add(new ToolStripSeparator());
            contextMenuStrip1.Items.Add(new ToolStripMenuItem("Select all", null, (s, a) => textBox1.SelectAll()));
            textBox1.ContextMenuStrip = contextMenuStrip1;
        }
    }

    // Exercise 16 – ToolStrip with New / Open / Save buttons
    public class Ex16ToolStrip : ExerciseForm
    {
        private readonly ToolStrip toolStrip1 = new ToolStrip();
        private readonly Label lblAction = new Label { Location = new Point(30, 60), AutoSize = true, Text = "Click a toolbar button…" };

        public Ex16ToolStrip() : base("Exercise 16 – ToolStrip")
        {
            Controls.Add(lblAction); Controls.Add(toolStrip1);
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (var name in new[] { "New", "Open", "Save" })
            {
                var btn = new ToolStripButton(name);
                btn.Click += (s, a) => lblAction.Text = $"'{name}' clicked at {DateTime.Now:HH:mm:ss}";
                toolStrip1.Items.Add(btn);
            }
            toolStrip1.Items.Add(new ToolStripSeparator());
            toolStrip1.Items.Add(new ToolStripLabel("Search:"));
            toolStrip1.Items.Add(new ToolStripTextBox());
        }
    }

    // Exercise 17 – StatusStrip showing state, mouse position and clock
    public class Ex17StatusStrip : ExerciseForm
    {
        private readonly StatusStrip statusStrip1 = new StatusStrip();
        private readonly ToolStripStatusLabel statusLabel = new ToolStripStatusLabel("Ready");
        private readonly ToolStripStatusLabel mouseLabel = new ToolStripStatusLabel { Spring = true, TextAlign = ContentAlignment.MiddleRight };
        private readonly ToolStripStatusLabel clockLabel = new ToolStripStatusLabel();
        private readonly Timer clock = new Timer { Interval = 1000 };

        public Ex17StatusStrip() : base("Exercise 17 – StatusStrip")
        {
            Controls.Add(statusStrip1);
            Load += Form1_Load;
            MouseMove += (s, e) => mouseLabel.Text = $"X={e.X}, Y={e.Y}";
            clock.Tick += (s, e) => clockLabel.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            statusStrip1.Items.AddRange(new ToolStripItem[] { statusLabel, mouseLabel, clockLabel });
            clock.Start();
        }
    }

    // Exercise 18 – SplitContainer: list on the left, details on the right
    public class Ex18SplitContainer : ExerciseForm
    {
        private readonly SplitContainer splitContainer1 = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 180, BorderStyle = BorderStyle.FixedSingle };

        public Ex18SplitContainer() : base("Exercise 18 – SplitContainer")
        {
            Controls.Add(splitContainer1); splitContainer1.BringToFront();
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var list = new ListBox { Dock = DockStyle.Fill };
            list.Items.AddRange(new object[] { "Panel 1 – Lab 1", "Lab 2", "Lab 3", "Lab 4" });
            var detail = new Label { Text = "Panel 2 – drag the splitter to resize", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            list.SelectedIndexChanged += (s, a) => detail.Text = "You selected: " + list.SelectedItem;
            splitContainer1.Panel1.Controls.Add(list);
            splitContainer1.Panel2.Controls.Add(detail);
        }
    }

    // Exercise 19 – FlowLayoutPanel (buttons wrap automatically when resized)
    public class Ex19FlowLayout : ExerciseForm
    {
        private readonly FlowLayoutPanel flowLayoutPanel1 = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), WrapContents = true };

        public Ex19FlowLayout() : base("Exercise 19 – FlowLayoutPanel")
        {
            Controls.Add(flowLayoutPanel1); flowLayoutPanel1.BringToFront();
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 12; i++)
            {
                var b = new Button { Text = "Button " + i, Size = new Size(100, 40) };
                b.Click += (s, a) => MessageBox.Show(((Button)s).Text + " clicked");
                flowLayoutPanel1.Controls.Add(b);
            }
        }
    }

    // Exercise 20 – TableLayoutPanel 2×2 grid
    public class Ex20TableLayout : ExerciseForm
    {
        private readonly TableLayoutPanel tableLayoutPanel1 = new TableLayoutPanel { Dock = DockStyle.Fill, CellBorderStyle = TableLayoutPanelCellBorderStyle.Single };

        public Ex20TableLayout() : base("Exercise 20 – TableLayoutPanel")
        {
            Controls.Add(tableLayoutPanel1); tableLayoutPanel1.BringToFront();
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            for (int i = 0; i < 4; i++)
                tableLayoutPanel1.Controls.Add(new Button { Text = "Button " + (i + 1), Dock = DockStyle.Fill }, i % 2, i / 2);
        }
    }
}
