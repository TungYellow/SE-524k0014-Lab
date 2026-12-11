using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace StudentManagementApp
{
    /// <summary>
    /// Builds a small input dialog at run time from a list of EditableColumn
    /// definitions. Used by CrudFormBase for both Add and Update, so every
    /// entity form (Students / Courses / Instructors / Departments) gets a
    /// real, editable form instead of hard-coded literal values.
    /// </summary>
    public class GenericEditForm : Form
    {
        private readonly List<EditableColumn> columns;
        private readonly Dictionary<string, Control> inputs = new Dictionary<string, Control>();
        private readonly Button btnOK;
        private readonly Button btnCancel;

        public Dictionary<string, object> Values { get; } = new Dictionary<string, object>();

        public GenericEditForm(string title, List<EditableColumn> columns, DataGridViewRow existingRow)
        {
            this.columns = columns;

            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Font;

            int y = 20;
            const int labelX = 20, inputX = 170, rowHeight = 35, inputWidth = 220;

            foreach (EditableColumn col in columns)
            {
                Label lbl = new Label { Text = col.DisplayName, Location = new Point(labelX, y + 3), AutoSize = true };
                Controls.Add(lbl);

                Control input;
                switch (col.Type)
                {
                    case FieldType.Integer:
                        input = new NumericUpDown { Minimum = 0, Maximum = 100000, Location = new Point(inputX, y), Width = inputWidth };
                        break;
                    case FieldType.Decimal:
                        input = new NumericUpDown { Minimum = 0, Maximum = 4, DecimalPlaces = 2, Increment = 0.1M, Location = new Point(inputX, y), Width = inputWidth };
                        break;
                    case FieldType.Date:
                        input = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(inputX, y), Width = inputWidth };
                        break;
                    default:
                        input = new TextBox { Location = new Point(inputX, y), Width = inputWidth };
                        break;
                }
                Controls.Add(input);
                inputs[col.ColumnName] = input;

                object initial = existingRow != null && existingRow.Cells[col.ColumnName].Value != DBNull.Value
                    ? existingRow.Cells[col.ColumnName].Value
                    : col.DefaultValue;
                SetControlValue(input, col.Type, initial);

                y += rowHeight;
            }

            btnOK = new Button { Text = "OK", Location = new Point(inputX, y + 10), Width = 100 };
            btnOK.Click += BtnOK_Click;
            btnCancel = new Button { Text = "Cancel", Location = new Point(inputX + 110, y + 10), Width = 100, DialogResult = DialogResult.Cancel };
            Controls.Add(btnOK);
            Controls.Add(btnCancel);

            ClientSize = new Size(420, y + 60);
            AcceptButton = btnOK;
            CancelButton = btnCancel;
        }

        private static void SetControlValue(Control input, FieldType type, object value)
        {
            if (value == null) return;
            try
            {
                switch (type)
                {
                    case FieldType.Integer:
                        ((NumericUpDown)input).Value = Convert.ToDecimal(value);
                        break;
                    case FieldType.Decimal:
                        ((NumericUpDown)input).Value = Convert.ToDecimal(value);
                        break;
                    case FieldType.Date:
                        ((DateTimePicker)input).Value = Convert.ToDateTime(value);
                        break;
                    default:
                        ((TextBox)input).Text = value.ToString();
                        break;
                }
            }
            catch
            {
                // Ignore bad default/existing values rather than crash the dialog.
            }
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            foreach (EditableColumn col in columns)
            {
                Control input = inputs[col.ColumnName];
                switch (col.Type)
                {
                    case FieldType.Integer:
                        Values[col.ColumnName] = (int)((NumericUpDown)input).Value;
                        break;
                    case FieldType.Decimal:
                        Values[col.ColumnName] = ((NumericUpDown)input).Value;
                        break;
                    case FieldType.Date:
                        Values[col.ColumnName] = ((DateTimePicker)input).Value.Date;
                        break;
                    default:
                        string text = ((TextBox)input).Text.Trim();
                        if (string.IsNullOrEmpty(text))
                        {
                            MessageBox.Show($"{col.DisplayName} is required.", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        Values[col.ColumnName] = text;
                        break;
                }
            }
            DialogResult = DialogResult.OK;
        }
    }
}
