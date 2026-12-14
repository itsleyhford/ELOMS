# ELOMS.UITests — UI tests (NUnit + Playwright)

Automated browser tests for **every ELOMS feature**, written in the style of the course
sample (TESTQ): a `BasePage` with one page object per screen, test classes in a folder per
area, a test-data class that feeds `[TestCaseSource]`, `[TestCase]` rows for wrong inputs, and
`[Category("smoke")]` / `[Category("regression")]` tags.

The project sits in `ELOMS.sln` next to the `ELOMS` app, but it does not reference the app: it
opens Microsoft Edge and tests the app while the app is running.

```
ELOMS.UITests/
├── ELOMS.UITests.csproj       NUnit 4 + Microsoft.Playwright
├── eloms.runsettings          base URL, browser, headless, slow-mo
├── Utils/
│   ├── TestConfig.cs          settings + the demo accounts
│   └── TestData.cs            data for [TestCaseSource]: wrong inputs, role rules, dates
├── Pages/                     page objects (locators + actions), all inherit BasePage
│   ├── BasePage.cs            navbar, toast, field errors, GoToAsync
│   ├── LoginPage.cs  RegisterPage.cs  DashboardPage.cs  PublicPages.cs (Landing/About/Contact/AccessDenied)
│   ├── RequestListPage.cs     shared Leave/Overtime/Undertime list + form (+ the 3 page classes)
│   ├── ApprovalPage.cs  RequestHistoryPage.cs
│   └── AdminPages.cs          EmployeePage, DepartmentPage, LeaveTypePage
└── Tests/
    ├── BaseTest.cs            ONE browser window per test class + LoginAsAsync / LogoutAsync
    ├── Auth/        LoginTests, RegisterTests, RoleAccessTests
    ├── Public/      PublicPagesTests       (landing, About, Contact, links only when signed out)
    ├── Dashboard/   DashboardTests
    ├── Requests/    LeaveRequestTests, OvertimeRequestTests, UndertimeRequestTests
    ├── Approvals/   ApprovalTests          (employee files -> manager approves/rejects -> history)
    ├── History/     RequestHistoryTests
    └── Admin/       EmployeeTests, DepartmentTests, LeaveTypeTests
```

## What is tested (about 144 test runs)

| Folder / class | Checks |
|---|---|
| Auth/LoginTests | empty fields, wrong password, unknown user, inactive account, valid login + logout for each role |
| Auth/RegisterTests | 8 wrong inputs, valid sign-up, blocked until HR activates, Admin activates it, then it can sign in |
| Auth/RoleAccessTests | anonymous users sent to login, menu links per role, Access denied pages, Admin cannot file, no editing other people's requests |
| Public/PublicPagesTests | landing buttons, About + Contact with the 4 team members, About/Contact links hidden once signed in |
| Dashboard/DashboardTests | cards and quick buttons for Employee, Manager and Admin |
| Requests/Leave, Overtime, Undertime | list, wrong inputs (data-driven), live balance / hours preview, file, overlap rule, edit, cancel, status filter |
| Approvals/ApprovalTests | queue, reject needs remarks, approve, reject, queue empties, employee sees decision + timeline |
| History/RequestHistoryTests | own requests only, filter by type / status / department, empty search, timeline |
| Admin/Employee, Department, LeaveType | list, search, wrong inputs, add, details, edit, edit balance, delete, "cannot delete while in use" |

Every test class opens **one** Edge window and its tests run top to bottom with `[Order]`, so you
can watch the flow (for example: file a leave, edit it, cancel it). Each test follows
Find → Act → Read → Compare and ends with `Assert.That` (inside `Assert.Multiple` when it checks
several things).

The tests can be run again and again on the same database: names, emails and reasons carry a
time stamp, leave is filed on a random future week, and only overtime/undertime are approved (so
no leave balance is used up). Each run does leave a few test rows behind (a registered account,
some cancelled / approved / rejected requests).

You need the ELOMS database set up with `database/01_create_database.sql` and
`database/02_seed_data.sql` (demo password `Demo@1234`), and MySQL running.

## Run in Visual Studio (Test Explorer)

1. Open `ELOMS.sln`. Solution Explorer shows `ELOMS` and `ELOMS.UITests`.
2. Start the app **without debugging**: select the `ELOMS` project, pick the **https** profile,
   press **Ctrl+F5**. Leave it running.
3. Build the solution once (**Ctrl+Shift+B**) so Test Explorer finds the tests.
4. Open **Test > Test Explorer** and click **Run All Tests**. Edge windows open one class at a time.
   - One area: expand `ELOMS.UITests > ELOMS.UITests.Tests > Requests` (for example) and right-click > **Run**.
   - One class or one test: right-click it > **Run**.
   - By category: in the Test Explorer toolbar choose **Group By > Traits**. You then get groups
     such as `Category [smoke]`, `Category [regression]`, `Category [Leave]`, `Category [Admin]`;
     right-click a group > **Run**. (Or type `Trait:smoke` in the search box.)

If the build says a file in `ELOMS\bin` is locked, you changed the app code while it is running:
stop the app, build, and start it again.

## Run from a terminal

1. In a terminal in the `ELDNET` folder, start the app and leave it running:
   ```powershell
   dotnet run --project ELOMS --launch-profile https
   ```
2. In a second terminal, still in `ELDNET`, run only the test project (so it does not rebuild the
   running app):
   ```powershell
   dotnet test ELOMS.UITests                                    # everything
   dotnet test ELOMS.UITests --filter "TestCategory=smoke"      # quick check of the main paths
   dotnet test ELOMS.UITests --filter "TestCategory=regression" # wrong inputs and rules
   dotnet test ELOMS.UITests --filter "TestCategory=Leave"      # one feature: Auth, Public, Dashboard,
                                                                #   Leave, Overtime, Undertime, Approval, History, Admin
   dotnet test ELOMS.UITests --filter "FullyQualifiedName~ApprovalTests"   # one class
   ```

## Settings

The tests use Microsoft Edge (`BROWSER_CHANNEL=msedge`), which Windows already has, so there is
nothing to install. To use Playwright's own Chromium instead, build once, install it, and set
`BROWSER_CHANNEL` to `chromium` in `eloms.runsettings`:
```powershell
pwsh ELOMS.UITests/bin/Debug/net10.0/playwright.ps1 install chromium
```

`SLOWMO` (milliseconds between steps, default 300) makes the run easy to follow; set it to `0`
for a fast run. `HEADLESS=true` runs without windows. Change them in `eloms.runsettings`, or for
one terminal run: `$env:SLOWMO="0"; $env:HEADLESS="true"; dotnet test ELOMS.UITests`.
