using System.Data.Entity;

namespace DAL
{
    /// <summary>LabDB context – connection string "MyConn" in the UI project's App.config / Web.config.</summary>
    public class Exer1DbContext : DbContext
    {
        static Exer1DbContext() { Database.SetInitializer<Exer1DbContext>(null); } // database already exists (Lab3.sql)
        public Exer1DbContext() : base("name=MyConn") { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<User> Users { get; set; }
    }

    /// <summary>SchoolDB context – connection string "SchoolConn".</summary>
    public class SchoolDbContext : DbContext
    {
        static SchoolDbContext() { Database.SetInitializer<SchoolDbContext>(null); }
        public SchoolDbContext() : base("name=SchoolConn") { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
