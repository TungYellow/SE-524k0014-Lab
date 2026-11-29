# Lab 2 – ConnectionString, ADO.NET, CRUD

Run `Database/Lab2.sql` first (creates **Lab2DB** and **SchoolDB**). The connection strings are in each project's `App.config`
and are read with `ConfigurationManager.ConnectionStrings[...]`.

| Project | Exercise | What it does |
|---|---|---|
| `LoginApp` | Exercise 1 | Login form → checks `tblUsers` (Lab2DB) with a parameterised query. Shows the connection test on load. |
| `StudentCrudApp` | Exercise 2 | DataGridView + Add / Update / Delete / Refresh on `tblStudents`. Values come from the input boxes (the handout hard-coded them). |
| `StudentManagementApp` | Homework | Login → MainForm (MenuStrip: File, Students, Courses, Instructors, Departments) → CRUD forms + **Student Enrollments** sub-form (stored procedure `GetCourses`). |

Logins: Exercise 1 `user1 / password1`; homework `admin / admin123`.
Fixes vs. handout: enrollment Update/Delete use the full key (StudentID + CourseID) so only one row changes, and the student is chosen from a ComboBox instead of the hard-coded StudentID = 1.
