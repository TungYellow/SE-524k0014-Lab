using System;
using System.Web.UI;
using BLL;

namespace WebUI
{
    /// <summary>Exercise 2 – Login page; credentials are checked by AuthService (BLL) → UserRepository (DAL).</summary>
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var user = new AuthService(ddlDatabase.SelectedValue == "school").Login(txtUsername.Text, txtPassword.Text);
                Session["User"] = user.Username;
                string returnUrl = Request.QueryString["ReturnUrl"];
                // Only allow local return URLs (prevents open redirect).
                Response.Redirect(!string.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith("/") && !returnUrl.StartsWith("//") ? returnUrl : "~/Default.aspx");
            }
            catch (BusinessException ex) { Show(ex.Message); }
            catch (Exception ex) when (!(ex is System.Threading.ThreadAbortException)) { Show("Cannot connect to the database: " + ex.GetBaseException().Message); }
        }

        private void Show(string text)
        {
            lblMessage.Text = Server.HtmlEncode(text);
            lblMessage.Visible = true;
        }
    }
}
