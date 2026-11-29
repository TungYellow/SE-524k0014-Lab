using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab1_WinFormsControls.Exercises
{
    // Exercise 1 – Label "Hello, World!"
    public class Ex01SimpleForm : ExerciseForm
    {
        private readonly Label label1 = new Label();
        public Ex01SimpleForm() : base("Exercise 1 – Simple Form")
        {
            label1.Text = "Hello, World!";
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.AutoSize = true;
            label1.Location = new Point(40, 40);
            Controls.Add(label1);
        }
    }

    // Exercise 2 – Button click changes the label
    public class Ex02ButtonClick : ExerciseForm
    {
        private readonly Label label1 = new Label { Text = "Hello, World!", AutoSize = true, Location = new Point(40, 40) };
        private readonly Button button1 = new Button { Text = "Click Me!", Location = new Point(40, 90), Size = new Size(120, 34) };
        public Ex02ButtonClick() : base("Exercise 2 – Button Click")
        {
            button1.Click += button1_Click;
            Controls.AddRange(new Control[] { label1, button1 });
        }
        private void button1_Click(object sender, EventArgs e) => label1.Text = "Button Clicked!";
    }

    // Exercise 3 – TextBox + MessageBox
    public class Ex03TextBoxMessage : ExerciseForm
    {
        private readonly TextBox textBox1 = new TextBox { Location = new Point(40, 40), Width = 280 };
        private readonly Button button1 = new Button { Text = "Show", Location = new Point(40, 80), Size = new Size(120, 34) };
        public Ex03TextBoxMessage() : base("Exercise 3 – TextBox and MessageBox")
        {
            button1.Click += button1_Click;
            Controls.AddRange(new Control[] { textBox1, button1 });
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string inputText = textBox1.Text;
            MessageBox.Show(string.IsNullOrWhiteSpace(inputText) ? "(empty)" : inputText, "You typed");
        }
    }

    // Exercise 4 – Calculator with + − × ÷ and input validation
    public class Ex04Calculator : ExerciseForm
    {
        private readonly TextBox textBox1 = new TextBox { Location = new Point(40, 40), Width = 140 };
        private readonly TextBox textBox2 = new TextBox { Location = new Point(200, 40), Width = 140 };
        private readonly Label resultLabel = new Label { Text = "Result: ", AutoSize = true, Location = new Point(40, 140), Font = new Font("Segoe UI", 14F, FontStyle.Bold) };

        public Ex04Calculator() : base("Exercise 4 – Simple Calculator")
        {
            Controls.AddRange(new Control[] { textBox1, textBox2, resultLabel });
            string[] ops = { "+", "−", "×", "÷" };
            for (int i = 0; i < ops.Length; i++)
            {
                var b = new Button { Text = ops[i], Location = new Point(40 + i * 75, 85), Size = new Size(65, 36), Tag = ops[i] };
                b.Click += Operation_Click;
                Controls.Add(b);
            }
        }

        private void Operation_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, out double num1) || !double.TryParse(textBox2.Text, out double num2))
            {
                MessageBox.Show("Please enter two valid numbers.", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string op = (string)((Button)sender).Tag;
            if (op == "÷" && num2 == 0)
            {
                resultLabel.Text = "Result: cannot divide by zero";
                return;
            }
            double result = op == "+" ? num1 + num2 : op == "−" ? num1 - num2 : op == "×" ? num1 * num2 : num1 / num2;
            resultLabel.Text = $"Result: {num1} {op} {num2} = {result}";
        }
    }

    // Exercise 5 – ListBox and ComboBox
    public class Ex05ListCombo : ExerciseForm
    {
        private readonly ListBox listBox1 = new ListBox { Location = new Point(40, 40), Size = new Size(180, 120) };
        private readonly ComboBox comboBox1 = new ComboBox { Location = new Point(240, 40), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button displayButton = new Button { Text = "Display", Location = new Point(40, 180), Size = new Size(120, 34) };

        public Ex05ListCombo() : base("Exercise 5 – ListBox and ComboBox")
        {
            Load += Form1_Load;
            displayButton.Click += displayButton_Click;
            Controls.AddRange(new Control[] { listBox1, comboBox1, displayButton });
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            listBox1.Items.AddRange(new object[] { "Item 1", "Item 2", "Item 3" });
            comboBox1.Items.AddRange(new object[] { "Option A", "Option B", "Option C" });
        }
        private void displayButton_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null || comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Select one item in the ListBox and one option in the ComboBox first.");
                return;
            }
            MessageBox.Show($"ListBox: {listBox1.SelectedItem}, ComboBox: {comboBox1.SelectedItem}");
        }
    }
}
