namespace ELOMS.UITests.Tests.Departments;

[TestFixture]
[NonParallelizable]
public class DepartmentCrudTests : BaseTest
{
    private static string UniqueName() => "UITest Dept " + Guid.NewGuid().ToString("N")[..8];

    [SetUp]
    public async Task LoginAndOpenDepartments()
    {
        await LoginAsAdmin();
        await DepartmentsPage.Navigate();
    }

    [Test]
    [Category("smoke")]
    [Description("TC-DEPT-001 Admin creates a department")]
    public async Task Create_ValidDepartment_AppearsInList()
    {
        var name = UniqueName();

        await DepartmentsPage.Create(name, "Created by UI test");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await DepartmentsPage.GetToastMessage(), Is.EqualTo($"Department \"{name}\" created."));
            Assert.That(await DepartmentsPage.RowExists(name), Is.True, "new department is listed");
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-DEPT-002 Admin edits a department")]
    public async Task Edit_Department_SavesChanges()
    {
        var name = UniqueName();
        var newName = name + " Edited";
        await DepartmentsPage.Create(name, "Before edit");

        await DepartmentsPage.Edit(name, newName, "After edit");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await DepartmentsPage.RowExists(newName), Is.True, "renamed department is listed");
            Assert.That(await DepartmentsPage.GetDescription(newName), Is.EqualTo("After edit"));
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-DEPT-003 Admin deletes an empty department after confirmation")]
    public async Task Delete_EmptyDepartment_IsRemoved()
    {
        var name = UniqueName();
        await DepartmentsPage.Create(name, "To be deleted");

        await DepartmentsPage.OpenDelete(name);
        await DepartmentsPage.ConfirmDelete();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await DepartmentsPage.GetToastMessage(), Is.EqualTo($"Department \"{name}\" deleted."));
            Assert.That(await DepartmentsPage.RowExists(name), Is.False, "deleted department is gone");
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-DEPT-004 A department with employees cannot be deleted")]
    public async Task Delete_DepartmentWithEmployees_IsBlocked()
    {
        await DepartmentsPage.OpenDelete("Information Technology");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await DepartmentsPage.IsDeleteDisabled(), Is.True, "delete button is disabled");
            Assert.That(await DepartmentsPage.GetDeleteWarning(), Does.Contain("cannot be deleted"));
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-DEPT-005 Name is required")]
    public async Task Create_WithoutName_ShowsRequiredError()
    {
        await DepartmentsPage.OpenCreateForm();

        await DepartmentsPage.FillAndSave("", "No name");

        Assert.That(await DepartmentsPage.GetFieldError("Name"), Is.EqualTo("The Name field is required."));
    }

    [Test]
    [Category("regression")]
    [Description("TC-DEPT-006 Duplicate department name is rejected")]
    public async Task Create_DuplicateName_ShowsError()
    {
        await DepartmentsPage.OpenCreateForm();

        await DepartmentsPage.FillAndSave("Finance", "Duplicate");

        Assert.That(await DepartmentsPage.GetFieldError("Name"), Is.EqualTo("A department with this name already exists."));
    }
}
