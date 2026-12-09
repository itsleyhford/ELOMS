using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Auth;

// Each test follows Find -> Act -> Read -> Compare: find the elements, do the action,
// read what the page shows, then assert it (printing a value is not a test).
[TestFixture]
[Category("Login")]
public class LoginTests : BaseTest
{
    private LoginPage _loginPage = null!;

    [SetUp]
    public async Task GoToLoginPage()
    {
        _loginPage = new LoginPage(Page);
        await _loginPage.GoToAsync();
    }

    [TestCase("admin")]
    [TestCase("manager.it")]
    [TestCase("employee.juan")]
    public async Task ValidLogin_OpensTheDashboard(string username)
    {
        await _loginPage.LoginAsync(username, TestConfig.DemoPassword);

        var dashboardTitle = Page.Locator("[data-test=dashboard-title]");
        await dashboardTitle.WaitForAsync();
        var welcomeToast = await Page.Locator("[data-test=toast-message]").InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(Page.Url, Does.Not.Contain("/Account/Login"), "Should leave the login page");
            Assert.That(welcomeToast, Does.StartWith("Welcome,"));
        });
    }

    [Test]
    public async Task WrongPassword_ShowsInvalidLoginError()
    {
        await _loginPage.LoginAsync("employee.juan", "WrongPassword1");

        var error = await _loginPage.ErrorSummary.InnerTextAsync();
        var usernameAfter = await _loginPage.UsernameInput.InputValueAsync();

        Assert.Multiple(() =>
        {
            Assert.That(error, Does.Contain("Invalid username or password."));
            Assert.That(Page.Url, Does.Contain("/Account/Login"), "Should stay on the login page");
            Assert.That(usernameAfter, Is.EqualTo("employee.juan"), "Username should be kept after the error");
        });
    }

    [Test]
    public async Task UnknownUsername_ShowsTheSameError()
    {
        await _loginPage.LoginAsync("no.such.user", TestConfig.DemoPassword);

        var error = await _loginPage.ErrorSummary.InnerTextAsync();

        Assert.That(error, Does.Contain("Invalid username or password."));
    }

    [Test]
    public async Task EmptyFields_ShowRequiredMessages()
    {
        await _loginPage.SignInButton.ClickAsync();

        var usernameError = await _loginPage.UsernameError.InnerTextAsync();
        var passwordError = await _loginPage.PasswordError.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(usernameError, Is.EqualTo("Username is required."));
            Assert.That(passwordError, Is.EqualTo("Password is required."));
            Assert.That(Page.Url, Does.Contain("/Account/Login"));
        });
    }

    [Test]
    public async Task EmptyPassword_ShowsOnlyThePasswordMessage()
    {
        await _loginPage.UsernameInput.FillAsync("employee.juan");
        await _loginPage.SignInButton.ClickAsync();

        var passwordError = await _loginPage.PasswordError.InnerTextAsync();
        var usernameError = await _loginPage.UsernameError.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(passwordError, Is.EqualTo("Password is required."));
            Assert.That(usernameError, Is.Empty);
        });
    }
}
