# Lab 6 – ASP.NET MVC Report View

Run `Database/Lab6.sql` (table `Student` in LabDB), open `Lab6_ReportView.sln`, press F5 → `/Report/Index`.

* `ReportController.Index` – form with **From Date** / **To Date**.
* `ReportController.GenerateReport` – parameterised ADO.NET query (`BETWEEN @FromDate AND @ToDate`), validation (both dates, from ≤ to),
  shows `ReportView.cshtml` (table + count) with **Print** and **Export CSV** buttons.
* Connection string `MyRpt` in `Web.config`.
