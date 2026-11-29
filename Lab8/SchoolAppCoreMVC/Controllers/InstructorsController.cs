using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreMVC.Models;

namespace SchoolAppCoreMVC.Controllers
{
    /// <summary>MVC controller with views, using Entity Framework Core – CRUD for Instructors.</summary>
    public class InstructorsController : Controller
    {
        private readonly SchoolContext _context;
        public InstructorsController(SchoolContext context) => _context = context;

        // GET: Instructors
        public async Task<IActionResult> Index() => View(await _context.Instructors.AsNoTracking().ToListAsync());

        // GET: Instructors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Instructors.AsNoTracking().FirstOrDefaultAsync(m => m.InstructorID == id);
            return item == null ? NotFound() : View(item);
        }

        // GET: Instructors/Create
        public async Task<IActionResult> Create()
        {
            await PopulateLists(null);
            return View();
        }

        // POST: Instructors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("InstructorID,FirstName,LastName,HireDate")] Instructor item)
        {
            if (ModelState.IsValid)
            {
                _context.Add(item);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Instructor created.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateLists(item);
            return View(item);
        }

        // GET: Instructors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Instructors.FindAsync(id);
            if (item == null) return NotFound();
            await PopulateLists(item);
            return View(item);
        }

        // POST: Instructors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("InstructorID,FirstName,LastName,HireDate")] Instructor item)
        {
            if (id != item.InstructorID) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(item);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Instructors.Any(e => e.InstructorID == item.InstructorID)) return NotFound();
                    throw;
                }
                TempData["Message"] = "Instructor updated.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateLists(item);
            return View(item);
        }

        // GET: Instructors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Instructors.AsNoTracking().FirstOrDefaultAsync(m => m.InstructorID == id);
            return item == null ? NotFound() : View(item);
        }

        // POST: Instructors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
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
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateLists(Instructor? selected)
        {
            await Task.CompletedTask;
        }
    }
}
