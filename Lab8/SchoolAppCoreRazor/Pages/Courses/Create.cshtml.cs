using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages.Courses
{
    public class CreateModel : PageModel
    {
        private readonly SchoolContext _context;
        public CreateModel(SchoolContext context) => _context = context;

        [BindProperty]
        public Course Course { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            ViewData["DepartmentID"] = new SelectList(await _context.Departments.OrderBy(x => x.DepartmentName).ToListAsync(), "DepartmentID", "DepartmentName", ((Course?)null)?.DepartmentID);
            await Task.CompletedTask;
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
            _context.Courses.Add(Course);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Course created.";
            return RedirectToPage("./Index");
        }
    }
}
