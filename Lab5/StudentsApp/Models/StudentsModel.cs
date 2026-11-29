using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace StudentsApp.Models
{
    /// <summary>Entity for table tblStudents (StudentsDB) – Database First mapping.</summary>
    [Table("tblStudents")]
    public class tblStudent
    {
        [Key] public int StudentID { get; set; }
        [Required, StringLength(50), Display(Name = "First name")] public string FirstName { get; set; }
        [Required, StringLength(50), Display(Name = "Last name")] public string LastName { get; set; }
        [Required, StringLength(100), EmailAddress] public string Email { get; set; }
        [Column(TypeName = "date"), DataType(DataType.Date), Display(Name = "Enrollment date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime EnrollmentDate { get; set; } = DateTime.Today;
    }

    public class StudentsDBEntities : DbContext
    {
        static StudentsDBEntities() { Database.SetInitializer<StudentsDBEntities>(null); }
        public StudentsDBEntities() : base("name=StudentsDBEntities") { }
        public DbSet<tblStudent> tblStudents { get; set; }
    }
}
