using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages.Enrollments
{
    public class CreateModel : PageModel
    {
        private readonly SchoolContext _context;
        public CreateModel(SchoolContext context) => _context = context;

        [BindProperty]
        public Enrollment Enrollment { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            ViewData["CourseID"] = new SelectList(await _context.Courses.OrderBy(x => x.Title).ToListAsync(), "CourseID", "Title", ((Enrollment?)null)?.CourseID);
            ViewData["StudentID"] = new SelectList((await _context.Students.ToListAsync()).OrderBy(x => x.LastName), "StudentID", "FullName", ((Enrollment?)null)?.StudentID);
            await Task.CompletedTask;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Enrollment.Course");
            ModelState.Remove("Enrollment.Student");
            if (!ModelState.IsValid)
            {
            ViewData["CourseID"] = new SelectList(await _context.Courses.OrderBy(x => x.Title).ToListAsync(), "CourseID", "Title", Enrollment?.CourseID);
            ViewData["StudentID"] = new SelectList((await _context.Students.ToListAsync()).OrderBy(x => x.LastName), "StudentID", "FullName", Enrollment?.StudentID);
                return Page();
            }
            _context.Enrollments.Add(Enrollment);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Enrollment created.";
            return RedirectToPage("./Index");
        }
    }
}
