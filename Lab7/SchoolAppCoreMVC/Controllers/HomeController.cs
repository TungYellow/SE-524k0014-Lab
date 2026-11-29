using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreMVC.Models;

namespace SchoolAppCoreMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly SchoolContext _context;
        public HomeController(SchoolContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            ViewBag.Departments = await _context.Departments.CountAsync();
            ViewBag.Instructors = await _context.Instructors.CountAsync();
            ViewBag.Courses = await _context.Courses.CountAsync();
            ViewBag.Students = await _context.Students.CountAsync();
            ViewBag.Enrollments = await _context.Enrollments.CountAsync();
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
