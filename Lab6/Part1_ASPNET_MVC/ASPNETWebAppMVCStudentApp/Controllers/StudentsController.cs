using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using ASPNETWebAppMVCStudentApp.Models;

namespace ASPNETWebAppMVCStudentApp.Controllers
{
    /// <summary>CRUD for Students (MVC 5 controller with views, using Entity Framework).</summary>
    public class StudentsController : Controller
    {
        private readonly SchoolDBEntities db = new SchoolDBEntities();

        // GET: Students
        public ActionResult Index(string search)
        {
            var query = db.Students.AsQueryable();
            ViewBag.Search = search;
            return View(query.ToList().Where(x => string.IsNullOrEmpty(search) || (x.FirstName ?? "").ToLower().Contains(search.ToLower()) || (x.LastName ?? "").ToLower().Contains(search.ToLower())).ToList());
        }

        // GET: Students/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Students.FirstOrDefault(x => x.StudentID == id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // GET: Students/Create
        public ActionResult Create()
        {
            PopulateLists(null);
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "StudentID,FirstName,LastName,EnrollmentDate")] Student item)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(item);
                db.SaveChanges();
                TempData["Message"] = "Student created.";
                return RedirectToAction("Index");
            }
            PopulateLists(item);
            return View(item);
        }

        // GET: Students/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Students.Find(id);
            if (item == null) return HttpNotFound();
            PopulateLists(item);
            return View(item);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "StudentID,FirstName,LastName,EnrollmentDate")] Student item)
        {
            if (ModelState.IsValid)
            {
                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Message"] = "Student updated.";
                return RedirectToAction("Index");
            }
            PopulateLists(item);
            return View(item);
        }

        // GET: Students/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Students.FirstOrDefault(x => x.StudentID == id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var item = db.Students.Find(id);
            if (item != null)
            {
                db.Students.Remove(item);
                try
                {
                    db.SaveChanges();
                    TempData["Message"] = "Student deleted.";
                }
                catch (System.Data.Entity.Infrastructure.DbUpdateException)
                {
                    TempData["Message"] = "Cannot delete: this student is still referenced by other records.";
                }
            }
            return RedirectToAction("Index");
        }

        private void PopulateLists(Student selected)
        {
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
