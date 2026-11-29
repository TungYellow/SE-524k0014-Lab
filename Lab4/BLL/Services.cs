using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DAL;

namespace BLL
{
    /// <summary>Thrown when a business rule fails – the UI shows the message to the user.</summary>
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }

    /// <summary>Common CRUD service: validation lives here (BLL), data access in DAL.</summary>
    public abstract class CrudService<T, TContext> where T : class where TContext : System.Data.Entity.DbContext, new()
    {
        protected readonly Repository<T, TContext> Repo;
        protected CrudService(Repository<T, TContext> repo) { Repo = repo; }

        public List<T> GetAll() => Repo.GetAll();
        public T Get(params object[] keys) => Repo.GetById(keys);
        public void Add(T e) { Validate(e); Repo.Add(e); }
        public void Update(T e) { Validate(e); Repo.Update(e); }
        public void Delete(params object[] keys) => Repo.Delete(keys);

        protected abstract void Validate(T entity);

        protected static void Require(bool condition, string message)
        {
            if (!condition) throw new BusinessException(message);
        }
    }

    // ---------------- Exercise 1–3 ----------------
    public class CustomerService : CrudService<Customer, Exer1DbContext>
    {
        private static readonly Regex EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private readonly CustomerRepository _customerRepository;

        public CustomerService() : this(new CustomerRepository()) { }
        private CustomerService(CustomerRepository repo) : base(repo) { _customerRepository = repo; }

        public void AddCustomer(Customer c) => Add(c);
        public Customer GetCustomer(int id) => _customerRepository.GetCustomerById(id);
        public List<Customer> GetAllCustomers() => _customerRepository.GetAllCustomers();
        public void UpdateCustomer(Customer c) => Update(c);
        public void DeleteCustomer(int id) => Delete(id);

        protected override void Validate(Customer c)
        {
            Require(!string.IsNullOrWhiteSpace(c.Name), "Customer name is required.");
            Require(!string.IsNullOrWhiteSpace(c.Email) && EmailRegex.IsMatch(c.Email), "Please enter a valid email address.");
            c.Name = c.Name.Trim();
            c.Email = c.Email.Trim().ToLowerInvariant();
        }
    }

    public class ProductService : CrudService<Product, Exer1DbContext>
    {
        public ProductService() : base(new ProductRepository()) { }
        protected override void Validate(Product p)
        {
            Require(!string.IsNullOrWhiteSpace(p.Name), "Product name is required.");
            Require(p.Price >= 0, "Price cannot be negative.");
            Require(p.Stock >= 0, "Stock cannot be negative.");
            Require(new SupplierRepository().GetById(p.SupplierId) != null, "SupplierId does not exist.");
        }
    }

    public class SupplierService : CrudService<Supplier, Exer1DbContext>
    {
        public SupplierService() : base(new SupplierRepository()) { }
        protected override void Validate(Supplier s) => Require(!string.IsNullOrWhiteSpace(s.Name), "Supplier name is required.");
    }

    /// <summary>Exercise 2 – login logic moved out of the form into the BLL.</summary>
    public class AuthService
    {
        private readonly UserRepository _users;
        public AuthService(bool schoolDb = false) { _users = new UserRepository(schoolDb); }

        public User Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                throw new BusinessException("Please enter username and password.");
            var user = _users.FindByCredentials(username.Trim(), password);
            if (user == null) throw new BusinessException("Login failed. Please check your username and password.");
            return user;
        }
    }

    // ---------------- Homework: School Management ----------------
    public class StudentService : CrudService<Student, SchoolDbContext>
    {
        public StudentService() : base(new StudentRepository()) { }
        protected override void Validate(Student s)
        {
            Require(!string.IsNullOrWhiteSpace(s.StudentName), "Student name is required.");
            Require(!string.IsNullOrWhiteSpace(s.City), "City is required.");
            Require(s.Age > 0 && s.Age < 120, "Age must be between 1 and 119.");
            Require(s.YearOfEnroll >= 1990 && s.YearOfEnroll <= DateTime.Now.Year + 1, "Year of enroll is not valid.");
            Require(s.GPA == null || (s.GPA >= 0 && s.GPA <= 4), "GPA must be between 0 and 4.");
            Require(s.DateOfBirth < DateTime.Today, "Date of birth must be in the past.");
        }
    }

    public class DepartmentService : CrudService<Department, SchoolDbContext>
    {
        public DepartmentService() : base(new DepartmentRepository()) { }
        protected override void Validate(Department d) => Require(!string.IsNullOrWhiteSpace(d.DepartmentName), "Department name is required.");
    }

    public class InstructorService : CrudService<Instructor, SchoolDbContext>
    {
        public InstructorService() : base(new InstructorRepository()) { }
        protected override void Validate(Instructor i)
        {
            Require(!string.IsNullOrWhiteSpace(i.InstructorName), "Instructor name is required.");
            Require(new DepartmentRepository().GetById(i.DepartmentID) != null, "DepartmentID does not exist.");
        }
    }

    public class CourseService : CrudService<Course, SchoolDbContext>
    {
        public CourseService() : base(new CourseRepository()) { }
        protected override void Validate(Course c)
        {
            Require(!string.IsNullOrWhiteSpace(c.CourseName), "Course name is required.");
            Require(c.Credits >= 1 && c.Credits <= 10, "Credits must be between 1 and 10.");
            Require(new DepartmentRepository().GetById(c.DepartmentID) != null, "DepartmentID does not exist.");
            Require(new InstructorRepository().GetById(c.InstructorID) != null, "InstructorID does not exist.");
        }
    }

    public class EnrollmentService
    {
        private readonly StudentCourseRepository _repo = new StudentCourseRepository();

        public List<StudentCourse> GetByCourse(int courseId) => _repo.Find(x => x.CourseID == courseId);

        public void Enroll(int studentId, int courseId)
        {
            if (_repo.GetById(studentId, courseId) != null) throw new BusinessException("This student is already enrolled in that course.");
            _repo.Add(new StudentCourse { StudentID = studentId, CourseID = courseId });
        }

        public void Move(int studentId, int fromCourseId, int toCourseId)
        {
            if (fromCourseId == toCourseId) return;
            Enroll(studentId, toCourseId);
            _repo.Delete(studentId, fromCourseId);
        }

        public void Remove(int studentId, int courseId) => _repo.Delete(studentId, courseId);
    }
}
