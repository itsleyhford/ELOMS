using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Auth;

// Self-registration, from start to finish, in ONE browser window:
//   1. wrong inputs (one run per row of TestData.InvalidRegistrations)
//   2. a valid registration
//   3. the new account cannot sign in yet (HR must activate it)
//   4. the Admin activates it in Employees > Edit
//   5. now the new account can sign in
// Note: every run adds one new (test) employee and login to the database.
[TestFixture]
[Category("Auth")]
public class RegisterTests : BaseTest
{
    private RegisterPage _registerPage = null!;

    // The account created in test 2, used by tests 3 to 5.
    private static RegisterData _newAccount = RegisterData.Unique();

    [SetUp]
    public void CreatePageObject()
    {
        _registerPage = new RegisterPage(Page);
    }

    // [TestCaseSource] runs this test once for every row in TestData.InvalidRegistrations.
    [Test, Order(1), Category("regression")]
    [TestCaseSource(typeof(TestData), nameof(TestData.InvalidRegistrations))]
    public async Task InvalidInput_ShowsFieldError(string fieldToChange, string value, string errorField, string expectedMessage)
    {
        // Find + Act: a valid form with ONE wrong field
        await _registerPage.GoToAsync();
        var data = RegisterData.Unique().With(fieldToChange, value);
        await _registerPage.FillFormAsync(data);
        await _registerPage.SubmitAsync();

        // Read
        var error = _registerPage.RegisterErrorFor(errorField);
        await error.Filter(new() { HasText = expectedMessage }).WaitForAsync();
        var message = await error.InnerTextAsync();

        // Compare
        Assert.Multiple(() =>
        {
            Assert.That(message, Does.Contain(expectedMessage));
            Assert.That(Page.Url, Does.Contain("/Account/Register"), "Should stay on the register page");
        });
    }

    [Test, Order(2), Category("smoke")]
    public async Task ValidRegistration_GoesToLoginWithSuccessMessage()
    {
        await _registerPage.GoToAsync();
        await _registerPage.FillFormAsync(_newAccount);
        await _registerPage.SubmitAsync();

        await Page.WaitForURLAsync("**/Account/Login");
        var toast = await _registerPage.ReadToastAsync();

        Assert.That(toast, Does.Contain("Account created."));
    }

    [Test, Order(3), Category("regression")]
    public async Task NewAccount_CannotSignInUntilHrActivatesIt()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.MakeSureLoginFormIsShownAsync();
        await loginPage.LoginAsync(_newAccount.Username, _newAccount.Password);

        var error = await loginPage.ErrorSummary.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(error, Does.Contain("waiting for HR approval"));
            Assert.That(Page.Url, Does.Contain("/Account/Login"));
        });
    }

    [Test, Order(4), Category("regression")]
    public async Task Admin_ActivatesTheNewAccount()
    {
        await LoginAsAsync(TestConfig.AdminUser);
        var employees = new EmployeePage(Page);

        // The new employee shows up as Inactive
        await employees.SearchAsync(_newAccount.LastName);
        var row = employees.RowWithText(_newAccount.LastName);
        var statusBefore = await employees.StatusOf(row).InnerTextAsync();

        // Edit > tick Active > Save
        await employees.EditButtonOf(row).ClickAsync();
        await employees.ActiveCheckbox.CheckAsync();
        await employees.SaveAsync();
        var toast = await employees.ReadToastAsync();
        var statusAfter = await employees.DetailsStatus.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(statusBefore, Is.EqualTo("Inactive"));
            Assert.That(toast, Does.Contain("updated"));
            Assert.That(statusAfter, Is.EqualTo("Active"));
        });

        await LogoutAsync();
    }

    [Test, Order(5), Category("smoke")]
    public async Task ActivatedAccount_CanSignIn()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.MakeSureLoginFormIsShownAsync();
        await loginPage.LoginAsync(_newAccount.Username, _newAccount.Password);
        await loginPage.DashboardTitle.WaitForAsync();

        var role = await loginPage.NavRole.InnerTextAsync();
        var title = await loginPage.DashboardTitle.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(role, Is.EqualTo("Employee"), "Self-registered accounts are always Employees");
            Assert.That(title, Does.Contain(_newAccount.FirstName));
        });

        await LogoutAsync();
    }
}
