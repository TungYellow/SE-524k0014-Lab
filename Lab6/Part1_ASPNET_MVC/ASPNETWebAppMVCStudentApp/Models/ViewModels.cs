using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace ASPNETWebAppMVCStudentApp.Models
{
    public class LoginViewModel
    {
        [Required] public string Username { get; set; }
        [Required, DataType(DataType.Password)] public string Password { get; set; }
        public string ReturnUrl { get; set; }
    }

    /// <summary>Exercise 4 – filter form model (course dropdown).</summary>
    public class CourseViewModel
    {
        [Display(Name = "Select Course")] public int SelectedCourseID { get; set; }
        public SelectList Courses { get; set; }
    }

    /// <summary>One row of the student report (dataset "StudentDataSet" in StudentReport.rdlc).</summary>
    public class StudentReportRow
    {
        public int StudentID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal? Grade { get; set; }
    }

    public class StudentReportViewModel
    {
        public string CourseTitle { get; set; }
        public int CourseID { get; set; }
        public List<StudentReportRow> Rows { get; set; }
    }
}
