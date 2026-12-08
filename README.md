# TaskFlow

[![CI](https://github.com/Ali-mohamed10/Project-Management-System/actions/workflows/ci.yml/badge.svg)](https://github.com/Ali-mohamed10/Project-Management-System/actions/workflows/ci.yml)

A full-stack task and project management system built with **ASP.NET Core 8** and **SQL Server**, structured with Clean Architecture.

## Live Demo

[Open the hosted study copy](http://ali-taskflow.runasp.net/)

The hosted site identifies itself as a study copy and credits the original TaskFlow to salmantawfeeq. This attribution should be retained.

## Features

- Projects, tasks, checklists, labels, categories and comments
- Teams, departments and role-based access (ASP.NET Core Identity)
- File attachments and in-app notifications
- Dashboard with progress overview
- Reports exportable to Excel (ClosedXML) and PDF (QuestPDF)
- Activity, system and email logging (Serilog)
- Admin area for users, categories, settings and logs

## Screenshots

![Admin panel](docs/screenshots/admin-panel.jpg)

![Project details](docs/screenshots/project-details.jpg)

## Architecture

```
src/
  TaskFlow.Domain          Entities, enums, business exceptions
  TaskFlow.Application     DTOs, service interfaces, validators, mappings
  TaskFlow.Infrastructure  EF Core, repositories, file storage, DI setup
  TaskFlow.Web             MVC controllers and views
tests/
  TaskFlow.UnitTests       xUnit, Moq, FluentAssertions
  TaskFlow.IntegrationTests
database/                  SQL script to create the database
docs/                      ER diagram
```

## Tech Stack

C#, ASP.NET Core MVC, Entity Framework Core 8, SQL Server, ASP.NET Core Identity, AutoMapper, FluentValidation, Serilog, xUnit.

## Getting Started

Prerequisites: .NET 8 SDK and SQL Server (the default configuration uses SQL Server LocalDB, which ships with Visual Studio).

```bash
git clone https://github.com/Ali-mohamed10/Project-Management-System.git
cd Project-Management-System
dotnet restore
dotnet build
dotnet test
dotnet run --project src/TaskFlow.Web
```

The connection string lives in `src/TaskFlow.Web/appsettings.json` (`DefaultConnection`). The database is created and seeded on first start; `database/01_CreateDatabase.sql` is an alternative script for creating the schema manually.

### Demo accounts

The seeder creates a set of demo users so every role can be explored straight away. All of them share the password `Demo@12345` (local/demo use only).

| Role | Email |
| --- | --- |
| Admin | `admin@taskflow.demo` |
| Manager | `manager1@taskflow.demo` |
| Employee | `employee1@taskflow.demo` |

The data model is documented in the [ER diagram](docs/ER-Diagram.md).

Build and test commands are configured in GitHub Actions. Email delivery is simulated through database logs; do not deploy demo accounts or expose this application publicly without a production security review.

## Author

**Ali Mohamed** - .NET Developer
[LinkedIn](https://www.linkedin.com/in/ali-mohamed-10ali) | [Portfolio](https://ali-dev400.vercel.app/)


## Upgrade notes: private attachments

Before deploying this version, back up the database and existing uploads. Stop the application and copy only the `projects` and `tasks` subdirectories from `src/TaskFlow.Web/wwwroot/uploads/` into `src/TaskFlow.Web/App_Data/uploads/`, preserving filenames. Leave public avatars in `wwwroot/uploads/avatars/`. Verify authorized downloads before removing the old copies. Existing database attachment paths do not need to change. Keep App_Data on persistent storage and outside the public web root.

Demo accounts are seeded only in Development. Existing demo accounts are not removed automatically; review and disable them before production deployment. Provision a production administrator securely.

Run `dotnet build` and `dotnet test` before deploying. Unit tests do not replace end-to-end authorization testing.

Account confirmation and password recovery links are displayed only in Development. Production requires a real email delivery integration before self-service registration and password recovery can be used.
