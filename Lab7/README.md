# Lab 7 – ASP.NET Core 8, Database First

1. Run `Database/Lab7.sql` in SSMS (creates **SchoolCoreDB** with Departments, Instructors, Courses, Students, Enrollments).
2. Open `Lab7_ASPNetCore_DBFirst.sln`.
   * `SchoolAppCoreRazor` – Exercise 1: Razor Pages CRUD for the 5 entities (`Pages/<Entity>/Index|Create|Edit|Details|Delete`).
   * `SchoolAppCoreMVC` – Exercise 2: MVC controllers + views for the same entities.
   * Both have a **Report** page (Exercise 4): choose a course → preview, print / save as PDF, export CSV.
3. Connection string `SchoolDBConnectionString` in `appsettings.json` (`Server=(local)\SQLEXPRESS`), registered in `Program.cs` with `AddDbContext`.

The entity classes in `Models/` match the tables (the same result as `Scaffold-DbContext`).
To regenerate them yourself: `Scaffold-DbContext "Name=ConnectionStrings:SchoolDBConnectionString" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Force`.
Exercise 3 (GitHub): both projects are in this repository.
