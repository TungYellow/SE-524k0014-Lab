using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages.Students
{
    public class DeleteModel : PageModel
    {
        private readonly SchoolContext _context;
        public DeleteModel(SchoolContext context) => _context = context;

        [BindProperty]
        public Student Student { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Students.AsNoTracking().FirstOrDefaultAsync(m => m.StudentID == id);
            if (item == null) return NotFound();
            Student = item;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            id ??= Student?.StudentID;
            if (id == null) return NotFound();
            var item = await _context.Students.FindAsync(id);
            if (item != null)
            {
                _context.Students.Remove(item);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Student deleted.";
                }
                catch (DbUpdateException)
                {
                    TempData["Message"] = "Cannot delete: this student is still used by other records.";
                }
            }
            return RedirectToPage("./Index");
        }
    }
}
