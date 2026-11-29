using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages
{
    public class IndexModel : PageModel
    {
        private readonly SchoolContext _context;
        public IndexModel(SchoolContext context) => _context = context;
        public Dictionary<string, int> Counts { get; } = new();

        public async Task OnGetAsync()
        {
            Counts["Departments"] = await _context.Departments.CountAsync();
            Counts["Instructors"] = await _context.Instructors.CountAsync();
            Counts["Courses"] = await _context.Courses.CountAsync();
            Counts["Students"] = await _context.Students.CountAsync();
            Counts["Enrollments"] = await _context.Enrollments.CountAsync();
        }
    }
}
