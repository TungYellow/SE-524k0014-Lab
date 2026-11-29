using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using ASPNETWebAppMVCStudentApp.Models;

namespace ASPNETWebAppMVCStudentApp.Controllers
{
    /// <summary>CRUD for Instructors (MVC 5 controller with views, using Entity Framework).</summary>
    public class InstructorsController : Controller
    {
        private readonly SchoolDBEntities db = new SchoolDBEntities();

        // GET: Instructors
        public ActionResult Index(string search)
        {
            var query = db.Instructors.AsQueryable();
            ViewBag.Search = search;
            return View(query.ToList().Where(x => string.IsNullOrEmpty(search) || (x.FirstName ?? "").ToLower().Contains(search.ToLower()) || (x.LastName ?? "").ToLower().Contains(search.ToLower())).ToList());
        }

        // GET: Instructors/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Instructors.FirstOrDefault(x => x.InstructorID == id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // GET: Instructors/Create
        public ActionResult Create()
        {
            PopulateLists(null);
            return View();
        }

        // POST: Instructors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "InstructorID,FirstName,LastName,HireDate")] Instructor item)
        {
            if (ModelState.IsValid)
            {
                db.Instructors.Add(item);
                db.SaveChanges();
                TempData["Message"] = "Instructor created.";
                return RedirectToAction("Index");
            }
            PopulateLists(item);
            return View(item);
        }

        // GET: Instructors/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Instructors.Find(id);
            if (item == null) return HttpNotFound();
            PopulateLists(item);
            return View(item);
        }

        // POST: Instructors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "InstructorID,FirstName,LastName,HireDate")] Instructor item)
        {
            if (ModelState.IsValid)
            {
                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Message"] = "Instructor updated.";
                return RedirectToAction("Index");
            }
            PopulateLists(item);
            return View(item);
        }

        // GET: Instructors/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var item = db.Instructors.FirstOrDefault(x => x.InstructorID == id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // POST: Instructors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var item = db.Instructors.Find(id);
            if (item != null)
            {
                db.Instructors.Remove(item);
                try
                {
                    db.SaveChanges();
                    TempData["Message"] = "Instructor deleted.";
                }
                catch (System.Data.Entity.Infrastructure.DbUpdateException)
                {
                    TempData["Message"] = "Cannot delete: this instructor is still referenced by other records.";
                }
            }
            return RedirectToAction("Index");
        }

        private void PopulateLists(Instructor selected)
        {
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
