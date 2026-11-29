using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreMVC.Models;

namespace SchoolAppCoreMVC.Controllers
{
    /// <summary>MVC controller with views, using Entity Framework Core – CRUD for Departments.</summary>
    public class DepartmentsController : Controller
    {
        private readonly SchoolContext _context;
        public DepartmentsController(SchoolContext context) => _context = context;

        // GET: Departments
        public async Task<IActionResult> Index() => View(await _context.Departments.AsNoTracking().ToListAsync());

        // GET: Departments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Departments.AsNoTracking().FirstOrDefaultAsync(m => m.DepartmentID == id);
            return item == null ? NotFound() : View(item);
        }

        // GET: Departments/Create
        public async Task<IActionResult> Create()
        {
            await PopulateLists(null);
            return View();
        }

        // POST: Departments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DepartmentID,DepartmentName,Budget,StartDate")] Department item)
        {
            if (ModelState.IsValid)
            {
                _context.Add(item);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Department created.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateLists(item);
            return View(item);
        }

        // GET: Departments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Departments.FindAsync(id);
            if (item == null) return NotFound();
            await PopulateLists(item);
            return View(item);
        }

        // POST: Departments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DepartmentID,DepartmentName,Budget,StartDate")] Department item)
        {
            if (id != item.DepartmentID) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(item);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Departments.Any(e => e.DepartmentID == item.DepartmentID)) return NotFound();
                    throw;
                }
                TempData["Message"] = "Department updated.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateLists(item);
            return View(item);
        }

        // GET: Departments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Departments.AsNoTracking().FirstOrDefaultAsync(m => m.DepartmentID == id);
            return item == null ? NotFound() : View(item);
        }

        // POST: Departments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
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
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateLists(Department? selected)
        {
            await Task.CompletedTask;
        }
    }
}
