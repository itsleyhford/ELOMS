using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Admin;

// Leave types CRUD as the Admin, plus the rule that a leave type in use cannot be deleted.
[TestFixture]
[Category("Admin")]
public class LeaveTypeTests : BaseTest
{
    private LeaveTypePage _leaveTypes = null!;

    // Name is at most 50 characters.
    private static readonly string Name = $"QA Leave {TestData.Stamp()}";

    [SetUp]
    public async Task SignInAsAdmin()
    {
        _leaveTypes = new LeaveTypePage(Page);
        await LoginAsAsync(TestConfig.AdminUser);
    }

    [Test, Order(1), Category("smoke")]
    public async Task List_ShowsSeededLeaveTypes()
    {
        await _leaveTypes.GoToAsync();

        var names = await _leaveTypes.Names.AllInnerTextsAsync();

        Assert.That(names, Is.SupersetOf(new[] { "Vacation", "Sick", "Emergency", "Maternity/Paternity", "Bereavement" }));
    }

    [Order(2), Category("regression")]
    [TestCase("", "5", "Name", "required")]
    [TestCase("Vacation", "5", "Name", "A leave type with this name already exists.")]
    [TestCase("Too Many Days", "400", "DefaultDaysPerYear", "less than or equal to 365")]
    public async Task Add_InvalidInput_ShowsError(string name, string days, string errorField, string expectedMessage)
    {
        await _leaveTypes.GoToAsync();
        await _leaveTypes.CreateButton.ClickAsync();
        await _leaveTypes.FillFormAsync(name, days);
        await _leaveTypes.SaveAsync();

        var error = await _leaveTypes.ErrorFor(errorField).InnerTextAsync();

        Assert.That(error, Does.Contain(expectedMessage));
    }

    [Test, Order(3), Category("smoke")]
    public async Task Add_ValidLeaveType_AppearsInList()
    {
        await _leaveTypes.GoToAsync();
        await _leaveTypes.CreateButton.ClickAsync();
        await _leaveTypes.FillFormAsync(Name, "2");
        await _leaveTypes.SaveAsync();

        var toast = await _leaveTypes.ReadToastAsync();
        var rows = await _leaveTypes.RowWithName(Name).CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo($"Leave type \"{Name}\" created."));
            Assert.That(rows, Is.EqualTo(1));
        });
    }

    [Test, Order(4), Category("regression")]
    public async Task Edit_ChangesDefaultDays()
    {
        await _leaveTypes.GoToAsync();
        await _leaveTypes.EditButtonOf(_leaveTypes.RowWithName(Name)).ClickAsync();
        await _leaveTypes.DaysInput.FillAsync("4");
        await _leaveTypes.SaveAsync();

        var toast = await _leaveTypes.ReadToastAsync();
        var rowText = await _leaveTypes.RowWithName(Name).InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Does.Contain($"Leave type \"{Name}\" updated."));
            Assert.That(rowText, Does.Contain("4"));
        });
    }

    [Test, Order(5), Category("regression")]
    public async Task Delete_LeaveTypeInUse_IsBlocked()
    {
        await _leaveTypes.GoToAsync();
        await _leaveTypes.DeleteButtonOf(_leaveTypes.RowWithName("Vacation")).ClickAsync();

        var warning = await _leaveTypes.DeleteWarning.InnerTextAsync();
        var deleteEnabled = await _leaveTypes.DeleteConfirmButton.IsEnabledAsync();

        Assert.Multiple(() =>
        {
            Assert.That(warning, Does.Contain("cannot be deleted"));
            Assert.That(deleteEnabled, Is.False);
        });
    }

    [Test, Order(6), Category("regression")]
    public async Task Delete_UnusedLeaveType_RemovesIt()
    {
        await _leaveTypes.GoToAsync();
        await _leaveTypes.DeleteButtonOf(_leaveTypes.RowWithName(Name)).ClickAsync();
        await _leaveTypes.DeleteConfirmButton.ClickAsync();

        var toast = await _leaveTypes.ReadToastAsync();
        var rows = await _leaveTypes.RowWithName(Name).CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo($"Leave type \"{Name}\" deleted."));
            Assert.That(rows, Is.EqualTo(0));
        });
    }
}
