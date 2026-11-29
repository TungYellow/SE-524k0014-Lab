using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages.Courses
{
    public class IndexModel : PageModel
    {
        private readonly SchoolContext _context;
        public IndexModel(SchoolContext context) => _context = context;

        public IList<Course> Courses { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Courses = await _context.Courses.Include(x => x.Department).AsNoTracking().ToListAsync();
        }
    }
}
