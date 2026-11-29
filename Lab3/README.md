# Lab 3 – 3-Tier architecture with Windows Forms

Solution `Exer1App.sln`:

* **DAL** – Entity Framework 6 entities, `Exer1DbContext` (LabDB, connection `MyConn`), `SchoolDbContext` (SchoolDB, connection `SchoolConn`),
  generic `Repository<T>` + `CustomerRepository`, `UserRepository`, …
* **BLL** – services with the business rules (validation, e-mail format, FK checks, duplicate enrollment) – `CustomerService`, `ProductService`,
  `SupplierService`, `AuthService`, `StudentService`, `CourseService`, `EnrollmentService`, …
* **WinFormUI** – Exercise 1 `CustomerForm` (Add / Get / Update / Delete + grid), Exercise 2 `LoginForm`, Exercise 3 `MainForm` with MenuStrip → Customers, Products, Suppliers.
* **SchoolWinFormUI** – Homework: the Lab 2 School Management System rebuilt on the same DAL/BLL (Login → Main → Students/Courses/Instructors/Departments + Enrollments).

Run `Database/Lab3.sql` (LabDB) and `../Lab2/Database/Lab2.sql` (SchoolDB). Set **WinFormUI** or **SchoolWinFormUI** as the startup project. Login `admin / admin123`.
