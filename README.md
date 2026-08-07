# FactoryMS API

REST API for a steel coil Heat Treatment plant. Manages coil orders, furnaces,
employees and client companies, with automatic furnace scheduling and monthly
payroll calculation.

**Live app:** https://factoy-ms-frontend.vercel.app
**Frontend:** https://github.com/ruchit2106/FactoyMS-Frontend

## Setup

```bash
dotnet restore
dotnet ef database update --project FactoryMS.Infrastructure --startup-project FactoryMS.API
dotnet run --project FactoryMS.API
```

Set secrets with user-secrets rather than committing them:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "your_connection_string"
dotnet user-secrets set "Jwt:Key" "your_signing_key"
```

Swagger is available at `/swagger` in development.

## Requirements

- .NET 9 SDK
- SQL Server (LocalDB, Express or full)

## Architecture

Clean Architecture, four projects, dependencies pointing inwards:

```
FactoryMS.API             controllers, startup, auth
FactoryMS.Application     services, DTOs, validators, mapping
FactoryMS.Infrastructure  repositories, DbContext, migrations
FactoryMS.Domain          entities and enums, no dependencies
```

Auth is JWT bearer with an 8-hour expiry and BCrypt password hashing, behind a
single owner-only policy. Enums are stored and serialised as strings.

## Endpoints

All routes require auth except login.

| Route | Methods |
|---|---|
| `/api/auth/login` | POST — no auth |
| `/api/company/{id?}` | GET, POST, PUT, DELETE |
| `/api/employee/{id?}` | GET, POST, PUT, DELETE |
| `/api/employee/{id}/payroll` | PATCH |
| `/api/furnace/{id?}` | GET, POST, DELETE |
| `/api/furnace/available` | GET |
| `/api/furnace/{id}/status` | PATCH |
| `/api/coilorder/{id?}` | GET, POST, PUT, DELETE |
| `/api/coilorder/{id}/status` | PATCH |
| `/api/dashboard` | GET |
| `/api/schedule` | GET |

## Business rules

**Order lifecycle** — `Received → InProcess → Dispatched`.
Moving to `InProcess` requires an available furnace and marks it `InUse`.
Moving to `Dispatched` releases the furnace back to `Available`.

**Scheduling** — pending orders sorted by expected dispatch date, available
furnaces sorted by when they free up, matched one to one. Orders within two days
of their deadline are flagged urgent.

**Payroll** — on a 26-day working month:

```
DailyRate       = CurrentSalary / 26
AbsentDeduction = DailyRate * AbsentDays
OvertimePay     = OvertimeRatePerHour * OvertimeHours
MonthlyPayable  = CurrentSalary - AbsentDeduction + OvertimePay
```

**Delete constraints** — a company with coil orders cannot be deleted, an order
in process cannot be deleted, and a furnace in use cannot be deleted.

## Stack

.NET 9 · ASP.NET Core Web API · Entity Framework Core 9 · SQL Server · AutoMapper · FluentValidation · BCrypt.Net
