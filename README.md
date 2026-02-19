## Contract Monthly Claim System (CMCS)

**Project Overview**
CMCS is an enterprise web application automating the claims workflow for contractor lecturers. It digitizes approvals, integrates reporting, and ensures accurate, timely payments.

**Problem & Solution**

* **Problem:** Manual claims were inefficient, error-prone, and lacked transparency, causing delays and administrative bottlenecks.
* **Solution:** A full-stack web app providing role-specific dashboards and automated approval processes, streamlining claim management.

**Key Features / Functionalities**

* Multi-tier ASP.NET Core MVC app with EF Core and Windows Workflow Foundation
* Role-Based Access Control for lecturers, coordinators, managers, and HR
* SQL Server Reporting Services (SSRS) for invoices and automated reports
* SMTP integration for notifications
* RESTful Web API with dynamic client interactions via jQuery/AJAX
* Secure file uploads (PDF, DOCX, XLSX) and real-time status tracking
* Comprehensive unit tests and multi-layer error handling

**Tech Stack**
ASP.NET Core MVC, Entity Framework Core, SQL Server, SSRS, Web API, jQuery

**Screenshots / Demo**
- Watch a demo of the app here: [YouTube Video](https://youtu.be/Bmcx4-nGoCY)

**Setup Instructions**

1. Clone the repo: `git clone https://github.com/SandeepHarii/Contract-Monthly-Claim-System`
2. Open in Visual Studio
3. Update database connection string to your SQL Server
4. Run `Update-Database` and start the application
