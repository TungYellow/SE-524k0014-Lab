using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages.Departments
{
    public class DeleteModel : PageModel
    {
        private readonly SchoolContext _context;
        public DeleteModel(SchoolContext context) => _context = context;

        [BindProperty]
        public Department Department { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Departments.AsNoTracking().FirstOrDefaultAsync(m => m.DepartmentID == id);
            if (item == null) return NotFound();
            Department = item;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            id ??= Department?.DepartmentID;
            if (id == null) return NotFound();
            var item = await _context.Departments.FindAsync(id);
            if (item != null)
            {
                _context.Departments.Remove(item);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Department deleted.";
                }
                catch (DbUpdateException)
                {
                    TempData["Message"] = "Cannot delete: this department is still used by other records.";
                }
            }
            return RedirectToPage("./Index");
        }
    }
}
