using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using ASPNETWebAppMVCStudentApp.Models;

namespace ASPNETWebAppMVCStudentApp.Controllers
{
    /// <summary>CRUD for Departments (MVC 5 controller with views, using Entity Framework).</summary>
    public class DepartmentsController : Controller
    {
        private readonly SchoolDBEntities db = new SchoolDBEntities();

        // GET: Departments
        public ActionResult Index(string search)
        {
            var query = db.Departments.AsQueryable();
            ViewBag.Search = search;
            return View(query.ToList().Where(x => string.IsNullOrEmpty(search) || (x.Name ?? "").ToLower().Contains(search.ToLower())).ToList());
        }

        // GET: Departments/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Departments.FirstOrDefault(x => x.DepartmentID == id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // GET: Departments/Create
        public ActionResult Create()
        {
            PopulateLists(null);
            return View();
        }

        // POST: Departments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "DepartmentID,Name,Budget,StartDate")] Department item)
        {
            if (ModelState.IsValid)
            {
                db.Departments.Add(item);
                db.SaveChanges();
                TempData["Message"] = "Department created.";
                return RedirectToAction("Index");
            }
            PopulateLists(item);
            return View(item);
        }

        // GET: Departments/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Departments.Find(id);
            if (item == null) return HttpNotFound();
            PopulateLists(item);
            return View(item);
        }

        // POST: Departments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "DepartmentID,Name,Budget,StartDate")] Department item)
        {
            if (ModelState.IsValid)
            {
                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Message"] = "Department updated.";
                return RedirectToAction("Index");
            }
            PopulateLists(item);
            return View(item);
        }

        // GET: Departments/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Departments.FirstOrDefault(x => x.DepartmentID == id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // POST: Departments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var item = db.Departments.Find(id);
            if (item != null)
            {
                db.Departments.Remove(item);
                try
                {
                    db.SaveChanges();
                    TempData["Message"] = "Department deleted.";
                }
                catch (System.Data.Entity.Infrastructure.DbUpdateException)
                {
                    TempData["Message"] = "Cannot delete: this department is still referenced by other records.";
                }
            }
            return RedirectToAction("Index");
        }

        private void PopulateLists(Department selected)
        {
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
