using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using ASPNETWebAppMVCStudentApp.Models;

namespace ASPNETWebAppMVCStudentApp.Controllers
{
    /// <summary>CRUD for Courses (MVC 5 controller with views, using Entity Framework).</summary>
    public class CoursesController : Controller
    {
        private readonly SchoolDBEntities db = new SchoolDBEntities();

        // GET: Courses
        public ActionResult Index(string search)
        {
            var query = db.Courses.Include(x => x.Department).AsQueryable();
            ViewBag.Search = search;
            return View(query.ToList().Where(x => string.IsNullOrEmpty(search) || (x.Title ?? "").ToLower().Contains(search.ToLower())).ToList());
        }

        // GET: Courses/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Courses.Include(x => x.Department).FirstOrDefault(x => x.CourseID == id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // GET: Courses/Create
        public ActionResult Create()
        {
            PopulateLists(null);
            return View();
        }

        // POST: Courses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CourseID,Title,Credits,DepartmentID")] Course item)
        {
            if (ModelState.IsValid)
            {
                db.Courses.Add(item);
                db.SaveChanges();
                TempData["Message"] = "Course created.";
                return RedirectToAction("Index");
            }
            PopulateLists(item);
            return View(item);
        }

        // GET: Courses/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Courses.Find(id);
            if (item == null) return HttpNotFound();
            PopulateLists(item);
            return View(item);
        }

        // POST: Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CourseID,Title,Credits,DepartmentID")] Course item)
        {
            if (ModelState.IsValid)
            {
                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Message"] = "Course updated.";
                return RedirectToAction("Index");
            }
            PopulateLists(item);
            return View(item);
        }

        // GET: Courses/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Courses.Include(x => x.Department).FirstOrDefault(x => x.CourseID == id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var item = db.Courses.Find(id);
            if (item != null)
            {
                db.Courses.Remove(item);
                try
                {
                    db.SaveChanges();
                    TempData["Message"] = "Course deleted.";
                }
                catch (System.Data.Entity.Infrastructure.DbUpdateException)
                {
                    TempData["Message"] = "Cannot delete: this course is still referenced by other records.";
                }
            }
            return RedirectToAction("Index");
        }

        private void PopulateLists(Course selected)
        {
            ViewBag.DepartmentID = new SelectList(db.Departments.ToList(), "DepartmentID", "Name", selected?.DepartmentID);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
