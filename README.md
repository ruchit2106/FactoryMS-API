# FactoryMS API

REST API for a steel coil Heat Treatment plant. Manages coil orders, furnaces,
employees and client companies, with automatic furnace scheduling and monthly
payroll calculation.

**Live app:** https://factoy-ms-frontend.vercel.app
**Frontend:** https://github.com/ruchit2106/FactoyMS-Frontend

## Requirements

- .NET 9 SDK
- SQL Server (LocalDB, Express or full)

## Setup

Run these in PowerShell from the folder that contains this README.

**1. Settings.** Set your own values as environment variables. They override
`appsettings.json` for this window only, so nothing secret gets committed.

```powershell
$env:ConnectionStrings__Factory = "Data Source=localhost;Initial Catalog=FactoryDB;Integrated Security=True;Trust Server Certificate=True"
$env:JwtSettings__SecretKey = "<at least 32 random characters>"
$env:Owner__Email = "<the email you will sign in with>"
```

**2. Database.** Migration files are not in the repo, so create one the first time.

```powershell
dotnet tool install --global dotnet-ef --version "9.0.*"
dotnet ef migrations add Init --project FactoryMS.Infrastructure --startup-project FactoryMS.API
dotnet ef database update --project FactoryMS.Infrastructure --startup-project FactoryMS.API
```

**3. First user.** There is no sign-up, so add one row to `Users`. Make the
password hash with the BCrypt library that the build already downloaded:

```powershell
[Reflection.Assembly]::LoadFrom("$env:USERPROFILE\.nuget\packages\bcrypt.net-next\4.1.0\lib\net462\BCrypt.Net-Next.dll") | Out-Null
[BCrypt.Net.BCrypt]::HashPassword("<your password>")
```

```sql
INSERT INTO Users (Name, Email, PasswordHash, CreatedAt, UpdatedAt)
VALUES (N'Owner', N'<same email as Owner__Email>', N'<the hash>', SYSUTCDATETIME(), SYSUTCDATETIME());
```

**4. Run.**

```powershell
dotnet run --project FactoryMS.API --launch-profile http
```

The API listens on http://localhost:5069.

## Architecture

Clean Architecture, four projects, dependencies pointing inwards:

```
FactoryMS.API             controllers, startup, auth
FactoryMS.Application     services, DTOs, validators, mapping
FactoryMS.Infrastructure  repositories, DbContext
FactoryMS.Domain          entities and enums, no dependencies
```

Auth is JWT bearer with an 8-hour expiry and BCrypt password hashing, behind a
single owner-only policy: only the email set in `Owner:Email` has access. Enums
are stored in the database as integers and sent in JSON as strings.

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

**Order lifecycle** — `Received → InProcess → Processed → Dispatched`.
Moving to `InProcess` requires an available furnace and marks it `InUse`.
Moving to any other status releases the furnace back to `Available`. The API
does not enforce the order of the steps.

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
