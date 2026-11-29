# Lab 5 – ASP.NET MVC (.NET Framework), Database First

Run `Database/Lab5.sql` (creates **StudentsDB** and **SchoolMvcDB**).

* `StudentsApp` – section 1: `StudentsController` + views (list / create / edit / details / delete) on `tblStudents`.
* `ASPNETWebAppMVCStudentApp` – Exercise 2–4:
  * CRUD for Departments, Instructors, Courses, Students, Enrollments (menu in `_Layout.cshtml`, dropdowns for foreign keys, search box).
  * **Exercise 3 (challenge):** `tblUser` table, `AccountController` login page is the first screen (global `LoginRequiredAttribute`),
    passwords stored as SHA-256 hashes, wrong login shows an error and asks to re-enter. Demo: `admin / admin123`.
  * **Exercise 4:** `ReportController` – choose a course → **Print Preview** (HTML, printable) or **Export to PDF** with the RDLC report
    `Reports/StudentReport.rdlc` (NuGet `Microsoft.ReportingServices.ReportViewerControl.WebForms`).
* Exercise 1 (GitHub): the project is versioned in this repository.

The school database is named `SchoolMvcDB` so it does not overwrite the different `SchoolDB` schema from Lab 2.
