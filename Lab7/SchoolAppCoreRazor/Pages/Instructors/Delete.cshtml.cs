using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages.Instructors
{
    public class DeleteModel : PageModel
    {
        private readonly SchoolContext _context;
        public DeleteModel(SchoolContext context) => _context = context;

        [BindProperty]
        public Instructor Instructor { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Instructors.AsNoTracking().FirstOrDefaultAsync(m => m.InstructorID == id);
            if (item == null) return NotFound();
            Instructor = item;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            id ??= Instructor?.InstructorID;
            if (id == null) return NotFound();
            var item = await _context.Instructors.FindAsync(id);
            if (item != null)
            {
                _context.Instructors.Remove(item);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Instructor deleted.";
                }
                catch (DbUpdateException)
                {
                    TempData["Message"] = "Cannot delete: this instructor is still used by other records.";
                }
            }
            return RedirectToPage("./Index");
        }
    }
}
