using System.Drawing;
using System.Windows.Forms;

namespace Lab1_WinFormsControls
{
    /// <summary>
    /// Base form for every exercise: shows the copyright label "Developed by ..." on the right side
    /// (requirement of Lab 1 – Exercises 11–20) and a title in the window caption.
    /// </summary>
    public class ExerciseForm : Form
    {
        public const string Author = "Nguyễn Tùng Anh";
        protected readonly Label lblDevelopedBy;

        public ExerciseForm() : this("Exercise") { }

        public ExerciseForm(string title)
        {
            Text = title + "  –  SE Lab 1";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(640, 400);
            Font = new Font("Segoe UI", 9.75F);

            lblDevelopedBy = new Label
            {
                Text = "Developed by " + Author,
                AutoSize = false,
                Dock = DockStyle.Right,
                Width = 130,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(0, 84, 147),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            Controls.Add(lblDevelopedBy);
        }
    }
}
