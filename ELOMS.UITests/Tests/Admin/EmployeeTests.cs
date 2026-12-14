using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Admin;

// Employees CRUD as the Admin: list, search, wrong inputs, add, view, edit,
// edit a leave balance, delete, and "deactivate instead of delete" for employees with history.
[TestFixture]
[Category("Admin")]
public class EmployeeTests : BaseTest
{
    private EmployeePage _employees = null!;

    private static readonly string Stamp = TestData.Stamp().Replace("-", "");
    private static readonly string EmployeeNo = $"QA-{Stamp}";
    private static readonly string LastName = $"Tester{Stamp}";
    private static readonly string FullName = $"Quinn {LastName}";
    private static readonly string Email = $"quinn.{Stamp}@example.com";

    [SetUp]
    public async Task SignInAsAdmin()
    {
        _employees = new EmployeePage(Page);
        await LoginAsAsync(TestConfig.AdminUser);
    }

    [Test, Order(1), Category("smoke")]
    public async Task List_ShowsEmployees()
    {
        await _employees.GoToAsync();

        var rows = await _employees.Rows.CountAsync();
        var title = await _employees.PageTitle.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(title, Is.EqualTo("Employees"));
            Assert.That(rows, Is.GreaterThan(0));
        });
    }

    [Test, Order(2), Category("regression")]
    public async Task Search_FindsEmployeeByName()
    {
        await _employees.SearchAsync("Dela Pena");

        var names = await _employees.Rows.Locator("[data-test=employee-name]").AllInnerTextsAsync();

        Assert.That(names, Is.EqualTo(new[] { TestConfig.EmployeeFullName }));
    }

    // [TestCase] rows: field to break, value, expected message. The other fields stay valid.
    [Order(3), Category("regression")]
    [TestCase("FirstName", "", "First name is required.")]
    [TestCase("Email", "not-an-email", "Enter a valid email address.")]
    [TestCase("EmployeeNo", "EMP-0001", "This employee number is already used.")]
    [TestCase("Email", "juan.delapena@eloms.test", "This email is already used.")]
    public async Task Add_InvalidInput_ShowsError(string field, string value, string expectedMessage)
    {
        await _employees.GoToAsync();
        await _employees.CreateButton.ClickAsync();
        await _employees.FillNewEmployeeAsync(
            field == "EmployeeNo" ? value : $"QA-X{Stamp}",
            field == "FirstName" ? value : "Quinn",
            "Invalid",
            field == "Email" ? value : $"invalid.{Stamp}@example.com",
            "QA Tester");
        await _employees.SaveAsync();

        var error = _employees.ErrorFor(field);
        await error.Filter(new() { HasText = expectedMessage }).WaitForAsync();
        var message = await error.InnerTextAsync();

        Assert.That(message, Does.Contain(expectedMessage));
    }

    [Test, Order(4), Category("smoke")]
    public async Task Add_ValidEmployee_AppearsInList()
    {
        await _employees.GoToAsync();
        await _employees.CreateButton.ClickAsync();
        await _employees.FillNewEmployeeAsync(EmployeeNo, "Quinn", LastName, Email, "QA Tester");
        await _employees.SaveAsync();

        var toast = await _employees.ReadToastAsync();
        await _employees.SearchAsync(LastName);
        var rows = await _employees.RowWithText(LastName).CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo($"Employee {FullName} created."));
            Assert.That(rows, Is.EqualTo(1));
        });
    }

    [Test, Order(5), Category("regression")]
    public async Task Details_ShowsInfoAndLeaveBalances()
    {
        await _employees.SearchAsync(LastName);
        await _employees.DetailsButtonOf(_employees.RowWithText(LastName)).ClickAsync();

        var name = await _employees.DetailsName.InnerTextAsync();
        var email = await _employees.DetailsEmail.InnerTextAsync();
        var status = await _employees.DetailsStatus.InnerTextAsync();
        var balances = await _employees.BalanceRows.CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(name, Is.EqualTo(FullName));
            Assert.That(email, Is.EqualTo(Email));
            Assert.That(status, Is.EqualTo("Active"));
            Assert.That(balances, Is.GreaterThanOrEqualTo(5), "A new employee gets a balance for each leave type");
        });
    }

    [Test, Order(6), Category("regression")]
    public async Task Edit_ChangesPosition()
    {
        await _employees.SearchAsync(LastName);
        await _employees.EditButtonOf(_employees.RowWithText(LastName)).ClickAsync();
        await _employees.PositionInput.FillAsync("Senior QA Tester");
        await _employees.SaveAsync();

        var toast = await _employees.ReadToastAsync();
        var details = await Page.Locator("main").InnerTextAsync();   // the position shows under the name

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo($"Employee {FullName} updated."));
            Assert.That(details, Does.Contain("Senior QA Tester"));
        });
    }

    [Test, Order(7), Category("regression")]
    public async Task EditBalance_ChangesAllocatedDays()
    {
        await _employees.SearchAsync(LastName);
        await _employees.DetailsButtonOf(_employees.RowWithText(LastName)).ClickAsync();
        var vacationRow = _employees.BalanceRows.Filter(new() { HasText = "Vacation" });
        await _employees.EditBalanceButtonOf(vacationRow).ClickAsync();
        await _employees.AllocatedDaysInput.FillAsync("10");
        await _employees.SaveBalanceButton.ClickAsync();

        var toast = await _employees.ReadToastAsync();
        var allocated = await _employees.BalanceRows.Filter(new() { HasText = "Vacation" }).Locator("td").Nth(1).InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo("Vacation balance updated."));
            Assert.That(allocated, Is.EqualTo("10"));
        });
    }

    [Test, Order(8), Category("regression")]
    public async Task Delete_EmployeeWithHistory_OffersDeactivateInstead()
    {
        await _employees.SearchAsync("Dela Pena");
        await _employees.DeleteButtonOf(_employees.RowWithText(TestConfig.EmployeeFullName)).ClickAsync();

        var warning = await _employees.DeleteWarning.InnerTextAsync();
        var button = await _employees.DeleteConfirmButton.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(warning, Does.Contain("deactivated"));
            Assert.That(button.Trim(), Is.EqualTo("Deactivate"));
        });
        // We do NOT click it: Juan is needed by the other tests.
    }

    [Test, Order(9), Category("regression")]
    public async Task Delete_NewEmployee_RemovesIt()
    {
        await _employees.SearchAsync(LastName);
        await _employees.DeleteButtonOf(_employees.RowWithText(LastName)).ClickAsync();
        await _employees.DeleteConfirmButton.ClickAsync();

        var toast = await _employees.ReadToastAsync();
        await _employees.SearchAsync(LastName);
        var rows = await _employees.Rows.CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo($"Employee {FullName} deleted."));
            Assert.That(rows, Is.EqualTo(0));
        });
    }
}
