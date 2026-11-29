using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolAppCoreRazor.Models
{
    public class Instructor
    {
        public int InstructorID { get; set; }

        [Required, StringLength(50)]
        public required string FirstName { get; set; }

        [Required, StringLength(50)]
        public required string LastName { get; set; }

        [DataType(DataType.Date), Column(TypeName = "date"), Display(Name = "Hire date")]
        public DateTime HireDate { get; set; } = DateTime.Today;

        [NotMapped, Display(Name = "Full name")]
        public string FullName => FirstName + " " + LastName;
    }
}
