using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages.Report
{
    /// <summary>Exercise 4 – form + report: students enrolled in a course (preview, print to PDF, CSV export).</summary>
    public class IndexModel : PageModel
    {
        private readonly SchoolContext _context;
        public IndexModel(SchoolContext context) => _context = context;

        public SelectList Courses { get; set; } = default!;
        public string? CourseTitle { get; set; }
        public List<ReportRow> Rows { get; set; } = new();

        public record ReportRow(int StudentID, string FirstName, string LastName, string Course, decimal? Grade);

        public async Task OnGetAsync(int? courseId)
        {
            Courses = new SelectList(await _context.Courses.OrderBy(c => c.Title).ToListAsync(), "CourseID", "Title", courseId);
            CourseTitle = courseId == null ? null : (await _context.Courses.FindAsync(courseId))?.Title;
            Rows = await Query(courseId);
        }

        public async Task<IActionResult> OnGetCsvAsync(int? courseId)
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
