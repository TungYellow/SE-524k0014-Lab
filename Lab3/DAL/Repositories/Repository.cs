using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace DAL
{
    /// <summary>
    /// Generic repository: every call uses a fresh short-lived DbContext,
    /// so the UI never keeps stale tracked entities between operations.
    /// </summary>
    public class Repository<T, TContext> where T : class where TContext : DbContext, new()
    {
        public List<T> GetAll()
        {
            using (var db = new TContext()) return db.Set<T>().AsNoTracking().ToList();
        }

        public List<T> Find(Expression<Func<T, bool>> predicate)
        {
            using (var db = new TContext()) return db.Set<T>().AsNoTracking().Where(predicate).ToList();
        }

        public T GetById(params object[] keys)
        {
            using (var db = new TContext()) return db.Set<T>().Find(keys);
        }

        public void Add(T entity)
        {
            using (var db = new TContext())
            {
                db.Set<T>().Add(entity);
                db.SaveChanges();
            }
        }

        public void Update(T entity)
        {
            using (var db = new TContext())
            {
                db.Set<T>().Attach(entity);
                db.Entry(entity).State = EntityState.Modified;
                db.SaveChanges();
            }
        }

        public void Delete(params object[] keys)
        {
            using (var db = new TContext())
            {
                var entity = db.Set<T>().Find(keys);
                if (entity == null) return;
                db.Set<T>().Remove(entity);
                db.SaveChanges();
            }
        }
    }

    // Exercise 1 – the CustomerRepository from the handout (Id property fixed: handout mixed Id / CustomerID).
    public class CustomerRepository : Repository<Customer, Exer1DbContext>
    {
        public void AddCustomer(Customer customer) => Add(customer);
        public Customer GetCustomerById(int id) => GetById(id);
        public List<Customer> GetAllCustomers() => GetAll();
        public void UpdateCustomer(Customer customer) => Update(customer);
        public void DeleteCustomer(int id) => Delete(id);
    }

    public class ProductRepository : Repository<Product, Exer1DbContext> { }
    public class SupplierRepository : Repository<Supplier, Exer1DbContext> { }

    public class UserRepository
    {
        private readonly bool school;
        public UserRepository(bool schoolDb = false) { school = schoolDb; }

        public User FindByCredentials(string username, string password)
        {
            using (DbContext db = school ? (DbContext)new SchoolDbContext() : new Exer1DbContext())
                return db.Set<User>().AsNoTracking().FirstOrDefault(u => u.Username == username && u.Password == password);
        }
    }

    public class StudentRepository : Repository<Student, SchoolDbContext> { }
    public class DepartmentRepository : Repository<Department, SchoolDbContext> { }
    public class InstructorRepository : Repository<Instructor, SchoolDbContext> { }
    public class CourseRepository : Repository<Course, SchoolDbContext> { }
    public class StudentCourseRepository : Repository<StudentCourse, SchoolDbContext> { }
}
