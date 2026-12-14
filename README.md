# ELOMS — Employee Leave and Overtime Management System

ASP.NET Core MVC (.NET 10) web application for filing and approving leave, overtime and undertime
requests. Final Project — ASP.NET MVC Web Application (BSIT, University of Cebu – Banilad).

**Authors (group Pawerranger):**

| Name | Role |
|---|---|
| Denmark T. Arenas | Technical Writer, Frontend Developer |
| Lifford E. Lawas | Backend Developer, Frontend Developer |
| Russle Jude S. Navarro | Database Administrator, Backend Developer |
| Anthony John Plaza | Project Manager, QA |

## 1. Requirements

| Tool | Version |
|---|---|
| .NET SDK | 10.0 (`dotnet --list-sdks`) |
| MySQL Server | 8.0.16 or later (XAMPP/MySQL Workbench is fine) |
| Visual Studio 2022 (optional) | open `ELOMS.sln` |
| A browser | any modern browser |

Packages (restored automatically): EF Core 9.0.x (+ EF Core Design for migrations) and
Pomelo.EntityFrameworkCore.MySql 9.0.0.

## 2. Database setup

1. Open MySQL Workbench and connect to your local server.
2. Run `database/01_create_database.sql` (creates the `eloms_db` database, 9 tables, keys and indexes).
3. Run `database/02_seed_data.sql` (4 departments, 12 employees, 13 accounts, 5 leave types, balances,
   and Pending/Approved/Rejected/Cancelled requests of every type).

To reset the demo data, run both scripts again (script 01 drops and recreates the database).

**Alternative: EF Core migrations.** The project also has an `InitialCreate` migration in
`ELOMS/Migrations/` that builds the same tables. On an empty database you can run it instead of
script 01, then run `02_seed_data.sql` for the demo data:

- Visual Studio: Tools → NuGet Package Manager → Package Manager Console, then `Update-Database`
- CLI: `dotnet ef database update --project ELOMS` (needs `dotnet tool install --global dotnet-ef --version 9.0.11`)

Do not run the migration on a database that script 01 already created (the tables already exist).

## 3. Connection string (user-secrets)

`appsettings.json` only has a default for XAMPP (`root`, empty password). If your MySQL user has a
password, store the connection string in **user-secrets** (never in appsettings.json):

```bash
cd ELOMS
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=eloms_db;User=root;Password=YOUR_PASSWORD;"
```

## 4. Run the app

```bash
dotnet build
dotnet run --project ELOMS --launch-profile https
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

### Creating an account (self-registration)

Visitors who are not signed in see the landing page at `/`. **Create account** (`/Account/Register`)
asks for name, work email, department, position, username and password. The new employee and its
login are saved **inactive** with the **Employee** role (nobody can register as Manager or Admin).
Until HR activates it, signing in shows "Your account is waiting for HR approval". To activate:
sign in as `admin`, open the dashboard card **Accounts awaiting activation** (or Employees, filter
Inactive), edit the employee and tick **Active**.

### Pages at a glance

- **Signed out:** landing page (`/`), Login/Register, About and Contact (what the system does,
  how a request moves, the team and contact details). About and Contact are linked only from the signed-out pages.
- **Signed in:** dashboard with leave balances, leave/overtime/undertime requests, Approvals
  (Manager/Admin), Request History, and for Admin: Employees, Departments and Leave Types.
- Request lists have a status filter and a search box (reason, employee name, leave type); the
  Admin also gets a department filter. Request History lists processed requests; choose
  **Pending** in its status filter to see requests that are still waiting.
- Deleting an employee who already has requests deactivates the record instead (the delete page
  says so and the button reads **Deactivate**).
- The sloth mascot appears on most pages; tap it for a reaction (`wwwroot/js/mascot.js`).

## 5. AI Request Assistant (optional bonus)

The app works fully without AI. To turn it on, store an Anthropic API key in user-secrets (or the
environment variable `Ai__ApiKey`):

```bash
cd ELOMS
dotnet user-secrets set "Ai:ApiKey" "YOUR_API_KEY"
```

- Leave/overtime/undertime forms: **Help me write the reason** turns short notes into a clear reason.
- Approvals page: **AI summary** summarizes the request with the remaining balance, requests filed this
  month and teammates on leave at the same time. The AI only advises; the manager decides.

The model is set in `appsettings.json` (`Ai:Model`). Without a key the buttons are disabled with a
friendly message.

## 6. Testing

UI tests (NUnit + Playwright, TESTQUA course style) are in the `ELOMS.UITests` project, next to
`ELOMS` in the same solution. They cover the Login page so far; Register comes next. See
[ELOMS.UITests/README.md](ELOMS.UITests/README.md) for how to run them in Visual Studio or VS Code.

## 7. Project structure

```
ELOMS.sln            solution (2 projects: ELOMS, ELOMS.UITests)
database/            SQL scripts (official database deliverable)
docs/                SRS, presentation outline
ELOMS/               the MVC project, same layout as the class sample:
  Controllers/       HomeController, EmployeeController, LeaveRequestController, ... (+ Extensions/)
  Data/              ApplicationDbContext.cs (+ Services/ with the business rules and AI assistant)
  Migrations/        EF Core migrations (InitialCreate)
  Models/            ErrorViewModel.cs, entity classes (+ Enums/, ViewModels/, Validation/)
  Views/             one folder per controller: AddEmployeeView, EditEmployeeView, DetailsEmployeeView,
                     DeleteEmployeeView, EmployeeListView, _EmployeeForm, ...; Shared/; _ViewImports; _ViewStart
  wwwroot/           css (site.css theme), approvals.js, leave-balance.js, auth.js, mascot.js,
                     img/mascot (sloth SVGs), Bootstrap/jQuery, Bootstrap Icons and the Manrope font
                     (served locally, no CDN needed)
  appsettings.json
  Program.cs
```

## 8. Known notes

- `dotnet build` shows warning **NU1902** for MySqlConnector 2.4.0, which Pomelo 9.0.0 brings in.
  Fixing it means adding a direct reference to a newer MySqlConnector, a new package that needs the
  team's approval first (CLAUDE.md §9).
- The team names and roles on About and Contact come from `ELOMS/Models/ViewModels/ProjectTeam.cs`.
  The Contact page email and phone are placeholders: edit `ELOMS/Views/Home/Contact.cshtml`.
- A leave that crosses New Year (for example Dec 30 to Jan 2) is charged to the balance of the
  start year.
- Sick leave may be filed more than 30 days late. The rule looks for a leave type named exactly
  "Sick", so keep that name if you rename leave types.
- Leave types marked "Requires attachment" only show a reminder to hand in the document to HR;
  the app does not store uploaded files.
