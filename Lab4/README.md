# Lab 4 – 3-Tier architecture with ASP.NET Web Forms

Same **DAL** and **BLL** as Lab 3, presentation layer **WebUI** (ASP.NET Web Forms, .NET Framework 4.8):

* `Login.aspx` (Exercise 2) → `Default.aspx` main page with menu (Exercise 3, `Site.Master`).
* `CustomerWForm.aspx` (Exercise 1): Add / Get / Update / Delete + GridView (select a row to load it).
* `ProductWForm.aspx`, `SupplierWForm.aspx`: GridView edit/delete + DetailsView insert through `ObjectDataSource` → BLL.
* Homework: `School/Students|Courses|Instructors|Departments|Enrollments.aspx` – School Management System on 3 tiers.

Run `Database/Lab4.sql` (LabDB) and `../Lab2/Database/Lab2.sql` (SchoolDB), set **WebUI** as startup project, press F5 (IIS Express).
Login `admin / admin123` and choose the database (LabDB for exercises, SchoolDB for homework).
