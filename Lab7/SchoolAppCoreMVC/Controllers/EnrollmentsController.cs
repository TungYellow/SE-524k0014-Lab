using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreMVC.Models;

namespace SchoolAppCoreMVC.Controllers
{
    /// <summary>MVC controller with views, using Entity Framework Core – CRUD for Enrollments.</summary>
    public class EnrollmentsController : Controller
    {
        private readonly SchoolContext _context;
        public EnrollmentsController(SchoolContext context) => _context = context;

        // GET: Enrollments
        public async Task<IActionResult> Index() => View(await _context.Enrollments.Include(x => x.Course).Include(x => x.Student).AsNoTracking().ToListAsync());

        // GET: Enrollments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Enrollments.Include(x => x.Course).Include(x => x.Student).AsNoTracking().FirstOrDefaultAsync(m => m.EnrollmentID == id);
            return item == null ? NotFound() : View(item);
        }

        // GET: Enrollments/Create
        public async Task<IActionResult> Create()
        {
            await PopulateLists(null);
            return View();
        }

        // POST: Enrollments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EnrollmentID,CourseID,StudentID,Grade")] Enrollment item)
        {
            ModelState.Remove("Course");
            ModelState.Remove("Student");
            if (ModelState.IsValid)
            {
                _context.Add(item);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Enrollment created.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateLists(item);
            return View(item);
        }

        // GET: Enrollments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Enrollments.FindAsync(id);
            if (item == null) return NotFound();
            await PopulateLists(item);
            return View(item);
        }

        // POST: Enrollments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EnrollmentID,CourseID,StudentID,Grade")] Enrollment item)
        {
            if (id != item.EnrollmentID) return NotFound();
            ModelState.Remove("Course");
            ModelState.Remove("Student");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(item);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Enrollments.Any(e => e.EnrollmentID == item.EnrollmentID)) return NotFound();
                    throw;
                }
                TempData["Message"] = "Enrollment updated.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateLists(item);
            return View(item);
        }

        // GET: Enrollments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Enrollments.Include(x => x.Course).Include(x => x.Student).AsNoTracking().FirstOrDefaultAsync(m => m.EnrollmentID == id);
            return item == null ? NotFound() : View(item);
        }

        // POST: Enrollments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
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
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateLists(Enrollment? selected)
        {
            ViewBag.CourseID = new SelectList(await _context.Courses.OrderBy(x => x.Title).ToListAsync(), "CourseID", "Title", selected?.CourseID);
            ViewBag.StudentID = new SelectList((await _context.Students.ToListAsync()).OrderBy(x => x.LastName), "StudentID", "FullName", selected?.StudentID);
        }
    }
}
