using Microsoft.EntityFrameworkCore;

namespace SchoolAppCoreRazor.Models
{
    /// <summary>Creates/updates the database from the migrations and inserts sample data once.</summary>
    public static class DbInitializer
    {
        public static void Initialize(SchoolContext context)
        {
            if (context.Database.GetMigrations().Any())
                context.Database.Migrate();          // uses Migrations/…_InitialCreate.cs
            else
                context.Database.EnsureCreated();    // fallback before the first Add-Migration

            if (context.Departments.Any()) return;   // already seeded

            var cs = new Department { DepartmentName = "Computer Science", Budget = 120000m, StartDate = new DateTime(2023, 1, 1) };
            var se = new Department { DepartmentName = "Software Engineering", Budget = 150000m, StartDate = new DateTime(2024, 1, 1) };
            context.Departments.AddRange(cs, se);
            context.Instructors.AddRange(
                new Instructor { FirstName = "John", LastName = "Doe", HireDate = new DateTime(2020, 8, 15) },
                new Instructor { FirstName = "Ky-Trung", LastName = "Pham", HireDate = new DateTime(2015, 9, 1) });
            var c1 = new Course { Title = "Introduction to Programming", Credits = 3, Department = cs };
            var c2 = new Course { Title = "Software Engineering", Credits = 4, Department = se };
            context.Courses.AddRange(c1, c2);
            var s1 = new Student { FirstName = "Jane", LastName = "Smith", EnrollmentDate = new DateTime(2023, 9, 1) };
            var s2 = new Student { FirstName = "Tùng Anh", LastName = "Nguyễn", EnrollmentDate = new DateTime(2024, 9, 5) };
            context.Students.AddRange(s1, s2);
            context.Enrollments.AddRange(
                new Enrollment { Course = c1, Student = s1, Grade = 3.5m },
                new Enrollment { Course = c2, Student = s2, Grade = 3.8m },
                new Enrollment { Course = c1, Student = s2, Grade = 3.9m });
            context.SaveChanges();
        }
    }
}
