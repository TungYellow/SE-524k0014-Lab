using System;
using System.Web.UI;

namespace WebUI
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblUser.Text = Session["User"] != null ? "Hello, " + Server.HtmlEncode((string)Session["User"]) + " · " : "";
            btnLogout.Visible = Session["User"] != null;
        }

        public void ShowMessage(string text, bool ok)
        {
            lblMessage.Text = Server.HtmlEncode(text);
            lblMessage.CssClass = ok ? "message ok" : "message error";
            lblMessage.Visible = true;
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
        }
    }
}
