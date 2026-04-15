# ProjectDash

An ASP.NET Core 8 MVC dashboard for tracking construction-project HSSE metrics. Projects, monthly records (man-hours, observations, incidents), and a Chart.js/DevExtreme dashboard with summary cards and drill-downs.

---

## Tech Stack

![.NET 8](https://img.shields.io/badge/.NET_8-512BD4?style=flat&logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core_MVC-512BD4?style=flat&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core_8-512BD4?style=flat&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat&logo=microsoftsqlserver&logoColor=white)
![Identity](https://img.shields.io/badge/ASP.NET_Identity-512BD4?style=flat&logo=dotnet&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap_5-7952B3?style=flat&logo=bootstrap&logoColor=white)
![Chart.js](https://img.shields.io/badge/Chart.js_4-FF6384?style=flat&logo=chartdotjs&logoColor=white)
![DevExtreme](https://img.shields.io/badge/DevExtreme_24.1-FF7200?style=flat&logo=devexpress&logoColor=white)
![jQuery](https://img.shields.io/badge/jQuery-0769AD?style=flat&logo=jquery&logoColor=white)

Front-end libraries (Bootstrap, Bootstrap Icons, jQuery, Chart.js, DevExtreme) are loaded via CDN — no npm build step required.

---

## Features

### Authentication
- ASP.NET Core Identity with cookie auth
- Login page at `/Account/Login`
- All controllers are `[Authorize]`, with the landing page redirecting to the dashboard
- Seeded admin: `admin@projectdash.local` / `Admin#12345`

### Dashboard (`/Dashboard`)
- **4 summary cards**: Total Projects, Total Man Hours, Total Incidents, **Incident Rate** (`(incidents × 200,000) / man-hours` — OSHA-style)
- **Bar chart**: incidents grouped by project
- **Line chart**: total man-hours trend over the last 12 months
- **Doughnut chart**: incident breakdown (Near Miss / First Aid / Lost-Time Injury)
- Data is fetched via `GET /Dashboard/ChartData` returning JSON, and rendered client-side by Chart.js

### Projects (`/Projects`)
- DevExtreme DataGrid with sorting, filtering, paging, multi-column search
- Popup edit form; all columns validated
- Full CRUD through `/Projects/List|Create|Update|Delete`

### Monthly Records (`/MonthlyRecords`)
- DevExtreme DataGrid **grouped by project** with group-level summaries and grand totals
- **Inline row editing** for fast data entry
- Filter bar: project dropdown + from/to date pickers
- Soft delete (rows stay in the DB with `IsDeleted = true`, hidden by a global query filter)

### UI
- Fixed sidebar navigation (Bootstrap 5 + Bootstrap Icons)
- Responsive — on mobile the sidebar collapses into a horizontal top strip
- **Dark / light theme toggle** persists in `localStorage`, swaps Bootstrap theme *and* DevExtreme theme in sync

---

## Project Layout

```
ProjectDash/
├── ProjectDash.csproj
├── Program.cs
├── appsettings.json
├── Controllers/
│   ├── AccountController.cs       <- login / logout
│   ├── DashboardController.cs     <- index + ChartData JSON
│   ├── HomeController.cs          <- redirect → Dashboard, error page
│   ├── MonthlyRecordsController.cs
│   └── ProjectsController.cs
├── Data/
│   ├── ApplicationDbContext.cs
│   ├── DbSeeder.cs
│   └── Migrations/
├── Models/
│   ├── Entities/
│   │   ├── ApplicationUser.cs
│   │   ├── Project.cs
│   │   └── MonthlyRecord.cs
│   └── ViewModels/
│       ├── DashboardViewModel.cs
│       ├── LoginViewModel.cs
│       ├── MonthlyRecordViewModel.cs
│       └── ProjectViewModel.cs
├── Services/
│   ├── IDashboardService.cs       / DashboardService.cs
│   ├── IProjectService.cs         / ProjectService.cs
│   └── IMonthlyRecordService.cs   / MonthlyRecordService.cs
├── Views/
│   ├── Shared/_Layout.cshtml      <- sidebar, theme toggle, CDN references
│   ├── Shared/Error.cshtml
│   ├── Account/Login.cshtml
│   ├── Account/AccessDenied.cshtml
│   ├── Dashboard/Index.cshtml     <- cards + 3 Chart.js canvases
│   ├── Projects/Index.cshtml      <- DevExtreme grid
│   └── MonthlyRecords/Index.cshtml <- DevExtreme grouped grid with inline editing
└── wwwroot/
    ├── css/site.css               <- layout, stat cards, auth screen
    └── js/site.js                 <- theme toggle
```

---

## Entities

### Project
| Column      | Type           | Notes                 |
| ----------- | -------------- | --------------------- |
| Id          | int            | PK                    |
| Name        | nvarchar(200)  | required              |
| Code        | nvarchar(50)   | required, unique      |
| Region      | nvarchar(100)  | required              |
| IsActive    | bit            |                       |
| CreatedAt   | datetime2      | default `GETUTCDATE()`|

### MonthlyRecord
| Column           | Type           | Notes                          |
| ---------------- | -------------- | ------------------------------ |
| Id               | int            | PK                             |
| ProjectId        | int            | FK → Projects, cascade         |
| RecordDate       | datetime2      | typically the 1st of the month |
| ManHours         | decimal(18,2)  |                                |
| Incidents        | int            |                                |
| Observations     | int            |                                |
| NearMisses       | int            |                                |
| FirstAid         | int            |                                |
| LostTimeInjuries | int            |                                |
| IsDeleted        | bit            | soft-delete flag               |

### ApplicationUser — extends `IdentityUser`
| Column    | Type           |
| --------- | -------------- |
| FullName  | nvarchar(150)  |
| CreatedAt | datetime2      |

---

## Running Locally

### Prerequisites
- .NET 8 SDK (.NET 9 SDK can target `net8.0` as well)
- SQL Server (LocalDB, Express, or full)
- `dotnet-ef` CLI: `dotnet tool install --global dotnet-ef`

### 1. Clone

```bash
git clone https://github.com/helalyelie/ProjectDash.git
cd ProjectDash
```

### 2. Connection string

`appsettings.json` → `ConnectionStrings:DefaultConnection` — defaults to `.\SQLEXPRESS`:

| Setup              | Value                              |
| ------------------ | ---------------------------------- |
| SQL Server Express | `.\SQLEXPRESS`                     |
| LocalDB            | `(localdb)\MSSQLLocalDB`           |
| Default instance   | `.` or `localhost`                 |
| Named instance     | `.\MyInstance`                     |

### 3. Apply migrations

```bash
dotnet ef database update
```

### 4. Run

```bash
dotnet run
```

On first startup `DbSeeder` creates:
- `Admin` role
- `admin@projectdash.local` / `Admin#12345`
- 5 projects across 3 regions (Western, Central, Eastern)
- 12 months of randomized-but-deterministic monthly records per project (seed = 42, so your dashboard numbers match the screenshots)

Browse to `https://localhost:<port>` — you'll be redirected to `/Account/Login`.

---

## API routes (used internally by the grids)

| Method | Route                          | Purpose                                     |
| ------ | ------------------------------ | ------------------------------------------- |
| GET    | `/Dashboard/ChartData`         | JSON: chart payloads for the 3 canvases     |
| GET    | `/Projects/List`               | JSON: all projects                          |
| POST   | `/Projects/Create`             | Create (JSON body, anti-forgery required)   |
| POST   | `/Projects/Update`             | Update (JSON body, anti-forgery required)   |
| POST   | `/Projects/Delete?id=...`      | Delete                                      |
| GET    | `/MonthlyRecords/List`         | JSON: records (query: `projectId`, `from`, `to`) |
| POST   | `/MonthlyRecords/Create`       | Create                                      |
| POST   | `/MonthlyRecords/Update`       | Update                                      |
| POST   | `/MonthlyRecords/Delete?id=...`| Soft delete                                 |

All `POST` endpoints require a valid ASP.NET antiforgery token, which the Razor views include automatically.

---

## Screenshots

> Add screenshots to `docs/screenshots/` and reference them here. Suggested captures:

- `docs/screenshots/login.png` — the gradient login screen
- `docs/screenshots/dashboard.png` — the four cards + three charts
- `docs/screenshots/projects.png` — DevExtreme grid with inline popup edit
- `docs/screenshots/monthly-records.png` — grouped grid with summaries
- `docs/screenshots/dark-mode.png` — any page with the dark theme enabled

```
![Dashboard](docs/screenshots/dashboard.png)
![Monthly records](docs/screenshots/monthly-records.png)
```

---

## License

Internal / private by default.
