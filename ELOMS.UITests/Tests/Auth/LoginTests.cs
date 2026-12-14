using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Auth;

// All tests in this class use ONE browser window (see BaseTest). [Order] makes them run
// top to bottom like a real person would: try wrong input first (the page stays open and
// shows the error), then sign in correctly, log out, and sign in as the next user.
//
// Each test follows Find -> Act -> Read -> Compare: find the elements, do the action,
// read what the page shows, then assert it (printing a value is not a test).
[TestFixture]
[Category("Auth")]
public class LoginTests : BaseTest
{
    private LoginPage _loginPage = null!;

    // [SetUp] runs before EACH test. It does not reload the browser; it only makes sure
    // the login form is showing (it already is after a failed login or after logging out).
    [SetUp]
    public async Task ShowLoginForm()
    {
        _loginPage = new LoginPage(Page);
        await _loginPage.MakeSureLoginFormIsShownAsync();
    }

    [Test, Order(1), Category("regression")]
    public async Task EmptyFields_ShowRequiredMessages()
    {
        await _loginPage.LoginAsync("", "");

        var usernameError = await _loginPage.UsernameError.InnerTextAsync();
        var passwordError = await _loginPage.PasswordError.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(usernameError, Is.EqualTo("Username is required."));
            Assert.That(passwordError, Is.EqualTo("Password is required."));
            Assert.That(Page.Url, Does.Contain("/Account/Login"), "Should stay on the login page");
        });
    }

    [Test, Order(2), Category("regression")]
    public async Task EmptyPassword_ShowsOnlyThePasswordMessage()
    {
        await _loginPage.LoginAsync("employee.juan", "");

        var passwordError = await _loginPage.PasswordError.InnerTextAsync();
        var usernameError = await _loginPage.UsernameError.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(passwordError, Is.EqualTo("Password is required."));
            Assert.That(usernameError, Is.Empty);
        });
    }

    [Test, Order(3), Category("regression")]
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

    [Test, Order(4), Category("regression")]
    public async Task UnknownUsername_ShowsTheSameError()
    {
        await _loginPage.LoginAsync("no.such.user", TestConfig.DemoPassword);

        var error = await _loginPage.ErrorSummary.InnerTextAsync();

        Assert.That(error, Does.Contain("Invalid username or password."));
    }

    // An account that HR has not activated (or deactivated) cannot sign in.
    [Test, Order(6), Category("regression")]
    public async Task InactiveAccount_CannotSignIn()
    {
        await _loginPage.LoginAsync("employee.inactive", TestConfig.DemoPassword);

        var error = await _loginPage.ErrorSummary.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(error, Does.Contain("Your account is"), "Inactive accounts get a clear message");
            Assert.That(Page.Url, Does.Contain("/Account/Login"));
        });
    }

    // Now the correct input. [TestCase] runs this test once per user, in this order:
    // sign in, check the dashboard, log out, then the next user signs in.
    [Order(7), Category("smoke")]
    [TestCase("admin")]
    [TestCase("manager.it")]
    [TestCase("employee.juan")]
    public async Task ValidLogin_OpensTheDashboard_ThenLogsOut(string username)
    {
        // Sign in
        await _loginPage.LoginAsync(username, TestConfig.DemoPassword);
        await _loginPage.DashboardTitle.WaitForAsync();
        var welcomeToast = await _loginPage.ToastMessage.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(Page.Url, Does.Not.Contain("/Account/Login"), "Should leave the login page");
            Assert.That(welcomeToast, Does.StartWith("Welcome,"));
        });

        // Log out so the next user can sign in
        await _loginPage.LogoutAsync();
        var logoutToast = await _loginPage.ToastMessage.InnerTextAsync();
        var signInButtonCount = await _loginPage.SignInButton.CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(logoutToast, Does.Contain("You have been logged out."));
            Assert.That(signInButtonCount, Is.EqualTo(1), "The login form should be back");
        });
    }
}
