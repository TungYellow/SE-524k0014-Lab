using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace ASPNETWebAppMVCStudentApp.Models
{
    // Entity classes mapped to the SchoolMvcDB tables (Database First – tables are created by Database/Lab6_Part1_MVC.sql).
    public class Department
    {
        public int DepartmentID { get; set; }
        [Required, StringLength(50)] public string Name { get; set; }
        [DataType(DataType.Currency), Range(0, 1000000000)] public decimal Budget { get; set; }
        [Column(TypeName = "date"), DataType(DataType.Date), Display(Name = "Start date"), DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime StartDate { get; set; } = DateTime.Today;
        public virtual ICollection<Course> Courses { get; set; }
    }

    public class Instructor
    {
        public int InstructorID { get; set; }
        [Required, StringLength(50), Display(Name = "First name")] public string FirstName { get; set; }
        [Required, StringLength(50), Display(Name = "Last name")] public string LastName { get; set; }
        [Column(TypeName = "date"), DataType(DataType.Date), Display(Name = "Hire date"), DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime HireDate { get; set; } = DateTime.Today;
        [NotMapped] public string FullName => FirstName + " " + LastName;
    }

    public class Course
    {
        public int CourseID { get; set; }
        [Required, StringLength(100)] public string Title { get; set; }
        [Range(1, 10)] public int Credits { get; set; }
        [Display(Name = "Department")] public int? DepartmentID { get; set; }
        public virtual Department Department { get; set; }
        public virtual ICollection<Enrollment> Enrollments { get; set; }
    }

    public class Student
    {
        public int StudentID { get; set; }
        [Required, StringLength(50), Display(Name = "First name")] public string FirstName { get; set; }
        [Required, StringLength(50), Display(Name = "Last name")] public string LastName { get; set; }
        [Column(TypeName = "date"), DataType(DataType.Date), Display(Name = "Enrollment date"), DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime EnrollmentDate { get; set; } = DateTime.Today;
        [NotMapped] public string FullName => FirstName + " " + LastName;
        public virtual ICollection<Enrollment> Enrollments { get; set; }
    }

    public class Enrollment
    {
        public int EnrollmentID { get; set; }
        [Display(Name = "Course")] public int? CourseID { get; set; }
        [Display(Name = "Student")] public int? StudentID { get; set; }
        [Range(0, 4)] public decimal? Grade { get; set; }
        public virtual Course Course { get; set; }
        public virtual Student Student { get; set; }
    }

    /// <summary>Exercise 3 – login table. Passwords are stored as SHA-256 hex, never in plain text.</summary>
    [Table("tblUser")]
    public class User
    {
        [Key] public int UserID { get; set; }
        [Required, StringLength(50)] public string Username { get; set; }
        [Required, StringLength(64)] public string PasswordHash { get; set; }
        [StringLength(100)] public string Email { get; set; }
        [StringLength(100)] public string FullName { get; set; }
    }

    public class SchoolDBEntities : DbContext
    {
        static SchoolDBEntities() { Database.SetInitializer<SchoolDBEntities>(null); }
        public SchoolDBEntities() : base("name=SchoolDBEntities") { }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
