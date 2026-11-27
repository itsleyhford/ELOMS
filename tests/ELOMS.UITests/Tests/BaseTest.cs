using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;
using Microsoft.Playwright.NUnit;

namespace ELOMS.UITests.Tests;

/// <summary>
/// Parent of every UI test class. PageTest (Microsoft.Playwright.NUnit) gives a fresh browser
/// page per test; this class creates all page objects and has login helpers.
/// </summary>
public abstract class BaseTest : PageTest
{
    protected LoginPage LoginPage = null!;
    protected DashboardPage DashboardPage = null!;
    protected NavBar NavBar = null!;
    protected EmployeesPage EmployeesPage = null!;
    protected EmployeeFormPage EmployeeFormPage = null!;
    protected DepartmentsPage DepartmentsPage = null!;
    protected LeaveRequestPage LeaveRequestPage = null!;
    protected OvertimeRequestPage OvertimeRequestPage = null!;
    protected UndertimeRequestPage UndertimeRequestPage = null!;
    protected ApprovalsPage ApprovalsPage = null!;
    protected RequestHistoryPage RequestHistoryPage = null!;
    protected AboutPage AboutPage = null!;
    protected ContactPage ContactPage = null!;

    /// <summary>The local app uses the ASP.NET Core development certificate, so HTTPS errors are ignored.</summary>
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        IgnoreHTTPSErrors = true,
        ViewportSize = new ViewportSize { Width = 1366, Height = 900 },
        Locale = "en-US"
    };

    [SetUp]
    public void InitPages()
    {
        LoginPage = new LoginPage(Page);
        DashboardPage = new DashboardPage(Page);
        NavBar = new NavBar(Page);
        EmployeesPage = new EmployeesPage(Page);
        EmployeeFormPage = new EmployeeFormPage(Page);
        DepartmentsPage = new DepartmentsPage(Page);
        LeaveRequestPage = new LeaveRequestPage(Page);
        OvertimeRequestPage = new OvertimeRequestPage(Page);
        UndertimeRequestPage = new UndertimeRequestPage(Page);
        ApprovalsPage = new ApprovalsPage(Page);
        RequestHistoryPage = new RequestHistoryPage(Page);
        AboutPage = new AboutPage(Page);
        ContactPage = new ContactPage(Page);
    }

    /// <summary>Saves a screenshot when a test fails (helps when writing the execution log).</summary>
    [TearDown]
    public async Task ScreenshotOnFailure()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            await LoginPage.TakeScreenshot(TestContext.CurrentContext.Test.MethodName + "_" + DateTime.Now.ToString("HHmmss"));
        }
    }

    protected async Task LoginAs(string username)
    {
        await LoginPage.Navigate();
        await LoginPage.LoginAndWait(username, TestConfig.DemoPassword);
    }

    protected Task LoginAsAdmin() => LoginAs(TestConfig.AdminUser);
    protected Task LoginAsManager() => LoginAs(TestConfig.ManagerUser);
    protected Task LoginAsEmployee() => LoginAs(TestConfig.EmployeeUser);

    /// <summary>Logs out the current user and logs in as someone else (e.g. employee → manager).</summary>
    protected async Task SwitchUser(string username)
    {
        await NavBar.Logout();
        await LoginAs(username);
    }

    /// <summary>A unique text so each test can find the exact record it created.</summary>
    protected static string UniqueReason(string prefix) => $"UITest {prefix} {Guid.NewGuid():N}"[..40];
}
