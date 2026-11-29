using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolAppCoreRazor.Models
{
    public class Student
    {
        public int StudentID { get; set; }

        [Required, StringLength(50)]
        public required string FirstName { get; set; }

        [Required, StringLength(50)]
        public required string LastName { get; set; }

        [DataType(DataType.Date), Column(TypeName = "date"), Display(Name = "Enrollment date")]
        public DateTime EnrollmentDate { get; set; } = DateTime.Today;

        [NotMapped, Display(Name = "Full name")]
        public string FullName => FirstName + " " + LastName;

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
