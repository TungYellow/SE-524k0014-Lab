using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages.Enrollments
{
    public class DeleteModel : PageModel
    {
        private readonly SchoolContext _context;
        public DeleteModel(SchoolContext context) => _context = context;

        [BindProperty]
        public Enrollment Enrollment { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Enrollments.Include(x => x.Course).Include(x => x.Student).AsNoTracking().FirstOrDefaultAsync(m => m.EnrollmentID == id);
            if (item == null) return NotFound();
            Enrollment = item;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            id ??= Enrollment?.EnrollmentID;
            if (id == null) return NotFound();
            var item = await _context.Enrollments.FindAsync(id);
            if (item != null)
            {
                _context.Enrollments.Remove(item);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Enrollment deleted.";
                }
                catch (DbUpdateException)
                {
                    TempData["Message"] = "Cannot delete: this enrollment is still used by other records.";
                }
            }
            return RedirectToPage("./Index");
        }
    }
}
