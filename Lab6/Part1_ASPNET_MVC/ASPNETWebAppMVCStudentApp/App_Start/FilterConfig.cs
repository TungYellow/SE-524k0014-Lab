using System.Web.Mvc;

namespace ASPNETWebAppMVCStudentApp
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new Filters.LoginRequiredAttribute());   // Exercise 3: every page needs login (except AccountController)
        }
    }
}
