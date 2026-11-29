using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages.Enrollments
{
    public class IndexModel : PageModel
    {
        private readonly SchoolContext _context;
        public IndexModel(SchoolContext context) => _context = context;

        public IList<Enrollment> Enrollments { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Enrollments = await _context.Enrollments.Include(x => x.Course).Include(x => x.Student).AsNoTracking().ToListAsync();
        }
    }
}
