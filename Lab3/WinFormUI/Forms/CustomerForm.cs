using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DAL;

namespace WinFormUI.Forms
{
    /// <summary>Exercise 1 – Customer form (Add / Get / Update / Delete + DataGridView) using CustomerService from the BLL.</summary>
    public class CustomerForm : Form
    {
        private readonly CustomerService _customerService;
        private readonly TextBox txtCustomerId = new TextBox { Name = "txtCustomerId", Width = 80 };
        private readonly TextBox txtName = new TextBox { Name = "txtName", Width = 220 };
        private readonly TextBox txtEmail = new TextBox { Name = "txtEmail", Width = 260 };
        private readonly DataGridView dataGridView1 = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        public CustomerForm()
        {
            _customerService = new CustomerService();
            Text = "Customers (Exercise 1 – 3-Tier) – Developed by Nguyễn Tùng Anh";
            ClientSize = new Size(900, 520);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);

            var input = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 92, Padding = new Padding(8) };
            input.Controls.AddRange(new Control[] {
                Lbl("Customer ID"), txtCustomerId, Lbl("Name"), txtName, Lbl("Email"), txtEmail });
            input.SetFlowBreak(txtEmail, true);
            input.Controls.Add(Btn("btnAddCustomer", "Add Customer", btnAddCustomer_Click));
            input.Controls.Add(Btn("btnGetCustomer", "Get Customer", btnGetCustomer_Click));
            input.Controls.Add(Btn("btnUpdateCustomer", "Update", btnUpdateCustomer_Click));
            input.Controls.Add(Btn("btnDeleteCustomer", "Delete", btnDeleteCustomer_Click));
            input.Controls.Add(new Label { Text = "Developed by Nguyễn Tùng Anh", AutoSize = true, Margin = new Padding(25, 8, 0, 0),
                ForeColor = Color.FromArgb(0, 84, 147), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) });

            Controls.Add(dataGridView1);
            Controls.Add(input);
            Load += CustomerForm_Load;
            dataGridView1.CellClick += (s, e) =>
            {
                if (!(dataGridView1.CurrentRow?.DataBoundItem is Customer c)) return;
                txtCustomerId.Text = c.Id.ToString(); txtName.Text = c.Name; txtEmail.Text = c.Email;
            };
        }

        private static Label Lbl(string t) => new Label { Text = t, AutoSize = true, Margin = new Padding(6, 8, 3, 0) };
        private static Button Btn(string name, string text, EventHandler h)
        {
            var b = new Button { Name = name, Text = text, Size = new Size(120, 32) };
            b.Click += h;
            return b;
        }

        private void CustomerForm_Load(object sender, EventArgs e) => LoadCustomers();

        private void LoadCustomers()
        {
            try { dataGridView1.DataSource = _customerService.GetAllCustomers(); }
            catch (Exception ex) { MessageBox.Show("Cannot load customers: " + ex.GetBaseException().Message); }
        }

        private void Try(Action action, string okMessage)
        {
            try
            {
                action();
                if (okMessage != null) MessageBox.Show(okMessage, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCustomers();
            }
            catch (BusinessException ex) { MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.GetBaseException().Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private bool TryGetId(out int id)
        {
            if (int.TryParse(txtCustomerId.Text, out id)) return true;
            MessageBox.Show("Please enter a numeric Customer ID.", Text);
            return false;
        }

        private void btnAddCustomer_Click(object sender, EventArgs e) =>
            Try(() => _customerService.AddCustomer(new Customer { Name = txtName.Text, Email = txtEmail.Text }), "Customer added successfully!");

        private void btnGetCustomer_Click(object sender, EventArgs e)
        {
            if (!TryGetId(out int customerId)) return;
            var customer = _customerService.GetCustomer(customerId);
            if (customer != null)
            {
                txtName.Text = customer.Name;
                txtEmail.Text = customer.Email;
            }
            else MessageBox.Show("Customer not found!");
        }

        private void btnUpdateCustomer_Click(object sender, EventArgs e)
        {
            if (!TryGetId(out int id)) return;
            Try(() => _customerService.UpdateCustomer(new Customer { Id = id, Name = txtName.Text, Email = txtEmail.Text }), "Customer updated.");
        }

        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (!TryGetId(out int id)) return;
            if (MessageBox.Show($"Delete customer #{id}?", Text, MessageBoxButtons.YesNo) == DialogResult.Yes)
                Try(() => _customerService.DeleteCustomer(id), null);
        }
    }
}
