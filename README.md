# SE Labs – Nguyễn Tùng Anh (524K0014)

Software Engineering Labs – FIT – Ton Duc Thang University (instructor: Ky-Trung Pham).
Every lab is a Visual Studio 2022 solution with its `.sql` script in `LabN/Database`.
In every app, the label / footer **"Developed by Nguyễn Tùng Anh"** is shown as the handouts require.

| Lab | Topic | Solution | Database |
|---|---|---|---|
| [Lab 1](Lab1) | Windows Forms controls – Exercises 1–20 (homework 11–20) | `Lab1_WinFormsControls.sln` | – |
| [Lab 2](Lab2) | ConnectionString + ADO.NET: Login, DataGridView CRUD, Student Management (homework) | `Lab2_ConnectionString.sln` | `Lab2.sql` (Lab2DB, SchoolDB) |
| [Lab 3](Lab3) | 3-Tier architecture (DAL/BLL/UI) with WinForms + Entity Framework 6 | `Exer1App.sln` | `Lab3.sql` (LabDB) + `Lab2.sql` (SchoolDB) |
| [Lab 4](Lab4) | 3-Tier architecture with ASP.NET Web Forms | `Lab4_WebForm3Tiers.sln` | `Lab4.sql` (LabDB) + `Lab2.sql` (SchoolDB) |
| [Lab 5](Lab5) | ASP.NET MVC (.NET Framework) – Database First, login, RDLC report | `Lab5_ASPNET_MVC.sln` | `Lab5.sql` (StudentsDB, SchoolMvcDB) |
| [Lab 6](Lab6) | ASP.NET MVC Report View – filter students by birth date | `Lab6_ReportView.sln` | `Lab6.sql` (LabDB) |
| [Lab 7](Lab7) | ASP.NET Core 8 – Database First (Razor Pages + MVC) + report form | `Lab7_ASPNetCore_DBFirst.sln` | `Lab7.sql` (SchoolCoreDB) |
| [Lab 8](Lab8) | ASP.NET Core 8 – Code First with EF Core migrations (Razor Pages + MVC) | `Lab8_ASPNetCore_CodeFirst.sln` | migrations (`Lab8_reference.sql`) |
| [Lab 9](Lab9) | Software testing – MSTest, xUnit, CSV data-driven tests, Selenium | `Lab9Testing.sln` | – |
| [Lab 10](Lab10) | Deployment – Docker, docker-compose, GitHub Actions CI/CD, cloud scripts | `Lab10Deployment.sln` | – |

Labs 9 and 10 were first published as separate repositories:
[se-lab9-testing](https://github.com/TungYellow/se-lab9-testing) · [se-lab10-deployment](https://github.com/TungYellow/se-lab10-deployment).

## Group assignments (team repositories)

| Assignment | Repository |
|---|---|
| Group Assignment 1 – Smart Ticketing System (Ticket Vendor Machine) | [PhamMinh-777/Ticket-Vending-Machine](https://github.com/PhamMinh-777/Ticket-Vending-Machine) (also linked in `GroupAssignments/`) |
| Group Assignment 2 – eCommerce (B2B Wholesale) | [NamDucDoan121106/B2bWholesale](https://github.com/NamDucDoan121106/B2bWholesale) (also linked in `GroupAssignments/`) |

## How to run (all labs)

1. Install **Visual Studio 2022** with the workloads *.NET desktop development* and *ASP.NET and web development*,
   plus **SQL Server Express** (or LocalDB) and **SSMS**.
2. Open the lab's `.sql` file in SSMS and press **Execute** (F5).
3. Change `Data Source` / `Server` in `App.config`, `Web.config` or `appsettings.json` if your SQL Server instance
   is not the default one (e.g. `.\SQLEXPRESS` or `(localdb)\MSSQLLocalDB`).
4. Open the `.sln`, let Visual Studio restore the NuGet packages, set the startup project and press **F5**.

Demo logins: Lab 2 `user1 / password1` (Exercise 1) and `admin / admin123` (homework);
Lab 3–4 `admin / admin123`; Lab 5 `admin / admin123`.
