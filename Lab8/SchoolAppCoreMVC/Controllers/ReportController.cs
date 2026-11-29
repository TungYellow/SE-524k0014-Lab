using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreMVC.Models;

namespace SchoolAppCoreMVC.Controllers
{
    /// <summary>Report form: students enrolled in a course (preview / print to PDF / CSV export).</summary>
    public class ReportController : Controller
    {
        private readonly SchoolContext _context;
        public ReportController(SchoolContext context) => _context = context;

        public record ReportRow(int StudentID, string FirstName, string LastName, string Course, decimal? Grade);

        public async Task<IActionResult> Index(int? courseId)
        {
            ViewBag.Courses = new SelectList(await _context.Courses.OrderBy(c => c.Title).ToListAsync(), "CourseID", "Title", courseId);
            ViewBag.CourseId = courseId;
            ViewBag.CourseTitle = courseId == null ? null : (await _context.Courses.FindAsync(courseId))?.Title;
            return View(await Query(courseId));
        }

        public async Task<IActionResult> Csv(int? courseId)
        {
            var sb = new StringBuilder("StudentID,FirstName,LastName,Course,Grade\r\n");
            foreach (var r in await Query(courseId))
                sb.Append($"{r.StudentID},\"{r.FirstName}\",\"{r.LastName}\",\"{r.Course}\",{r.Grade}\r\n");
            return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray(), "text/csv", "StudentReport.csv");
        }

        private Task<List<ReportRow>> Query(int? courseId) =>
            _context.Enrollments
                .Where(e => courseId == null || e.CourseID == courseId)
                .OrderBy(e => e.Course!.Title).ThenBy(e => e.Student!.LastName)
                .Select(e => new ReportRow(e.Student!.StudentID, e.Student.FirstName, e.Student.LastName, e.Course!.Title, (decimal?)e.Grade))
                .ToListAsync();
    }
}
