using System;

namespace StudentReportApp.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
    }

    public class StudentReportViewModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public System.Collections.Generic.List<Student> Students { get; set; }
    }
}
