using System.Linq;
using System.Web.Mvc;
using ASPNETWebAppMVCStudentApp.Models;

namespace ASPNETWebAppMVCStudentApp.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            using (var db = new SchoolDBEntities())
            {
                ViewBag.Departments = db.Departments.Count();
                ViewBag.Instructors = db.Instructors.Count();
                ViewBag.Courses = db.Courses.Count();
                ViewBag.Students = db.Students.Count();
                ViewBag.Enrollments = db.Enrollments.Count();
            }
            return View();
        }
    }
}
