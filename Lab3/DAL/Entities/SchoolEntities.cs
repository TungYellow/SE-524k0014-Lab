using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    // ---------- SchoolDB (Homework – same schema as Lab 2) ----------
    [Table("tblStudents")]
    public class Student
    {
        [Key] public int StudentID { get; set; }
        [Required, StringLength(100)] public string StudentName { get; set; }
        [Column(TypeName = "date")] public DateTime DateOfBirth { get; set; } = new DateTime(2005, 1, 1);
        [Required, StringLength(50)] public string City { get; set; }
        public int Age { get; set; }
        public int YearOfEnroll { get; set; }
        [StringLength(50)] public string Major { get; set; }
        public decimal? GPA { get; set; }
    }

    [Table("tblDepartments")]
    public class Department
    {
        [Key] public int DepartmentID { get; set; }
        [Required, StringLength(100)] public string DepartmentName { get; set; }
    }

    [Table("tblInstructors")]
    public class Instructor
    {
        [Key] public int InstructorID { get; set; }
        [Required, StringLength(100)] public string InstructorName { get; set; }
        public int DepartmentID { get; set; }
    }

    [Table("tblCourses")]
    public class Course
    {
        [Key] public int CourseID { get; set; }
        [Required, StringLength(100)] public string CourseName { get; set; }
        public int Credits { get; set; }
        public int DepartmentID { get; set; }
        public int InstructorID { get; set; }
    }

    [Table("tblStudentCourses")]
    public class StudentCourse
    {
        [Key, Column(Order = 0)] public int StudentID { get; set; }
        [Key, Column(Order = 1)] public int CourseID { get; set; }
    }
}
