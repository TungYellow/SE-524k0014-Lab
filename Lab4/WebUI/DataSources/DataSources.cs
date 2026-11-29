using System.Collections.Generic;
using System.ComponentModel;
using BLL;
using DAL;

namespace WebUI.DataSources
{
    // Thin adapters so <asp:ObjectDataSource> can call the BLL services (Select / Insert / Update / Delete).
    // The presentation layer never touches EF or SQL directly.
    [DataObject]
    public class CustomerSource
    {
        private readonly CustomerService s = new CustomerService();
        [DataObjectMethod(DataObjectMethodType.Select)] public List<Customer> Select() => s.GetAllCustomers();
        [DataObjectMethod(DataObjectMethodType.Insert)] public void Insert(Customer c) => s.AddCustomer(c);
        [DataObjectMethod(DataObjectMethodType.Update)] public void Update(Customer c) => s.UpdateCustomer(c);
        [DataObjectMethod(DataObjectMethodType.Delete)] public void Delete(Customer c) => s.DeleteCustomer(c.Id);
    }

    [DataObject]
    public class ProductSource
    {
        private readonly ProductService s = new ProductService();
        [DataObjectMethod(DataObjectMethodType.Select)] public List<Product> Select() => s.GetAll();
        [DataObjectMethod(DataObjectMethodType.Insert)] public void Insert(Product p) => s.Add(p);
        [DataObjectMethod(DataObjectMethodType.Update)] public void Update(Product p) => s.Update(p);
        [DataObjectMethod(DataObjectMethodType.Delete)] public void Delete(Product p) => s.Delete(p.Id);
    }

    [DataObject]
    public class SupplierSource
    {
        private readonly SupplierService s = new SupplierService();
        [DataObjectMethod(DataObjectMethodType.Select)] public List<Supplier> Select() => s.GetAll();
        [DataObjectMethod(DataObjectMethodType.Insert)] public void Insert(Supplier x) => s.Add(x);
        [DataObjectMethod(DataObjectMethodType.Update)] public void Update(Supplier x) => s.Update(x);
        [DataObjectMethod(DataObjectMethodType.Delete)] public void Delete(Supplier x) => s.Delete(x.Id);
    }

    [DataObject]
    public class StudentSource
    {
        private readonly StudentService s = new StudentService();
        [DataObjectMethod(DataObjectMethodType.Select)] public List<Student> Select() => s.GetAll();
        [DataObjectMethod(DataObjectMethodType.Insert)] public void Insert(Student x) => s.Add(x);
        [DataObjectMethod(DataObjectMethodType.Update)] public void Update(Student x) => s.Update(x);
        [DataObjectMethod(DataObjectMethodType.Delete)] public void Delete(Student x) => s.Delete(x.StudentID);
    }

    [DataObject]
    public class CourseSource
    {
        private readonly CourseService s = new CourseService();
        [DataObjectMethod(DataObjectMethodType.Select)] public List<Course> Select() => s.GetAll();
        [DataObjectMethod(DataObjectMethodType.Insert)] public void Insert(Course x) => s.Add(x);
        [DataObjectMethod(DataObjectMethodType.Update)] public void Update(Course x) => s.Update(x);
        [DataObjectMethod(DataObjectMethodType.Delete)] public void Delete(Course x) => s.Delete(x.CourseID);
    }

    [DataObject]
    public class InstructorSource
    {
        private readonly InstructorService s = new InstructorService();
        [DataObjectMethod(DataObjectMethodType.Select)] public List<Instructor> Select() => s.GetAll();
        [DataObjectMethod(DataObjectMethodType.Insert)] public void Insert(Instructor x) => s.Add(x);
        [DataObjectMethod(DataObjectMethodType.Update)] public void Update(Instructor x) => s.Update(x);
        [DataObjectMethod(DataObjectMethodType.Delete)] public void Delete(Instructor x) => s.Delete(x.InstructorID);
    }

    [DataObject]
    public class DepartmentSource
    {
        private readonly DepartmentService s = new DepartmentService();
        [DataObjectMethod(DataObjectMethodType.Select)] public List<Department> Select() => s.GetAll();
        [DataObjectMethod(DataObjectMethodType.Insert)] public void Insert(Department x) => s.Add(x);
        [DataObjectMethod(DataObjectMethodType.Update)] public void Update(Department x) => s.Update(x);
        [DataObjectMethod(DataObjectMethodType.Delete)] public void Delete(Department x) => s.Delete(x.DepartmentID);
    }
}
