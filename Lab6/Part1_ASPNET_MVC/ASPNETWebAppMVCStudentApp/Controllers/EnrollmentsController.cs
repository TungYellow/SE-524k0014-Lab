using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using ASPNETWebAppMVCStudentApp.Models;

namespace ASPNETWebAppMVCStudentApp.Controllers
{
    /// <summary>CRUD for Enrollments (MVC 5 controller with views, using Entity Framework).</summary>
    public class EnrollmentsController : Controller
    {
        private readonly SchoolDBEntities db = new SchoolDBEntities();

        // GET: Enrollments
        public ActionResult Index(string search)
        {
            var query = db.Enrollments.Include(x => x.Course).Include(x => x.Student).AsQueryable();
            ViewBag.Search = search;
            return View(query.ToList());
        }

        // GET: Enrollments/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Enrollments.Include(x => x.Course).Include(x => x.Student).FirstOrDefault(x => x.EnrollmentID == id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // GET: Enrollments/Create
        public ActionResult Create()
        {
            PopulateLists(null);
            return View();
        }

        // POST: Enrollments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "EnrollmentID,CourseID,StudentID,Grade")] Enrollment item)
        {
            if (ModelState.IsValid)
            {
                db.Enrollments.Add(item);
                db.SaveChanges();
                TempData["Message"] = "Enrollment created.";
                return RedirectToAction("Index");
            }
            PopulateLists(item);
            return View(item);
        }

        // GET: Enrollments/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Enrollments.Find(id);
            if (item == null) return HttpNotFound();
            PopulateLists(item);
            return View(item);
        }

        // POST: Enrollments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "EnrollmentID,CourseID,StudentID,Grade")] Enrollment item)
        {
            if (ModelState.IsValid)
            {
                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Message"] = "Enrollment updated.";
                return RedirectToAction("Index");
            }
            PopulateLists(item);
            return View(item);
        }

        // GET: Enrollments/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Enrollments.Include(x => x.Course).Include(x => x.Student).FirstOrDefault(x => x.EnrollmentID == id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // POST: Enrollments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var item = db.Enrollments.Find(id);
            if (item != null)
            {
                db.Enrollments.Remove(item);
                try
                {
                    db.SaveChanges();
                    TempData["Message"] = "Enrollment deleted.";
                }
                catch (System.Data.Entity.Infrastructure.DbUpdateException)
                {
                    TempData["Message"] = "Cannot delete: this enrollment is still referenced by other records.";
                }
            }
            return RedirectToAction("Index");
        }

        private void PopulateLists(Enrollment selected)
        {
            ViewBag.CourseID = new SelectList(db.Courses.ToList(), "CourseID", "Title", selected?.CourseID);
            ViewBag.StudentID = new SelectList(db.Students.ToList(), "StudentID", "FullName", selected?.StudentID);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
