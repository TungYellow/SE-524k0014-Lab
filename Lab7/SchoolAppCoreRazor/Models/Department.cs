using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolAppCoreRazor.Models
{
    public class Department
    {
        public int DepartmentID { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [DataType(DataType.Currency), Column(TypeName = "decimal(18, 2)")]
        public decimal Budget { get; set; }

        [DataType(DataType.Date), Column(TypeName = "date"), Display(Name = "Start date")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        public ICollection<Course>? Courses { get; set; }
    }
}
