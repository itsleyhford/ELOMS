# CLAUDE.md — Employee Leave and Overtime Management System (ELOMS)

Read this file fully before doing any work in this folder. It defines what we are building,
how the solution is organized, and the rules for code, database, and testing.

---

## 1. Project context

- **System:** Employee Leave and Overtime Management System (assigned by our instructor).
- **Course:** Final Project — ASP.NET MVC Web Application (BSIT, University of Cebu – Banilad).
- **Also graded in:** TESTQUA (Software Testing). The test projects must follow the structure
  taught in TESTQUA: Pages / Tests / Utils, BasePage, BaseTest, shared TestConfig,
  NUnit attributes, assertions, and data-driven tests.
- **Description:** A system for managing employee leave applications, overtime requests, and
  undertime requests, letting authorized personnel review and process them.

### Required features
1. **Employee Management** — employee profiles, departments, employment information (CRUD).
2. **Leave Management** — submit leave applications (leave type, start/end date, reason) and
   track remaining leave balances.
3. **Overtime Management** — submit overtime requests (date, duration in hours, reason).
4. **Undertime Management** — submit undertime requests (date, requested time out, reason).
5. **Request Approval** — managers/HR approve or reject leave, overtime, undertime requests.
6. **Request Tracking** — statuses Pending / Approved / Rejected (plus Cancelled), and a history
   of processed requests.

### Required pages
- **Login page** (authentication)
- **Data management pages** (create, view, edit, delete records)
- **About / Contact page** (details about the application and the authors)

### Extras (bonus points — implement after the core works)
- **AJAX** on at least one page (see §6).
- **Bootstrap 5** styling with a consistent, professional look.
- **AI integration** (see §7).

---

## 2. Tech stack (do not change without asking)

| Layer | Choice |
|---|---|
| Framework | ASP.NET Core MVC, target `net10.0` (change only if our instructor names another version) |
| ORM | Entity Framework Core **9.0.x** + `Pomelo.EntityFrameworkCore.MySql` **9.0.0** |
| Database | MySQL 8 (local, e.g. XAMPP/MySQL Workbench) |
| Auth | Cookie authentication with our own `Users` table; passwords hashed with `PasswordHasher<User>` |
| UI | Razor views, Bootstrap 5, Bootstrap Icons, jQuery validation (unobtrusive) |
| Unit tests | NUnit 4.3.2, NUnit3TestAdapter, Microsoft.NET.Test.Sdk |
| UI tests | NUnit 4.3.2 + Microsoft.Playwright.NUnit |
| Assertions | NUnit `Assert.That(...)` constraint model (as taught in TESTQUA Module 2) |

**Version rule:** Pomelo 9.0.0 only supports EF Core 9.0.x. Keep ALL `Microsoft.EntityFrameworkCore.*`
packages on 9.0.x, even on net10.0. Never add an EF Core 10 package next to Pomelo 9 and never
silence NU1608/NU1107 warnings.

---

## 3. Solution structure (create exactly this)

