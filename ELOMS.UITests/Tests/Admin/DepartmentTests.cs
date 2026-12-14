using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Admin;

// Departments CRUD as the Admin: add, wrong input, search, view, edit, delete,
// and the rule that a department with employees cannot be deleted.
[TestFixture]
[Category("Admin")]
public class DepartmentTests : BaseTest
{
    private DepartmentPage _departments = null!;

    private static readonly string Name = $"QA Dept {TestData.Stamp()}";
    private static readonly string EditedName = Name + " Edited";

    [SetUp]
    public async Task SignInAsAdmin()
    {
        _departments = new DepartmentPage(Page);
        await LoginAsAsync(TestConfig.AdminUser);
    }

    [Test, Order(1), Category("smoke")]
    public async Task List_ShowsSeededDepartments()
    {
        await _departments.GoToAsync();

        var names = await _departments.Names.AllInnerTextsAsync();

        Assert.That(names, Is.SupersetOf(new[] { "Information Technology", "Human Resources", "Finance", "Operations" }));
    }

    // [TestCase] rows: name typed, expected error.
    [Order(2), Category("regression")]
    [TestCase("", "required")]
    [TestCase("Finance", "A department with this name already exists.")]
    public async Task Add_InvalidName_ShowsError(string name, string expectedMessage)
    {
        await _departments.GoToAsync();
        await _departments.CreateButton.ClickAsync();
        await _departments.FillFormAsync(name, "Should not be saved");
        await _departments.SaveAsync();

        var error = await _departments.ErrorFor("Name").InnerTextAsync();

        Assert.That(error, Does.Contain(expectedMessage));
    }

    [Test, Order(3), Category("smoke")]
    public async Task Add_ValidDepartment_AppearsInList()
    {
        await _departments.GoToAsync();
        await _departments.CreateButton.ClickAsync();
        await _departments.FillFormAsync(Name, "Created by the UI tests");
        await _departments.SaveAsync();

        var toast = await _departments.ReadToastAsync();
        var rows = await _departments.RowWithName(Name).CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo($"Department \"{Name}\" created."));
            Assert.That(rows, Is.EqualTo(1));
        });
    }

    [Test, Order(4), Category("regression")]
    public async Task Search_FindsTheDepartment()
    {
        await _departments.SearchAsync(Name);

        var names = await _departments.Names.AllInnerTextsAsync();

        Assert.That(names, Is.EqualTo(new[] { Name }));
    }

    [Test, Order(5), Category("regression")]
    public async Task Details_ShowsTheDepartment()
    {
        await _departments.SearchAsync(Name);

        await _departments.DetailsButtonOf(_departments.RowWithName(Name)).ClickAsync();
        var title = await _departments.DetailsName.InnerTextAsync();

        Assert.That(title, Is.EqualTo(Name));
    }

    [Test, Order(6), Category("regression")]
    public async Task Edit_ChangesTheName()
    {
        await _departments.SearchAsync(Name);
        await _departments.EditButtonOf(_departments.RowWithName(Name)).ClickAsync();
        await _departments.NameInput.FillAsync(EditedName);
        await _departments.SaveAsync();

        var toast = await _departments.ReadToastAsync();

        Assert.That(toast, Is.EqualTo($"Department \"{EditedName}\" updated."));
    }

    [Test, Order(7), Category("regression")]
    public async Task Delete_DepartmentWithEmployees_IsBlocked()
    {
        await _departments.SearchAsync("Information Technology");
        await _departments.DeleteButtonOf(_departments.RowWithName("Information Technology")).ClickAsync();

        var warning = await _departments.DeleteWarning.InnerTextAsync();
        var deleteEnabled = await _departments.DeleteConfirmButton.IsEnabledAsync();

        Assert.Multiple(() =>
        {
            Assert.That(warning, Does.Contain("employee"));
            Assert.That(deleteEnabled, Is.False, "The Delete button is disabled");
        });
    }

    [Test, Order(8), Category("regression")]
    public async Task Delete_EmptyDepartment_RemovesIt()
    {
        await _departments.SearchAsync(EditedName);
        await _departments.DeleteButtonOf(_departments.RowWithName(EditedName)).ClickAsync();
        await _departments.DeleteConfirmButton.ClickAsync();

        var toast = await _departments.ReadToastAsync();
        var rows = await _departments.RowWithName(EditedName).CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo($"Department \"{EditedName}\" deleted."));
            Assert.That(rows, Is.EqualTo(0));
        });
    }
}
