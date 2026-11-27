using ELOMS.UITests.TestData;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Auth;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class LoginTests : BaseTest
{
    [SetUp]
    public async Task OpenLoginPage()
    {
        await LoginPage.Navigate();
    }

    [Category("smoke")]
    [TestCaseSource(typeof(LoginTestData), nameof(LoginTestData.ValidLogins))]
    public async Task Login_WithValidAccount_ShowsDashboard(string username, string expectedRole)
    {
        await LoginPage.LoginAndWait(username, TestConfig.DemoPassword);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await DashboardPage.GetTitle(), Is.EqualTo("Dashboard"), "dashboard title");
            Assert.That(await NavBar.GetRole(), Is.EqualTo(expectedRole), "role badge in the navbar");
        }
    }

    [Category("regression")]
    [TestCaseSource(typeof(LoginTestData), nameof(LoginTestData.InvalidLogins))]
    public async Task Login_WithInvalidInput_ShowsError(string username, string password, string errorLocation, string expectedMessage)
    {
        await LoginPage.Login(username, password);

        var message = errorLocation == "summary"
            ? await LoginPage.GetErrorMessage()
            : await LoginPage.GetFieldError(errorLocation);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(message, Is.EqualTo(expectedMessage));
            Assert.That(LoginPage.GetCurrentUrl(), Does.Contain("/Account/Login").IgnoreCase, "user stays on the login page");
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-AUTH-008 Logout returns to the login page")]
    public async Task Logout_ReturnsToLoginPage()
    {
        await LoginPage.LoginAndWait(TestConfig.EmployeeUser, TestConfig.DemoPassword);

        await NavBar.Logout();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(LoginPage.GetCurrentUrl(), Does.Contain("/Account/Login").IgnoreCase);
            Assert.That(await LoginPage.GetToastMessage(), Is.EqualTo("You have been logged out."));
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-AUTH-009 Employee is blocked from the admin Employees page")]
    public async Task Employee_OpensAdminPage_IsDenied()
    {
        await LoginPage.LoginAndWait(TestConfig.EmployeeUser, TestConfig.DemoPassword);

        await EmployeesPage.Navigate();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(EmployeesPage.GetCurrentUrl(), Does.Contain("/Account/AccessDenied"));
            Assert.That(await EmployeesPage.IsAccessDeniedShown(), Is.True, "access denied message");
            Assert.That(await NavBar.HasLink("employees"), Is.False, "Employees menu item is hidden");
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-AUTH-010 Opening a page without logging in redirects to login")]
    public async Task AnonymousUser_OpensDashboard_IsRedirectedToLogin()
    {
        await DashboardPage.Navigate();

        Assert.That(DashboardPage.GetCurrentUrl(), Does.Contain("/Account/Login?ReturnUrl=").IgnoreCase);
    }
}
