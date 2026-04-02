# localpms # Hotel Property Management System - ASP.NET Core

A web-based Property Management System (PMS) built with ASP.NET Core for handling hotel and property operations such as reservations, room management, front desk workflows, housekeeping, user roles, reporting, and configuration management.

## Overview

This project is designed to support day-to-day hotel/property operations through a centralized platform. It includes both web modules and API-based services to manage operational workflows efficiently.

The solution is structured into multiple projects, including:

- **PMS** – main web application
- **APIs** – backend APIs for system operations and mobile/web integrations
- **Common** – shared components
- **DBconnection** – database access layer
- **LOCL.HIQ** – supporting module/service

## Key Features

- Reservation management
- Room and room type management
- Property and company setup
- Front desk operations
- Housekeeping workflows
- User, role, and rights management
- Rate card and pricing configuration
- Deposit and payment-related modules
- Ticketing and issue management
- Email template and email configuration
- Back-office and front-desk reports
- Mobile area support for login/member-related operations
- Document and file handling
- Logging and monitoring support

## Tech Stack

- **C#**
- **ASP.NET Core MVC**
- **ASP.NET Core Web API**
- **.NET Core 2.2**
- **Entity Framework Core**
- **SQL database integration**
- **NLog**
- **Swagger**
- **AWS S3 integration**

## Solution Structure

```text
hotel-property-management-system-dotnet/
│
├── PMS/             # Main web application
├── APIs/            # Backend APIs
├── Common/          # Shared/common logic
├── DBconnection/    # Database connectivity layer
├── LOCL.HIQ/        # Supporting service/module
└── SQT CORE.sln     # Solution file