```
ELOMS/
├── ELOMS.sln
├── CLAUDE.md
├── README.md                         # setup & run instructions (deliverable)
├── .gitignore                        # include bin/, obj/, *.user, appsettings.Development.json, playwright traces
├── database/
│   ├── 01_create_database.sql        # CREATE DATABASE + all tables, PKs, FKs, indexes
│   └── 02_seed_data.sql              # sample data for typical use cases
├── docs/
│   ├── SRS.md                        # Software Requirements Specification draft
│   └── testing/
│       ├── TestPlan.md               # scope, approach, tools, environment
│       └── TestCases.md              # every test case + every execution record
├── src/
│   └── ELOMS.Web/
│       ├── ELOMS.Web.csproj
│       ├── Program.cs
│       ├── appsettings.json          # NO real passwords or API keys here
│       ├── Controllers/
│       │   ├── AccountController.cs        # Login, Logout, AccessDenied
│       │   ├── HomeController.cs           # Dashboard, About, Contact
│       │   ├── DepartmentsController.cs
│       │   ├── EmployeesController.cs
│       │   ├── LeaveTypesController.cs
│       │   ├── LeaveRequestsController.cs
│       │   ├── OvertimeRequestsController.cs
│       │   ├── UndertimeRequestsController.cs
│       │   ├── ApprovalsController.cs      # manager/HR queue, approve/reject (AJAX endpoints)
│       │   └── RequestHistoryController.cs # tracking & history
│       ├── Models/                   # entity classes = database tables
│       │   ├── Department.cs, Employee.cs, User.cs, LeaveType.cs, LeaveBalance.cs,
│       │   ├── LeaveRequest.cs, OvertimeRequest.cs, UndertimeRequest.cs, RequestLog.cs
│       │   └── Enums/ (RequestStatus.cs, UserRole.cs, RequestKind.cs)
│       ├── ViewModels/               # form/page models (LoginViewModel, LeaveRequestFormViewModel, ...)
│       ├── Data/
│       │   └── AppDbContext.cs
│       ├── Services/                 # business rules — NO database-free logic inside controllers
│       │   ├── LeaveDayCalculator.cs        # counts working days between two dates
│       │   ├── LeaveBalanceService.cs       # remaining balance, deduct on approval
│       │   ├── RequestValidationService.cs  # overlap, duration limits, own-request rules
│       │   ├── ApprovalService.cs           # approve/reject + write RequestLog
│       │   └── Ai/ (IAiAssistant.cs, AiAssistant.cs)
│       ├── Views/                    # one folder per controller + Shared/_Layout.cshtml
│       └── wwwroot/ (css/site.css, js/approvals.js, js/leave-balance.js)
└── tests/
    ├── ELOMS.UnitTests/              # fast tests, no browser, no MySQL
    │   ├── ELOMS.UnitTests.csproj    # <RootNamespace>ELOMS.UnitTests</RootNamespace>
    │   ├── Services/                 # LeaveDayCalculatorTests.cs, LeaveBalanceServiceTests.cs, ...
    │   ├── Validation/               # model validation-attribute tests
    │   └── TestData/                 # TestCaseSource classes for unit tests
    └── ELOMS.UITests/                # Playwright browser tests — TESTQUA structure
        ├── ELOMS.UITests.csproj      # <RootNamespace>ELOMS.UITests</RootNamespace>
        ├── ELOMS.UITests.runsettings # browser, headless, worker count
        ├── Pages/                    # page objects: locators + actions + reading page state
        │   ├── BasePage.cs           # abstract; holds IPage; shared GetCurrentUrl, screenshot, toast reading
        │   ├── LoginPage.cs
        │   ├── DashboardPage.cs
        │   ├── NavBar.cs             # component object for the top navigation
        │   ├── EmployeesPage.cs, EmployeeFormPage.cs
        │   ├── DepartmentsPage.cs
        │   ├── LeaveRequestPage.cs, OvertimeRequestPage.cs, UndertimeRequestPage.cs
        │   ├── ApprovalsPage.cs
        │   ├── RequestHistoryPage.cs
        │   └── AboutPage.cs, ContactPage.cs
        ├── Tests/                    # scenarios: inputs, steps, assertions
        │   ├── BaseTest.cs           # : PageTest; [SetUp] creates all page objects; login helpers
        │   ├── Auth/LoginTests.cs
        │   ├── Employees/EmployeeCrudTests.cs
        │   ├── Departments/DepartmentCrudTests.cs
        │   ├── Leave/LeaveRequestTests.cs
        │   ├── Overtime/OvertimeRequestTests.cs
        │   ├── Undertime/UndertimeRequestTests.cs
        │   ├── Approvals/ApprovalTests.cs
        │   ├── Tracking/RequestHistoryTests.cs
        │   └── General/AboutContactTests.cs
        ├── TestData/                 # TestCaseSource data classes (e.g. LoginTestData.cs)
        └── Utils/
            └── TestConfig.cs         # BaseUrl, test accounts, DefaultTimeout (static)
```

