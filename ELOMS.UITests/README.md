# ELOMS.UITests — UI tests (NUnit + Playwright)

Automated browser tests for ELOMS. For now they cover the **Login** page; Register comes next.
The project sits in `ELOMS.sln` next to the `ELOMS` app, but it does not reference the app: it
opens Microsoft Edge and tests the app while the app is running.

```
ELOMS.UITests/
├── ELOMS.UITests.csproj   NUnit 4 + Microsoft.Playwright
├── eloms.runsettings      base URL, browser, headless, slow-mo
├── Utils/TestConfig.cs    reads the settings (default URL https://localhost:7001)
├── Pages/LoginPage.cs     page object: locators + actions for the login form
└── Tests/
    ├── BaseTest.cs        opens ONE browser window for all tests in a class, closes it at the end
    └── Auth/LoginTests.cs the login tests, run in order (see below)
```

**How the Login run looks:** one Edge window stays open. It tries empty fields, an empty
password, a wrong password and an unknown username (the page stays open and shows the error each
time), then signs in as `admin`, checks the dashboard, logs out, signs in as `manager.it`, logs out,
and the same for `employee.juan`.

You need the ELOMS database set up with `database/02_seed_data.sql` (demo password `Demo@1234`),
and MySQL running.

## Run in Visual Studio

1. Open `ELOMS.sln`. Solution Explorer shows `ELOMS` and `ELOMS.UITests`.
2. Start the app without debugging: select the `ELOMS` project, pick the **https** profile, press
   **Ctrl+F5**. Leave it running.
3. Open **Test > Test Explorer** and click **Run All** (or right-click one test > Run).
   An Edge window opens and you can watch the tests.

If the build says a file in `ELOMS\bin` is locked, you changed the app code while it is running:
stop the app, build, and start it again.

## Run in VS Code (terminal)

1. In a terminal in the `ELDNET` folder, start the app and leave it running:
   ```powershell
   dotnet run --project ELOMS --launch-profile https
   ```
2. Open a second terminal (the `+` in the terminal panel), still in `ELDNET`, and run only the
   test project (so it does not rebuild the running app):
   ```powershell
   dotnet test ELOMS.UITests
   ```

## Settings

The tests use Microsoft Edge (`BROWSER_CHANNEL=msedge`), which Windows already has, so there is
nothing to install. To use Playwright's own Chromium instead, build once, install it, and set
`BROWSER_CHANNEL` to `chromium` in `eloms.runsettings`:
```powershell
pwsh ELOMS.UITests/bin/Debug/net10.0/playwright.ps1 install chromium
```
(No `pwsh`? Install PowerShell 7 with `winget install Microsoft.PowerShell`.)

To run without a window, or faster, change `HEADLESS` / `SLOWMO` in `eloms.runsettings`, or set
them for one terminal run: `$env:HEADLESS="true"; dotnet test ELOMS.UITests`.
