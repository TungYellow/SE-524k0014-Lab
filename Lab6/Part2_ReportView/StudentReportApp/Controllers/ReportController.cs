using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;
using System.Web.Mvc;
using StudentReportApp.Models;

namespace StudentReportApp.Controllers
{
    /// <summary>Lab 6 – filter students by birth date range and show the result as a report (ADO.NET + MVC).</summary>
    public class ReportController : Controller
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["MyRpt"].ConnectionString;

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GenerateReport(DateTime? fromDate, DateTime? toDate)
        {
            if (fromDate == null || toDate == null)
            {
                ModelState.AddModelError("", "Please choose both dates.");
                return View("Index");
            }
            if (fromDate > toDate)
            {
                ModelState.AddModelError("", "\"From Date\" must be before \"To Date\".");
                return View("Index");
            }
            var model = new StudentReportViewModel { FromDate = fromDate.Value, ToDate = toDate.Value, Students = Query(fromDate.Value, toDate.Value) };
            return View("ReportView", model);
        }

        /// <summary>Bonus: download the same report as CSV (opens in Excel).</summary>
        [HttpGet]
        public ActionResult ExportCsv(DateTime fromDate, DateTime toDate)
        {
            var sb = new StringBuilder("Id,Name,BirthDate\r\n");
            foreach (var s in Query(fromDate, toDate))
                sb.AppendFormat("{0},\"{1}\",{2:yyyy-MM-dd}\r\n", s.Id, s.Name.Replace("\"", "\"\""), s.BirthDate);
            var bytes = Encoding.UTF8.GetPreamble();
            var body = Encoding.UTF8.GetBytes(sb.ToString());
            var all = new byte[bytes.Length + body.Length];
            bytes.CopyTo(all, 0); body.CopyTo(all, bytes.Length);
            return File(all, "text/csv", "StudentReport.csv");
        }

        private List<Student> Query(DateTime fromDate, DateTime toDate)
        {
            var students = new List<Student>();
            using (var conn = new SqlConnection(connectionString))
            {
                const string query = "SELECT Id, Name, BirthDate FROM Student WHERE BirthDate BETWEEN @FromDate AND @ToDate ORDER BY BirthDate";
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            Id = (int)reader["Id"],
                            Name = (string)reader["Name"],
                            BirthDate = (DateTime)reader["BirthDate"]
                        });
                    }
                }
            }
            return students;
        }
    }
}