Namespaces must match folders, e.g. `ELOMS.Web.Controllers`, `ELOMS.UITests.Tests.Auth`,
`ELOMS.UITests.Pages`. Use file-scoped namespaces.

---

## 4. Database design (MySQL, at least 5 tables — we use 9)

Use snake_case table and column names in SQL; map them in `AppDbContext` (Fluent API or
`[Table]`/`[Column]`). Every table has an `INT AUTO_INCREMENT` primary key, `created_at`,
and `updated_at` where useful.

| Table | Key columns | Relationships |
|---|---|---|
| `departments` | id, name (unique), description | 1 → many employees |
| `employees` | id, employee_no (unique), first_name, last_name, email (unique), contact_no, position, employment_type (Regular/Probationary/Contractual), date_hired, department_id, manager_id (nullable), is_active | FK department_id → departments; FK manager_id → employees (self) |
| `users` | id, username (unique), password_hash, role (Admin/Manager/Employee), employee_id (unique, nullable for Admin), is_active, last_login_at | FK employee_id → employees |
| `leave_types` | id, name (Vacation, Sick, Emergency, Maternity/Paternity, Bereavement), default_days_per_year, is_paid, requires_attachment | 1 → many leave_requests, leave_balances |
| `leave_balances` | id, employee_id, leave_type_id, year, allocated_days, used_days | FK → employees, leave_types; UNIQUE(employee_id, leave_type_id, year) |
| `leave_requests` | id, employee_id, leave_type_id, start_date, end_date, total_days, reason, status, processed_by_user_id, processed_at, remarks | FK → employees, leave_types, users |
| `overtime_requests` | id, employee_id, ot_date, start_time, end_time, hours, reason, status, processed_by_user_id, processed_at, remarks | FK → employees, users |
| `undertime_requests` | id, employee_id, ut_date, requested_time_out, hours, reason, status, processed_by_user_id, processed_at, remarks | FK → employees, users |
| `request_logs` | id, request_kind (Leave/Overtime/Undertime), request_id, action (Submitted/Approved/Rejected/Cancelled/Edited), from_status, to_status, acted_by_user_id, remarks, acted_at | FK acted_by_user_id → users |

- Status is stored as `VARCHAR(20)` with a CHECK constraint (or ENUM) matching `RequestStatus`.
- Use `ON DELETE RESTRICT` for employees with requests; employees are deactivated (`is_active = 0`), not hard-deleted, once they have request history. Explain this in the delete confirmation page.
- **Seed data (02_seed_data.sql):** 4 departments, ~12 employees, 3 managers, 1 admin; 5 leave types; balances for the current year; a mix of Pending/Approved/Rejected requests for every request type, so every page has realistic data.
- **Seed accounts (also used by UI tests):** `admin` (Admin), `manager.it` (Manager, IT dept), `employee.juan` (Employee, IT dept). Store the demo password only in the seed script and README (hashed in the DB). These are demo accounts only.
- The SQL scripts must be runnable from scratch in MySQL Workbench, in order 01 → 02. Keep them in sync with the EF model. If we also use EF migrations, the SQL scripts remain the official deliverable.

---

## 5. Roles and business rules

| Role | Can do |
|---|---|
| Admin (HR) | Everything: employees, departments, leave types, balances, approve any request, view all history |
| Manager | Approve/reject requests of employees in **their department**; view their team's history; submit their own requests |
| Employee | Submit, view, edit, cancel **their own Pending** requests; view own balances and history |

