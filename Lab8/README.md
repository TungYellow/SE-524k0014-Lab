# Lab 8 – ASP.NET Core 8, Code First

Models are written first (`Models/Department.cs`, `Course.cs`, … with `required` properties) and the database is created from them.

1. Open `Lab8_ASPNetCore_CodeFirst.sln`, build.
2. Package Manager Console (choose the project in "Default project"):
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
   Do this for `SchoolAppCoreRazor` (database **SchoolCodeFirstRazorDB**) and `SchoolAppCoreMVC` (database **SchoolCodeFirstMvcDB**).
3. Press F5. On start-up `DbInitializer` applies the migrations and inserts sample data once
   (if you run before adding a migration it falls back to `EnsureCreated`).

* Exercise 1: `SchoolAppCoreRazor` – Razor Pages CRUD. Exercise 2: `SchoolAppCoreMVC` – MVC CRUD. Both include a report page.
* Exercise 3 (GitHub): both projects are in this repository.
* `Database/Lab8_reference.sql` is only the equivalent SQL of the migration, for the zip submission.
