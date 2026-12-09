# ELOMS.Tests — UI tests (NUnit + Playwright)

Automated browser tests for ELOMS. For now they cover the **Login** page; Register comes next.
This is a separate solution: it does not reference the app project. It opens a browser and
tests the app while the app is running.

```
ELOMS.Tests/
├── ELOMS.Tests.sln
└── ELOMS.UITests/
    ├── ELOMS.UITests.csproj   NUnit 4 + Microsoft.Playwright
    ├── eloms.runsettings      base URL, browser, headless, slow-mo
    ├── Utils/TestConfig.cs    reads the settings (default URL https://localhost:7001)
    ├── Pages/LoginPage.cs     page object: locators + actions for the login form
    └── Tests/
        ├── BaseTest.cs        opens a fresh browser before each test, closes it after
        └── Auth/LoginTests.cs the login tests
```

## Run the tests (VS Code on Windows)

You need the ELOMS database set up with `database/02_seed_data.sql` (demo password `Demo@1234`).

1. **Start the app.** Open a terminal in the `ELDNET` folder and leave it running:
   ```powershell
   dotnet run --project ELOMS --launch-profile https
   ```
2. **Open a second terminal** (the `+` in the terminal panel) and build the tests:
   ```powershell
   cd ELOMS.Tests
   dotnet build
   ```
3. **Browser.** The tests use Microsoft Edge (`BROWSER_CHANNEL=msedge`), which Windows already has,
   so nothing to install. To use Playwright's own Chromium instead, install it once and set
   `BROWSER_CHANNEL` to `chromium` in `eloms.runsettings`:
   ```powershell
   pwsh ELOMS.UITests/bin/Debug/net10.0/playwright.ps1 install chromium
   ```
   (No `pwsh`? Install PowerShell 7 with `winget install Microsoft.PowerShell`.)
4. **Run the tests:**
   ```powershell
   dotnet test
   ```
   An Edge window opens and you can watch each test. Run only one group with
   `dotnet test --filter "TestCategory=Login"`.

To run without a window, or faster, change `HEADLESS` / `SLOWMO` in `eloms.runsettings`, or set
them for one run: `$env:HEADLESS="true"; dotnet test`.