Rules (implement in `Services/`, unit test every rule):
1. `end_date >= start_date`; dates cannot be in the past more than 30 days (allow late filing for sick leave only).
2. `total_days` = working days (Mon–Fri) between start and end, inclusive.
3. Leave cannot exceed remaining balance for that leave type and year.
4. No overlapping Pending/Approved leave for the same employee.
5. Overtime hours: 0.5 to 8.0 inclusive, in 0.5 steps; end time after start time.
6. Undertime hours: 0.5 to 4.0 inclusive.
7. Only **Pending** requests can be edited, cancelled, approved, or rejected.
8. A user cannot approve or reject their own request.
9. Rejection requires remarks; approval remarks are optional.
10. Approving a leave request deducts `used_days` in the **same database transaction** as the status change.
11. Every status change writes a `request_logs` row (this is the request history).

Use `[Authorize(Roles = "...")]` on controllers/actions, and also check ownership/department in
the action (do not trust hidden form fields).

---

## 6. MVC rules

**Models**
- One entity class per table, properties matching columns.
- Validation attributes on view models and entities: `[Required]`, `[StringLength]`, `[EmailAddress]`, `[Phone]`, `[Range]`, `[DataType]`, `[Display(Name = "...")]`. Add a custom `ValidationAttribute` where needed (e.g. `DateNotBefore`), plus `IValidatableObject` for cross-field rules (end date after start date).

**Views**
- Every form shows field errors with `asp-validation-for` and a summary with `asp-validation-summary`; client-side validation via `_ValidationScriptsPartial`.
- Index pages: table with search, filter by status/department, and pagination.
- Status badges: Pending = warning, Approved = success, Rejected = danger, Cancelled = secondary.
- Delete always goes through a confirmation page/modal.
- Success/error feedback via TempData toast in `_Layout.cshtml`.
- **Add `data-test="..."` attributes** to every input, button, table, row, toast, and status badge the UI tests use (e.g. `data-test="login-username"`, `data-test="leave-submit"`, `data-test="status-badge"`). Never remove or rename one without updating the matching page object.

**Controllers**
- One controller per section. Thin controllers: validate `ModelState`, call services/`AppDbContext`, redirect.
- Use Post-Redirect-Get: after a successful POST, `RedirectToAction(...)` with a TempData message.
- `[ValidateAntiForgeryToken]` on every POST (including AJAX — send the token in a header).
- Use async EF methods (`ToListAsync`, `SaveChangesAsync`).

**AJAX (required on at least one page — do both)**
- Approvals page: Approve/Reject buttons call `ApprovalsController` JSON endpoints with `fetch`, update the row and the status badge without reloading.
- Leave request form: selecting a leave type loads the remaining balance via `GET /LeaveRequests/Balance?leaveTypeId=`.

**Comments:** Add comments explaining complex logic (working-day calculation, balance deduction transaction, authorization checks). Do not comment obvious code.

---

## 7. AI integration (bonus)

Feature: **AI Request Assistant**
- On the leave/overtime/undertime forms, a "Help me write the reason" button turns the employee's short notes into a clear, professional reason (the employee can edit it before submitting).
- On the Approvals page, an "AI summary" button gives the manager a short summary of the request plus context (remaining balance, how many requests this month, overlaps with teammates). The AI only advises; the manager still decides.

Rules:
- Put the API call behind `IAiAssistant` in `Services/Ai/`; register it with DI.
- Read the API key from **user-secrets or an environment variable**. Never put it in `appsettings.json`, never commit it.
- If the key is missing or the call fails, hide/disable the button and show a friendly message. The app must work fully without AI.
- Unit tests use a fake `IAiAssistant`; never call the real AI service in tests.

---

## 8. Testing (TESTQUA requirements)

