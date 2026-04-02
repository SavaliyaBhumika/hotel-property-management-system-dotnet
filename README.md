# 🏨 Hotel Property Management System

A full-stack, modular **Property Management System (PMS)** built with **ASP.NET Core MVC** and **Web API**, designed to manage end-to-end hotel operations — from reservations and front desk workflows to housekeeping, reporting, and payment processing.

---

## 🚀 Features

| Module | Description |
|---|---|
| **Reservations** | Create, update, and cancel room bookings with availability tracking |
| **Room Management** | Manage room types, rates, and real-time room status |
| **Front Desk** | Check-in / check-out workflows, guest profile management |
| **Housekeeping** | Task assignment, room status updates, and workflow tracking |
| **Payments & Deposits** | Deposit handling and payment-related processing |
| **Reporting** | Back-office and front-desk operational reports |
| **User & Role Management** | Fine-grained user roles, rights, and access control |
| **Email Configuration** | Customizable email templates and notification setup |
| **Document Handling** | File upload and document management via AWS S3 |
| **Logging & Monitoring** | Application-level logging with NLog |
| **API Layer** | RESTful APIs for web and mobile integrations with Swagger docs |

---

## 🛠 Tech Stack

- **Language:** C#
- **Framework:** ASP.NET Core MVC · ASP.NET Core Web API · .NET Core 2.2
- **ORM:** Entity Framework Core
- **Database:** SQL Server
- **Storage:** AWS S3 (document/file handling)
- **Logging:** NLog
- **API Docs:** Swagger / OpenAPI
- **Architecture:** N-Tier (Web → API → Common → DB)

---

## 📁 Solution Structure

```
hotel-property-management-system-dotnet/
├── PMS/              # Main ASP.NET Core MVC web application
├── APIs/             # RESTful Web API layer
├── Common/           # Shared models, utilities, and helpers
├── DBconnection/     # Database access and connection layer
├── LOCL.HIQ/         # Supporting service module
├── DB-Scripts/       # SQL database scripts
└── PMS CORE.sln      # Visual Studio solution file
```

---

## ⚙️ Getting Started

### Prerequisites

- [.NET Core 2.2 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/2.2)
- SQL Server (local or remote)
- Visual Studio 2019+ or VS Code

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/SavaliyaBhumika/hotel-property-management-system-dotnet.git
   cd hotel-property-management-system-dotnet
   ```

2. **Set up the database**
   - Run the scripts in the `DB-Scripts/` folder against your SQL Server instance

3. **Configure connection strings**
   - Update `appsettings.json` in the `PMS` and `APIs` projects with your SQL Server connection string

4. **Configure AWS S3** *(optional — for file/document handling)*
   - Add your AWS credentials and bucket name in `appsettings.json`

5. **Run the solution**
   ```bash
   dotnet build "PMS CORE.sln"
   dotnet run --project PMS
   ```

6. **View API documentation**
   - Navigate to `https://localhost:{port}/swagger` to explore the REST API

---

## 🔐 Authentication & Security

- Token-based authentication for API endpoints
- Role-based access control (RBAC) for web modules
- Least privilege access enforcement across user types

---

## 📌 Key Design Decisions

- **Modular N-Tier architecture** separates concerns across Web, API, Business Logic, and Data layers — making each layer independently testable and maintainable
- **Shared `Common` library** eliminates code duplication across the web and API projects
- **AWS S3 integration** offloads file storage from the application server, improving scalability
- **NLog** provides structured logging for production monitoring and root cause analysis

---

## 👩‍💻 Author

**Bhumika Satasiya** — Senior Full Stack Engineer  
[LinkedIn](https://linkedin.com/in/bhumikasatasiya) · [GitHub](https://github.com/SavaliyaBhumika)
