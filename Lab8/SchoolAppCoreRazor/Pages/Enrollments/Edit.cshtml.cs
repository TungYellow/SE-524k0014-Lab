using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages.Enrollments
{
    public class EditModel : PageModel
    {
        private readonly SchoolContext _context;
        public EditModel(SchoolContext context) => _context = context;

        [BindProperty]
        public Enrollment Enrollment { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Enrollments.FirstOrDefaultAsync(m => m.EnrollmentID == id);
            if (item == null) return NotFound();
            Enrollment = item;
            ViewData["CourseID"] = new SelectList(await _context.Courses.OrderBy(x => x.Title).ToListAsync(), "CourseID", "Title", Enrollment?.CourseID);
            ViewData["StudentID"] = new SelectList((await _context.Students.ToListAsync()).OrderBy(x => x.LastName), "StudentID", "FullName", Enrollment?.StudentID);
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
            _context.Attach(Enrollment).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Enrollments.Any(e => e.EnrollmentID == Enrollment.EnrollmentID)) return NotFound();
                throw;
            }
            TempData["Message"] = "Enrollment updated.";
            return RedirectToPage("./Index");
        }
    }
}
