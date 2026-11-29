using System;
using BLL;
using DAL;

namespace WebUI
{
    /// <summary>Exercise 1 – Customer CRUD (code-behind calls CustomerService in the BLL).</summary>
    public partial class CustomerWForm : SecurePage
    {
        private readonly CustomerService _customerService = new CustomerService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindCustomerGrid();
        }

        private void BindCustomerGrid()
        {
            gvCustomers.DataSource = _customerService.GetAllCustomers();
            gvCustomers.DataBind();
        }

        private void Run(Action action, string ok)
        {
            try
            {
                action();
                ShowMessage(ok);
                BindCustomerGrid();
            }
            catch (BusinessException ex) { ShowMessage(ex.Message, false); }
            catch (Exception ex) { ShowMessage("Error: " + ex.GetBaseException().Message, false); }
        }

        private bool TryGetId(out int id)
        {
            if (int.TryParse(txtId.Text, out id)) return true;
            ShowMessage("Please enter a numeric ID.", false);
            return false;
        }

        protected void btnAdd_Click(object sender, EventArgs e) =>
            Run(() => _customerService.AddCustomer(new Customer { Name = txtName.Text, Email = txtEmail.Text }), "Customer added successfully!");

        protected void btnGet_Click(object sender, EventArgs e)
        {
            if (!TryGetId(out int id)) return;
            var customer = _customerService.GetCustomer(id);
            if (customer != null) { txtName.Text = customer.Name; txtEmail.Text = customer.Email; }
            else ShowMessage("Customer not found!", false);
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!TryGetId(out int id)) return;
            Run(() => _customerService.UpdateCustomer(new Customer { Id = id, Name = txtName.Text, Email = txtEmail.Text }), "Customer updated successfully!");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (!TryGetId(out int id)) return;
            Run(() => _customerService.DeleteCustomer(id), "Customer deleted successfully!");
        }

        protected void gvCustomers_SelectedIndexChanged(object sender, EventArgs e)
        {
            var id = (int)gvCustomers.SelectedDataKey.Value;
            txtId.Text = id.ToString();
            btnGet_Click(sender, e);
        }
    }
}
