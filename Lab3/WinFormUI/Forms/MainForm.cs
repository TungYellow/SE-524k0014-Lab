using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DAL;

namespace WinFormUI.Forms
{
    /// <summary>Exercise 3 – Main form after login: MenuStrip → Customer / Product / Supplier forms.</summary>
    public class MainForm : Form
    {
        public MainForm(string user)
        {
            Text = "Exer1App – Main (3-Tier Architecture)";
            ClientSize = new Size(1000, 620);
            StartPosition = FormStartPosition.CenterScreen;
            IsMdiContainer = true;

            var menu = new MenuStrip();
            var file = new ToolStripMenuItem("File");
            file.DropDownItems.Add("Exit", null, (s, e) => Application.Exit());
            var manage = new ToolStripMenuItem("Manage");
            manage.DropDownItems.Add("Customers", null, (s, e) => Open(new CustomerForm()));
            manage.DropDownItems.Add("Products", null, (s, e) => Open(ProductForm()));
            manage.DropDownItems.Add("Suppliers", null, (s, e) => Open(SupplierForm()));
            menu.Items.AddRange(new ToolStripItem[] { file, manage });
            MainMenuStrip = menu;
            Controls.Add(menu);

            var status = new StatusStrip();
            status.Items.Add(new ToolStripStatusLabel("Logged in as: " + user) { Spring = true, TextAlign = ContentAlignment.MiddleLeft });
            status.Items.Add(new ToolStripStatusLabel("Developed by Nguyễn Tùng Anh – 524K0014"));
            Controls.Add(status);
        }

        private void Open(Form f)
        {
            f.MdiParent = this;
            f.WindowState = FormWindowState.Maximized;
            f.Show();
        }

        private static Form ProductForm()
        {
            var svc = new ProductService();
            return new EntityCrudForm("Products", () => svc.GetAll(), () => new Product { SupplierId = 1 },
                o => svc.Add((Product)o), o => svc.Update((Product)o), o => svc.Delete(((Product)o).Id));
        }

        private static Form SupplierForm()
        {
            var svc = new SupplierService();
            return new EntityCrudForm("Suppliers", () => svc.GetAll(), () => new Supplier(),
                o => svc.Add((Supplier)o), o => svc.Update((Supplier)o), o => svc.Delete(((Supplier)o).Id));
        }
    }
}
