using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreMVC.Models;

namespace SchoolAppCoreMVC.Controllers
{
    /// <summary>MVC controller with views, using Entity Framework Core – CRUD for Courses.</summary>
    public class CoursesController : Controller
    {
        private readonly SchoolContext _context;
        public CoursesController(SchoolContext context) => _context = context;

        // GET: Courses
        public async Task<IActionResult> Index() => View(await _context.Courses.Include(x => x.Department).AsNoTracking().ToListAsync());

        // GET: Courses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Courses.Include(x => x.Department).AsNoTracking().FirstOrDefaultAsync(m => m.CourseID == id);
            return item == null ? NotFound() : View(item);
        }

        // GET: Courses/Create
        public async Task<IActionResult> Create()
        {
            await PopulateLists(null);
            return View();
        }

        // POST: Courses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CourseID,Title,Credits,DepartmentID")] Course item)
        {
            ModelState.Remove("Department");
            if (ModelState.IsValid)
            {
                _context.Add(item);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Course created.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateLists(item);
            return View(item);
        }

        // GET: Courses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Courses.FindAsync(id);
            if (item == null) return NotFound();
            await PopulateLists(item);
            return View(item);
        }

        // POST: Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CourseID,Title,Credits,DepartmentID")] Course item)
        {
            if (id != item.CourseID) return NotFound();
            ModelState.Remove("Department");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(item);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Courses.Any(e => e.CourseID == item.CourseID)) return NotFound();
                    throw;
                }
                TempData["Message"] = "Course updated.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateLists(item);
            return View(item);
        }

        // GET: Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Courses.Include(x => x.Department).AsNoTracking().FirstOrDefaultAsync(m => m.CourseID == id);
            return item == null ? NotFound() : View(item);
        }

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Courses.FindAsync(id);
            if (item != null)
            {
                _context.Courses.Remove(item);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Course deleted.";
                }
                catch (DbUpdateException)
                {
                    TempData["Message"] = "Cannot delete: this course is still used by other records.";
                }
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateLists(Course? selected)
        {
            ViewBag.DepartmentID = new SelectList(await _context.Departments.OrderBy(x => x.DepartmentName).ToListAsync(), "DepartmentID", "DepartmentName", selected?.DepartmentID);
        }
    }
}
