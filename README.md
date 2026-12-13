# Employee Leave Management System

An enterprise-oriented Employee Leave Management System built with **ASP.NET Core 8 MVC, Web API, Entity Framework Core, and SQL Server**.

The system helps organizations manage employees, leave requests, approval workflows, reporting, and salary deductions through a centralized web application.

## Key Features

### 1. Authentication & Security
- User registration and login.
- JWT-based authentication.
- Role-based authorization.
- Forgot password functionality.
- Secure password reset links with 30-minute expiry.
- Password hashing support using BCrypt.
- Token validation.
- Email service integration.

### 2. User Management
- Employee registration and management.
- Admin, Manager, and Employee roles.
- Manager-employee hierarchy.
- Default leave allocation.
- Employee salary configuration.
- Self-referencing employee-manager relationship.

### 3. Dashboard & Analytics
- Role-based dashboards.
- Total employee statistics.
- Pending normal leave requests.
- Pending extra leave requests.
- Monthly approved and rejected leave statistics.
- Leave trend visualization.
- Leave distribution charts.
- Live dashboard data through REST APIs.

### 4. Leave Management
- Normal leave requests.
- Extra leave requests.
- Manager approval and rejection workflow.
- Leave status tracking.
- Employee-specific leave information.
- Search and date filtering.

### 5. Payroll & Salary Management
- Employee base salary configuration.
- Automated salary deduction for approved extra leaves.
- Real-time salary updates.
- Financial tracking through backend business logic.

When an eligible extra leave is approved, the system executes its configured salary deduction logic and updates the employee's current salary.

### 6. Reporting System
- PDF report generation using RDLC.
- Excel report generation.
- Filtered reports.
- Role-based report access.
- Employee leave reporting.

### 7. Search, Filtering & Pagination
- Search employees by name.
- Search by email.
- Date range filtering.
- Manager-based employee filtering.
- Server-side pagination.
- Optimized SQL queries.

### 8. Email Integration
- Gmail SMTP integration.
- Password reset emails.
- HTML email templates.
- Reusable email service.

### 9. Modern User Interface
- Responsive dashboard.
- Collapsible sidebar navigation.
- Bootstrap 5 and Tailwind CSS.
- Loading indicators.
- Client-side and server-side validation.
- Success and error notifications.
- Chart.js visualizations.

## Technology Stack

| Category | Technologies |
|---|---|
| Backend | ASP.NET Core 8, C# 12 |
| Architecture | MVC, REST API, DTOs, Service Layer |
| ORM | Entity Framework Core 8 |
| Database | Microsoft SQL Server |
| Authentication | JWT |
| Security | BCrypt.Net-Next |
| Email | MailKit, Gmail SMTP |
| Frontend | HTML5, CSS3, JavaScript |
| UI Frameworks | Bootstrap 5, Tailwind CSS |
| Charts | Chart.js |
| Reporting | RDLC, ReportViewer |
| Excel | ClosedXML / Excel-related libraries |
| Tools | Visual Studio 2022, SQL Server Management Studio |

## Architecture Overview

The application follows a layered ASP.NET Core MVC structure.

```text
LeaveManagementSystem/
│
├── Controllers/
├── Models/
├── Views/
├── Services/
├── Settings/
├── Migrations/
├── Reports/
├── Properties/
├── wwwroot/
│
├── Program.cs
├── appsettings.json
└── LeaveManagementSystem.csproj
```

### User Roles

| Role | Responsibilities |
|---|---|
| Admin | Manage and monitor the system |
| Manager | Review and manage assigned employee leave requests |
| Employee | Submit and track leave requests |

## Getting Started

### Prerequisites

Install the following:

- Visual Studio 2022
- .NET 8 SDK
- Microsoft SQL Server
- SQL Server Management Studio
- Git

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/M-Taha-Dev11/Employee-Leave-Management-System.git
```

**2. Open the solution**

Open `LeaveManagementSystem.slnx` in Visual Studio 2022.

**3. Configure the database**

Update your local database connection string in your development configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_LOCAL_CONNECTION_STRING"
  }
}
```

**4. Configure application secrets**

Configure your JWT signing key and SMTP credentials using local configuration or .NET User Secrets.

Never commit actual passwords, API keys, JWT secrets, or SMTP credentials.

**5. Apply database migrations**

If using the existing EF Core migrations:

```bash
dotnet ef database update
```

**6. Restore dependencies**

```bash
dotnet restore
```

**7. Run the application**

```bash
dotnet run
```

Open the local URL displayed in the terminal.

## Security Notes

- Never expose database credentials.
- Never commit Gmail App Passwords.
- Keep JWT signing keys private.
- Use secure password hashing.
- Restrict access to sensitive employee and salary information.

## Future Enhancements

- Email verification.
- Advanced payroll management.
- Audit logs and activity tracking.
- Enhanced reporting and analytics.
- Additional HR management modules.

## Project Purpose

This project demonstrates practical implementation of ASP.NET Core MVC, REST APIs, SQL Server database management, JWT authentication, role-based authorization, reporting, and business logic in an employee management application.

---

**Developed by:** Muhammad Taaha

**Project:** Employee Leave Management System

**Framework:** ASP.NET Core 8
