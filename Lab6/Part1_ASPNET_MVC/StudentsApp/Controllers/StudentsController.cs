using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using StudentsApp.Models;

namespace StudentsApp.Controllers
{
    /// <summary>CRUD for Students (MVC 5 controller with views, using Entity Framework).</summary>
    public class StudentsController : Controller
    {
        private readonly StudentsDBEntities db = new StudentsDBEntities();

        // GET: Students
        public ActionResult Index(string search)
        {
            var query = db.tblStudents.AsQueryable();
            ViewBag.Search = search;
            return View(query.ToList().Where(x => string.IsNullOrEmpty(search) || (x.FirstName ?? "").ToLower().Contains(search.ToLower()) || (x.LastName ?? "").ToLower().Contains(search.ToLower()) || (x.Email ?? "").ToLower().Contains(search.ToLower())).ToList());
        }

        // GET: Students/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.tblStudents.FirstOrDefault(x => x.StudentID == id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // GET: Students/Create
        public ActionResult Create()
        {
            PopulateLists(null);
            return View();
        }

        // POST: tblStudents/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "StudentID,FirstName,LastName,Email,EnrollmentDate")] tblStudent item)
        {
            if (ModelState.IsValid)
            {
                db.tblStudents.Add(item);
                db.SaveChanges();
                TempData["Message"] = "tblStudent created.";
                return RedirectToAction("Index");
            }
            PopulateLists(item);
            return View(item);
        }

        // GET: Students/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.tblStudents.Find(id);
            if (item == null) return HttpNotFound();
            PopulateLists(item);
            return View(item);
        }

        // POST: tblStudents/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "StudentID,FirstName,LastName,Email,EnrollmentDate")] tblStudent item)
        {
            if (ModelState.IsValid)
            {
                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Message"] = "tblStudent updated.";
                return RedirectToAction("Index");
            }
            PopulateLists(item);
            return View(item);
        }

        // GET: Students/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.tblStudents.FirstOrDefault(x => x.StudentID == id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // POST: tblStudents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var item = db.tblStudents.Find(id);
            if (item != null)
            {
                db.tblStudents.Remove(item);
                try
                {
                    db.SaveChanges();
                    TempData["Message"] = "tblStudent deleted.";
                }
                catch (System.Data.Entity.Infrastructure.DbUpdateException)
                {
                    TempData["Message"] = "Cannot delete: this tblstudent is still referenced by other records.";
                }
            }
            return RedirectToAction("Index");
        }

        private void PopulateLists(tblStudent selected)
        {
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
