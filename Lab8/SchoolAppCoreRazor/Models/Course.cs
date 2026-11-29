using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolAppCoreRazor.Models
{
    public class Course
    {
        public int CourseID { get; set; }

        [Required, StringLength(100)]
        public required string Title { get; set; }

        [Range(1, 10)]
        public int Credits { get; set; }

        [Display(Name = "Department")]
        public int DepartmentID { get; set; }
        public Department? Department { get; set; }

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
