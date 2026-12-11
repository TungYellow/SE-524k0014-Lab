using System.Linq;
using System.Web.Mvc;
using ASPNETWebAppMVCStudentApp.Models;
using ASPNETWebAppMVCStudentApp.Security;

namespace ASPNETWebAppMVCStudentApp.Controllers
{
    /// <summary>Exercise 3 – Login is the first screen; credentials are checked against tblUser.</summary>
    public class AccountController : Controller
    {
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            if (Session["User"] != null) return RedirectToAction("Index", "Home");
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            string hash = PasswordHasher.Hash(model.Password);
            using (var db = new SchoolDBEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Username == model.Username && u.PasswordHash == hash);
                if (user == null)
                {
                    ModelState.AddModelError("", "Invalid username or password. Please try again or contact the administrator to reset your password.");
                    model.Password = null;
                    return View(model);
                }
                Session["User"] = string.IsNullOrEmpty(user.FullName) ? user.Username : user.FullName;
            }
            TempData["Message"] = "Login successful. Welcome!";
            if (Url.IsLocalUrl(model.ReturnUrl)) return Redirect(model.ReturnUrl);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
