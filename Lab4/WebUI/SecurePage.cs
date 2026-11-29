using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL;

namespace WebUI
{
    /// <summary>Base page: redirects to Login.aspx when nobody is logged in, and shows BLL errors nicely.</summary>
    public class SecurePage : Page
    {
        protected override void OnInit(EventArgs e)
        {
            if (Session["User"] == null) Response.Redirect("~/Login.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl), true);
            base.OnInit(e);
        }

        protected void ShowMessage(string text, bool ok = true)
        {
            if (Master is SiteMaster m) m.ShowMessage(text, ok);
        }

        /// <summary>Wire to ObjectDataSource Inserted/Updated/Deleted: turn exceptions into a message instead of a yellow error page.</summary>
        protected void DataSource_Changed(object sender, ObjectDataSourceStatusEventArgs e)
        {
            if (e.Exception == null) { ShowMessage("Saved successfully."); return; }
            var ex = e.Exception.GetBaseException();
            ShowMessage(ex is BusinessException ? ex.Message : "Error: " + ex.Message, false);
            e.ExceptionHandled = true;
        }
    }
}
