# Employee Management System (EMS PRO) - ASP.NET Core 8.0 MVC
A high-performance, decoupled Employee Management Portal architected using ASP.NET Core

MVC, Entity Framework Core, and Microsoft SQL Server. The system implements custom role-
based cookie authentication, server-side data virtualization (pagination)
server-side defensive data validation, and input sanitization pipelines.
## Architectural & Operational Features
- Clean Service Pattern Architecture: Zero direct database context (ApplicationDbContext)
operations are written inside the Controller layer. Business logic and tracking operations
are strictly contained inside dedicated Services.
- Custom Security Middleware: Built entirely without ASP.NET Identity to evaluate
fundamental cookie-based security configurations. Supports explicit Admin (Full
Operational CRUD) and User (Read-Only) permissions.
- Database-Level Data Virtualization: Uses highly efficient .Skip() and .Take() operations
translated down to native SQL server offset expressions, preventing memory saturation
under heavy workloads.
- Automated Data Sanitization: Automatically trims trailing/leading whitespaces and
normalizes case structures on string inputs before executing database storage commits.
## Step-by-Step System Setup Instructions
### Prerequisites
- Visual Studio 2022 (with .NET 8.0 SDK installed)
- Microsoft SQL Server LocalDB or SQL Server Express
### Step 1: Clone the Application Directory
git clone https://github.com/hyderxali/EmployeeManagementSystem
cd EmployeeManagementSystem
### Step 2: Connection String Configuration
Open appsettings.json and ensure the target SQL connection string points to your local
database engine:
"ConnectionStrings": {
"DefaultConnection": "Server=(localdb)
\mssqllocaldb;Database=SimpleEmployeeDB;Trusted_Connection=True;MultipleActiveResultSets=
true"
}
### Step 3: Scaffold the Database Relational Infrastructure
Open the Package Manager Console in Visual Studio and execute the target migration setup:
Update-Database
### Step 4: Run the Application Execution Environment
Press F5 or select the Run command inside Visual Studio to boot up the Kestrel web server.
The system will automatically direct you to the secure entry login panel.
