# ELOMS — Employee Leave and Overtime Management System

ASP.NET Core MVC (.NET 10) web application for filing and approving leave, overtime and undertime
requests. Final Project — ASP.NET MVC Web Application (BSIT, University of Cebu – Banilad), also used
for TESTQUA (Software Testing).

## 1. Requirements

| Tool | Version |
|---|---|
| .NET SDK | 10.0 (`dotnet --list-sdks`) |
| MySQL Server | 8.0.16 or later (XAMPP/MySQL Workbench is fine) |
| PowerShell 7 (`pwsh`) | only to install the Playwright browsers for UI tests |
| A browser | any modern browser |

Packages (restored automatically): EF Core 9.0.x + Pomelo.EntityFrameworkCore.MySql 9.0.0, NUnit 4.3.2,
Microsoft.Playwright.NUnit.

## 2. Database setup

1. Open MySQL Workbench and connect to your local server.
2. Run `database/01_create_database.sql` (creates the `eloms_db` database, 9 tables, keys and indexes).
3. Run `database/02_seed_data.sql` (4 departments, 12 employees, 13 accounts, 5 leave types, balances,
   and Pending/Approved/Rejected/Cancelled requests of every type).

To reset the demo data, run both scripts again (script 01 drops and recreates the database).

## 3. Connection string (user-secrets)

`appsettings.json` only has a default for XAMPP (`root`, empty password). If your MySQL user has a
password, store the connection string in **user-secrets** (never in appsettings.json):

```bash
cd src/ELOMS.Web
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=eloms_db;User=root;Password=YOUR_PASSWORD;"
```

## 4. Run the app

```bash
dotnet build
dotnet run --project src/ELOMS.Web --launch-profile https
```

Open https://localhost:7001. The first time, trust the development certificate with
`dotnet dev-certs https --trust`.

### Demo accounts (demo only)

All seeded accounts use the password **`Demo@1234`**.

| Username | Role | Notes |
|---|---|---|
| `admin` | Admin (HR) | Manage employees, departments, leave types, balances; approve anything |
| `manager.it` | Manager | Ramon Dela Cruz, IT department; approves IT requests |
| `manager.hr`, `manager.fin` | Manager | HR and Finance managers |
| `employee.juan` | Employee | Juan Dela Pena, IT department |
| `employee.maria`, `employee.pedro`, `employee.ana`, ... | Employee | other seeded employees |
| `employee.inactive` | Employee | inactive account (login is refused) |

## 5. AI Request Assistant (optional bonus)

The app works fully without AI. To turn it on, store an Anthropic API key in user-secrets (or the
environment variable `Ai__ApiKey`):

```bash
cd src/ELOMS.Web
dotnet user-secrets set "Ai:ApiKey" "YOUR_API_KEY"
```

- Leave/overtime/undertime forms: **Help me write the reason** turns short notes into a clear reason.
- Approvals page: **AI summary** summarizes the request with the remaining balance, requests filed this
  month and teammates on leave at the same time. The AI only advises; the manager decides.

The model is set in `appsettings.json` (`Ai:Model`). Without a key the buttons are disabled with a
friendly message.

## 6. Tests

### Unit tests (no browser, no database)

```bash
dotnet test tests/ELOMS.UnitTests
```

### UI tests (Playwright)

1. Run both SQL scripts (fresh seed) and start the app: `dotnet run --project src/ELOMS.Web --launch-profile https`
2. In a second terminal:

```bash
dotnet build tests/ELOMS.UITests
pwsh tests/ELOMS.UITests/bin/Debug/net10.0/playwright.ps1 install   # first time only
dotnet test tests/ELOMS.UITests --settings tests/ELOMS.UITests/ELOMS.UITests.runsettings
dotnet test tests/ELOMS.UITests --filter "Category=smoke"
```

Change the URL with the `BASE_URL` environment variable (default `https://localhost:7001`).
To watch the browser, set `<Headless>false</Headless>` in `ELOMS.UITests.runsettings`.
Screenshots of failed tests are saved in `tests/ELOMS.UITests/bin/Debug/net10.0/screenshots/`.

Test documentation: `docs/testing/TestPlan.md` and `docs/testing/TestCases.md` (with execution log).

## 7. Project structure

```
database/            SQL scripts (official database deliverable)
docs/                SRS, test plan, test cases
src/ELOMS.Web/       MVC app: Controllers, Models (entities), ViewModels, Data (AppDbContext),
                     Services (business rules + AI), Views, wwwroot (css, approvals.js, leave-balance.js)
tests/ELOMS.UnitTests/  NUnit tests for services and validation attributes
tests/ELOMS.UITests/    Playwright tests: Pages / Tests / TestData / Utils (TESTQUA structure)
```

## 8. Known notes

- `dotnet build` shows warning **NU1902** for MySqlConnector 2.4.0, which Pomelo 9.0.0 brings in.
  Fixing it means adding a direct reference to a newer MySqlConnector, a new package that needs the
  team's approval first (CLAUDE.md §9).
- Bootstrap Icons load from the jsDelivr CDN, so icons need internet access.
- The team names on About/Contact are placeholders: edit `src/ELOMS.Web/ViewModels/ProjectTeam.cs`
  and `TestConfig.TeamMembers` in the UI tests together.
