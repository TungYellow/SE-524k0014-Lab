using System.Web.Mvc;
using System.Web.Routing;

namespace ASPNETWebAppMVCStudentApp.Filters
{
    /// <summary>Exercise 3 – global filter: anonymous users are sent to Account/Login (the first screen).</summary>
    public class LoginRequiredAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            bool isAccount = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName == "Account";
            if (!isAccount && filterContext.HttpContext.Session["User"] == null)
            {
                string returnUrl = filterContext.HttpContext.Request.RawUrl;
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(
                    new { controller = "Account", action = "Login", returnUrl }));
            }
            base.OnActionExecuting(filterContext);
        }
    }
}
