using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages.Courses
{
    public class EditModel : PageModel
    {
        private readonly SchoolContext _context;
        public EditModel(SchoolContext context) => _context = context;

        [BindProperty]
        public Course Course { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Courses.FirstOrDefaultAsync(m => m.CourseID == id);
            if (item == null) return NotFound();
            Course = item;
            ViewData["DepartmentID"] = new SelectList(await _context.Departments.OrderBy(x => x.DepartmentName).ToListAsync(), "DepartmentID", "DepartmentName", Course?.DepartmentID);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Course.Department");
            if (!ModelState.IsValid)
            {
            ViewData["DepartmentID"] = new SelectList(await _context.Departments.OrderBy(x => x.DepartmentName).ToListAsync(), "DepartmentID", "DepartmentName", Course?.DepartmentID);
                return Page();
            }
            _context.Attach(Course).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Courses.Any(e => e.CourseID == Course.CourseID)) return NotFound();
                throw;
            }
            TempData["Message"] = "Course updated.";
            return RedirectToPage("./Index");
        }
    }
}
