# SE Lab 2 - Source Code Package
Student: Nguyen Tung Anh (Tung) - StudentID: 524K0014

## Folder structure

- `Database/CreateDatabase.sql`
  Run this first in SQL Server Management Studio. It creates:
  - `Lab2DB` (+ `tblUsers`) for Exercise 1
  - `SchoolDB` (+ `tblUsers`, `tblStudents`, `tblDepartments`, `tblInstructors`,
    `tblCourses`, `tblStudentCourses`, and the `GetCourses` stored procedure)
    for Exercise 2 and the Homework.

- `01_Exercise1_LoginApp/`
  Windows Forms project **LoginApp**. Simple login form reading the
  connection string via `ConfigurationManager` and checking the credentials
  against `tblUsers` in `Lab2DB`.

- `02_Exercise2_StudentCRUD/`
  Windows Forms project **StudentCRUDApp**. DataGridView + Add / Update /
  Delete / Refresh against `tblStudents` in `SchoolDB`.

- `03_Homework_StudentManagementApp/`
  Windows Forms project **StudentManagementApp**: `LoginForm` -> `MainForm`
  (MenuStrip) -> `StudentsForm` / `CoursesForm` / `InstructorsForm` /
  `DepartmentsForm` (each a CRUD grid) -> `StudentEnrollmentsForm`
  (sub-form: ComboBox of courses + DataGridView of enrollments for the
  selected course).

## Before running any project

1. Open `Database/CreateDatabase.sql` in SSMS and execute it against your
   SQL Server instance.
2. Open the solution (`.sln`) of the project you want to run in Visual
   Studio (2019+, .NET Framework 4.7.2 workload installed).
3. Edit `App.config` in the startup project and replace `YourServer` with
   your actual SQL Server instance name, e.g.:
   `data source=localhost\SQLEXPRESS;initial catalog=SchoolDB;integrated security=True;`
4. Press F5 to build and run.
   - Exercise 1 / Homework login: `user1` / `password1` or `user2` / `password2`.

## Note on a typo in the original lab sheet

The lab sheet's Exercise 1 names the database `Lab2DB` when creating it,
but the sample `App.config` snippet uses `initial catalog=LoginDB`. This
has been corrected consistently to `Lab2DB` in this submission (see the
report's Conclusion section for details), as instructed in the lab sheet's
own notes ("There may be a typo/mistake ... please correct it by yourself").
