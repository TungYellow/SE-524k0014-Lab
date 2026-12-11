# Lab 6 – ASP.NET MVC (.NET Framework) and Report View

The Lab 6 handouts have two parts; both are here.

## Part 1 – ASP.NET MVC, Database First (`Part1_ASPNET_MVC/Lab6_Part1_ASPNET_MVC.sln`)
Run `Part1_ASPNET_MVC/Database/Lab6_Part1_MVC.sql` (creates **StudentsDB** and **SchoolMvcDB**).

* `StudentsApp` – `StudentsController` + views (list / create / edit / details / delete) on `tblStudents`.
* `ASPNETWebAppMVCStudentApp` – Exercise 2–4:
  * CRUD for Departments, Instructors, Courses, Students, Enrollments (menu in `_Layout.cshtml`, dropdowns for foreign keys, search box).
  * **Exercise 3 (challenge):** `tblUser` table; the `AccountController` login page is the first screen (global `LoginRequiredAttribute`);
    passwords stored as SHA-256 hashes; a wrong login shows an error and asks to re-enter. Demo: `admin / admin123`.
  * **Exercise 4:** `ReportController` – choose a course → **Print Preview** (HTML, printable) or **Export to PDF** with the RDLC report
    `Reports/StudentReport.rdlc` (NuGet `Microsoft.ReportingServices.ReportViewerControl.WebForms`).
* The school database is named `SchoolMvcDB` so it does not overwrite the different `SchoolDB` schema from Lab 2.

## Part 2 – Report View (`Part2_ReportView/Lab6_Part2_ReportView.sln`)
Run `Part2_ReportView/Database/Lab6_Part2_ReportView.sql` (table `Student` in LabDB), press F5 → `/Report/Index`.

* `ReportController.Index` – form with **From Date** / **To Date**.
* `ReportController.GenerateReport` – parameterised ADO.NET query (`BETWEEN @FromDate AND @ToDate`), validation (both dates, from ≤ to),
  shows `ReportView.cshtml` (table + count) with **Print** and **Export CSV** buttons. Connection string `MyRpt` in `Web.config`.
