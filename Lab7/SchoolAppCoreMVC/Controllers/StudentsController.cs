using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreMVC.Models;

namespace SchoolAppCoreMVC.Controllers
{
    /// <summary>MVC controller with views, using Entity Framework Core – CRUD for Students.</summary>
    public class StudentsController : Controller
    {
        private readonly SchoolContext _context;
        public StudentsController(SchoolContext context) => _context = context;

        // GET: Students
        public async Task<IActionResult> Index() => View(await _context.Students.AsNoTracking().ToListAsync());

        // GET: Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Students.AsNoTracking().FirstOrDefaultAsync(m => m.StudentID == id);
            return item == null ? NotFound() : View(item);
        }

        // GET: Students/Create
        public async Task<IActionResult> Create()
        {
            await PopulateLists(null);
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StudentID,FirstName,LastName,EnrollmentDate")] Student item)
        {
            if (ModelState.IsValid)
            {
                _context.Add(item);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Student created.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateLists(item);
            return View(item);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Students.FindAsync(id);
            if (item == null) return NotFound();
            await PopulateLists(item);
            return View(item);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("StudentID,FirstName,LastName,EnrollmentDate")] Student item)
        {
            if (id != item.StudentID) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(item);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Students.Any(e => e.StudentID == item.StudentID)) return NotFound();
                    throw;
                }
                TempData["Message"] = "Student updated.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateLists(item);
            return View(item);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Students.AsNoTracking().FirstOrDefaultAsync(m => m.StudentID == id);
            return item == null ? NotFound() : View(item);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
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
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateLists(Student? selected)
        {
            await Task.CompletedTask;
        }
    }
}