### 8.1 Two test projects, two responsibilities
| Project | What it tests | Needs running app/DB? |
|---|---|---|
| `ELOMS.UnitTests` | Services and validation attributes (pure C# methods) | No |
| `ELOMS.UITests` | Real pages in the browser with Playwright (UI tests for views) | Yes — app running + seeded DB |

### 8.2 UI test structure — follow the TESTQUA rules exactly
- **Pages/** own locators, actions, and reading page state. No assertions in page objects.
  - `BasePage` is `abstract`, has `protected readonly IPage Page;`, constructor `protected BasePage(IPage page)` that stores the page and calls `Page.SetDefaultTimeout(TestConfig.DefaultTimeout)`. Shared methods: `GetCurrentUrl()`, `TakeScreenshot(name)`, `GetToastMessage()`.
  - Each page inherits `: BasePage` and calls `: base(page)`.
  - Locators are private properties using `data-test` selectors:
    `private ILocator LoginButton => Page.Locator("[data-test='login-submit']");`
  - Actions are async methods: `Login(username, password)`, `SubmitLeave(leaveType, start, end, reason)`, `Approve(requestId)`, `GetStatus(requestId)`, `GetFieldError(field)`.
- **Tests/** own scenarios: chosen inputs, steps, and assertions.
  - `BaseTest : PageTest` (from Microsoft.Playwright.NUnit) declares the page objects as `protected` fields (`= null!`) and creates them in `[SetUp] public void InitPages()`. It also has helpers `LoginAsAdmin()`, `LoginAsManager()`, `LoginAsEmployee()`.
  - Feature test classes inherit `BaseTest`, have their own `[SetUp]` for navigation, and use `[TestFixture]`, `[Test]`, `[Description("TC-LV-001 ...")]`, `[Category("smoke")]` or `[Category("regression")]`.
  - Tests that change shared data (approvals, deletes) use `[NonParallelizable]`; read-only fixtures may use `[Parallelizable(ParallelScope.Self)]`.
  - Each test creates the data it needs (e.g. submits its own request with a unique reason like `"UITest " + Guid`) so it can run alone and in any order.
- **Utils/TestConfig.cs** — static values only:
  ```csharp
  public static string BaseUrl =>
      Environment.GetEnvironmentVariable("BASE_URL") ?? "https://localhost:7001";
  public static int DefaultTimeout => 10_000;
  // AdminUser, ManagerUser, EmployeeUser, DemoPassword (from env var with seed fallback)
  ```
  Every page `Navigate()` method uses `TestConfig.BaseUrl` — never a typed URL.
- **TestData/** — `TestCaseSource` classes (e.g. `LoginTestData.Cases`, `OvertimeHoursTestData.Cases`). Keep test data out of `Utils/`; Utils is for configuration.
- **ELOMS.UITests.runsettings** — browser (chromium), headless true by default, NUnit worker count.

### 8.3 Assertions (TESTQUA Module 2)
- Use `Assert.That(actual, constraint, "custom message")`: `Is.EqualTo`, `Is.True/False`, `Does.Contain`, `Is.Null/Empty`, `Is.GreaterThan`, `Is.InRange`, `.IgnoreCase`, `.Within(...)`.
- Choose the most direct check: exact status text uses `Is.EqualTo("Approved")`, not `Does.Contain`.
- Use `using (Assert.EnterMultipleScope()) { ... }` only to group independent checks of the same result (e.g. a saved employee's name, department, and status).
- Every test must end with at least one real assertion. A click is not a check.

### 8.4 Data-driven tests (TESTQUA Module 3)
- Use `[TestCase(...)]` for short fixed rows and `[TestCaseSource(nameof(...))]` / `typeof(...)` for longer data with `.SetDescription(...)`.
- Always test the boundaries. Required data sets:
  - Overtime hours: 0 (reject), 0.5 (accept), 8.0 (accept), 8.5 (reject).
  - Undertime hours: 0 (reject), 0.5 (accept), 4.0 (accept), 4.5 (reject).
  - Leave days vs balance: balance − 1, exactly balance, balance + 1.
  - Working-day calculator: same day, Fri→Mon, a full week, end before start.
  - Login: valid admin/manager/employee, wrong password, empty username, empty password, inactive user.
- Use `ExpectedResult` / `.Returns(...)` for simple return-value checks in unit tests.
- Never fill test-case data in `[SetUp]`; sources must be static.

### 8.5 Minimum test inventory
| Area | Unit tests | UI tests (smoke = S, regression = R) |
|---|---|---|
| Auth | password hashing/verify | valid login per role (S), invalid login (R), empty fields (R), logout (R), employee blocked from admin page (R) |
| Employees/Departments | validation attributes | create (S), edit, view, delete/deactivate, required-field errors (R) |
| Leave | calculator, balance, overlap | submit (S), exceeds balance error (R), end before start error (R), cancel pending (R), balance loads via AJAX (R) |
| Overtime / Undertime | hour boundaries | submit (S), invalid hours error (R) |
| Approvals | approve/reject rules, own-request rule | manager approves → status Approved (S), reject without remarks error (R), reject with remarks (R) |
| Tracking | log written per status change | history shows processed request with approver and date (R) |
| About/Contact | — | pages load and show team names (S) |

### 8.6 Documentation of testing
`docs/testing/TestCases.md` contains, for every test:
`Test Case ID | Module | Title | Preconditions | Test Data | Steps | Expected Result | Automated test (Class.Method) | Type (Unit/UI) | Category`
and an **Execution Log** table for every run:
`Run # | Date | Tester | Test Case ID | Actual Result | Status (Pass/Fail) | Notes/Bug ID`.
The `[Description]` of each automated test starts with its Test Case ID (e.g. `TC-AUTH-001`).

### 8.7 Commands
```bash
dotnet build
dotnet test tests/ELOMS.UnitTests
# UI tests: start the web app first (dotnet run --project src/ELOMS.Web), then:
pwsh tests/ELOMS.UITests/bin/Debug/net10.0/playwright.ps1 install   # first time only
dotnet test tests/ELOMS.UITests --settings tests/ELOMS.UITests/ELOMS.UITests.runsettings
dotnet test tests/ELOMS.UITests --filter "Category=smoke"
```

---

## 9. How to work in this repository

1. Work in phases and stop after each phase for review:
   1. Solution skeleton + packages + folders (§3)
   2. SQL scripts + entities + `AppDbContext` (§4)
   3. Auth + layout + dashboard + About/Contact
   4. Departments + Employees CRUD
   5. Leave types + balances + leave requests
   6. Overtime + undertime requests
   7. Approvals (with AJAX) + request history
   8. Unit tests
   9. UI tests (Pages → BaseTest → feature tests) + `data-test` attributes check
   10. AI assistant (bonus)
   11. README, SRS draft, TestCases.md
2. After every phase run `dotnet build` and the relevant `dotnet test`, and report results honestly. Do not say something works without running it.
3. **Ask before:** changing the database schema after phase 2, changing the stack/package versions, deleting files, or adding a new NuGet package not listed here.
4. Never commit or print secrets (connection-string passwords, AI keys). Use `dotnet user-secrets` for `ConnectionStrings:DefaultConnection` and `Ai:ApiKey`.
5. Keep names consistent with this file. When a selector, route, or field name changes, update the view, the page object, and TestCases.md together.
6. Write code a 3rd-year BSIT student can explain in a 5–10 minute presentation: clear names, no unnecessary patterns (no generic repository layer, no CQRS).

---

## 10. Deliverables checklist

- [ ] Source code in the structure above, builds with zero errors
- [ ] `database/01_create_database.sql` and `database/02_seed_data.sql`
- [ ] README.md: requirements (.NET SDK, MySQL), DB setup, user-secrets, how to run the app and both test projects, demo accounts
- [ ] `docs/SRS.md`: introduction (purpose, scope, definitions), overall description (users/roles, environment, constraints, assumptions), functional requirements per feature (FR-xx), non-functional requirements, use cases, ERD, data dictionary, UI page list, test summary
- [ ] `docs/testing/TestPlan.md` and `docs/testing/TestCases.md` with execution logs
- [ ] Presentation outline: problem → features demo → MVC structure → database → testing structure → AI feature
