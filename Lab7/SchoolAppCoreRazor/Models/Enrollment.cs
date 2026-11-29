using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolAppCoreRazor.Models
{
    public class Enrollment
    {
        public int EnrollmentID { get; set; }

        [Display(Name = "Course")]
        public int? CourseID { get; set; }
        public Course? Course { get; set; }

        [Display(Name = "Student")]
        public int? StudentID { get; set; }
        public Student? Student { get; set; }

        [Range(0, 4), Column(TypeName = "decimal(3, 2)")]
        public decimal? Grade { get; set; }
    }
}
