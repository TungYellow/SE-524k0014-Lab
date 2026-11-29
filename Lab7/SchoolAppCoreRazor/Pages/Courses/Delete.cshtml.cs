using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages.Courses
{
    public class DeleteModel : PageModel
    {
        private readonly SchoolContext _context;
        public DeleteModel(SchoolContext context) => _context = context;

        [BindProperty]
        public Course Course { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Courses.Include(x => x.Department).AsNoTracking().FirstOrDefaultAsync(m => m.CourseID == id);
            if (item == null) return NotFound();
            Course = item;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            id ??= Course?.CourseID;
            if (id == null) return NotFound();
            var item = await _context.Courses.FindAsync(id);
            if (item != null)
            {
                _context.Courses.Remove(item);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Course deleted.";
                }
                catch (DbUpdateException)
                {
                    TempData["Message"] = "Cannot delete: this course is still used by other records.";
                }
            }
            return RedirectToPage("./Index");
        }
    }
}
