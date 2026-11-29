using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ASPNETWebAppMVCStudentApp.Models;
using Microsoft.Reporting.WebForms;

namespace ASPNETWebAppMVCStudentApp.Controllers
{
    /// <summary>Exercise 4 – filtered student report: Print Preview (HTML) or Export to PDF (RDLC LocalReport).</summary>
    public class ReportController : Controller
    {
        private readonly SchoolDBEntities _context = new SchoolDBEntities();

        public ActionResult Index()
        {
            var model = new CourseViewModel { Courses = new SelectList(_context.Courses.OrderBy(c => c.Title).ToList(), "CourseID", "Title") };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Generate(int selectedCourseID, string reportAction)
        {
            var course = _context.Courses.Find(selectedCourseID);
            if (course == null) return HttpNotFound();
            var rows = GetRows(selectedCourseID);

            if (reportAction == "export")
            {
                var localReport = new LocalReport { ReportPath = Server.MapPath("~/Reports/StudentReport.rdlc") };
                localReport.DataSources.Add(new ReportDataSource("StudentDataSet", rows));
                localReport.SetParameters(new ReportParameter("CourseTitle", course.Title));
                byte[] reportBytes = localReport.Render("PDF");
                return File(reportBytes, "application/pdf", "StudentReport_" + selectedCourseID + ".pdf");
            }

            return View("Preview", new StudentReportViewModel { CourseID = course.CourseID, CourseTitle = course.Title, Rows = rows });
        }

        private List<StudentReportRow> GetRows(int courseId) =>
            _context.Enrollments
                .Where(e => e.CourseID == courseId && e.Student != null)
                .OrderBy(e => e.Student.LastName)
                .Select(e => new StudentReportRow { StudentID = e.Student.StudentID, FirstName = e.Student.FirstName, LastName = e.Student.LastName, Grade = e.Grade })
                .ToList();

        protected override void Dispose(bool disposing)
        {
            if (disposing) _context.Dispose();
            base.Dispose(disposing);
        }
    }
}
