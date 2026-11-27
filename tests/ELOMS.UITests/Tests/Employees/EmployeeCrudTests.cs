using ELOMS.UITests.Pages;

namespace ELOMS.UITests.Tests.Employees;

[TestFixture]
[NonParallelizable]
public class EmployeeCrudTests : BaseTest
{
    /// <summary>A new employee with unique number and email so the test can run any number of times.</summary>
    private static EmployeeFormData NewEmployee()
    {
        var id = Random.Shared.Next(100000, 999999).ToString();
        return new EmployeeFormData(
            EmployeeNo: "UT-" + id,
            FirstName: "Test",
            LastName: "Employee" + id,
            Email: $"test.{id}@eloms.test",
            Position: "QA Intern",
            Department: "Operations",
            DateHired: DateTime.Today.AddMonths(-2).ToString("yyyy-MM-dd"),
            ContactNo: "09170000000");
    }

    [SetUp]
    public async Task LoginAsHr()
    {
        await LoginAsAdmin();
    }

    private async Task CreateEmployee(EmployeeFormData data)
    {
        await EmployeesPage.OpenCreateForm();
        await EmployeeFormPage.Fill(data);
        await EmployeeFormPage.SaveAndWait();
    }

    [Test]
    [Category("smoke")]
    [Description("TC-EMP-001 Admin creates an employee")]
    public async Task Create_ValidEmployee_AppearsInList()
    {
        var data = NewEmployee();

        await CreateEmployee(data);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await EmployeesPage.GetToastMessage(), Is.EqualTo($"Employee {data.FirstName} {data.LastName} created."));
            Assert.That(await EmployeesPage.RowExists(data.EmployeeNo), Is.True, "new employee is listed");
            Assert.That(await EmployeesPage.GetStatus(data.EmployeeNo), Is.EqualTo("Active"));
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-EMP-002 Admin views employee details")]
    public async Task Details_ShowsSavedInformation()
    {
        var data = NewEmployee();
        await CreateEmployee(data);

        await EmployeesPage.OpenDetails(data.EmployeeNo);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await EmployeesPage.GetDetailsName(), Is.EqualTo($"{data.FirstName} {data.LastName}"));
            Assert.That(await EmployeesPage.GetDetailsDepartment(), Is.EqualTo(data.Department));
            Assert.That(await EmployeesPage.GetDetailsEmail(), Is.EqualTo(data.Email));
            Assert.That(await EmployeesPage.GetDetailsStatus(), Is.EqualTo("Active"));
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-EMP-003 Admin edits an employee's position")]
    public async Task Edit_Position_IsSaved()
    {
        var data = NewEmployee();
        await CreateEmployee(data);

        await EmployeesPage.OpenEdit(data.EmployeeNo);
        await EmployeeFormPage.SetPosition("Senior QA Engineer");
        await EmployeeFormPage.SaveAndWait();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await EmployeesPage.GetToastMessage(), Is.EqualTo($"Employee {data.FirstName} {data.LastName} updated."));
            Assert.That(await Page.Locator("text=Senior QA Engineer").CountAsync(), Is.GreaterThan(0), "new position is shown");
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-EMP-004 Employee without requests is deleted after confirmation")]
    public async Task Delete_EmployeeWithoutHistory_IsRemoved()
    {
        var data = NewEmployee();
        await CreateEmployee(data);

        await EmployeesPage.OpenDelete(data.EmployeeNo);
        var buttonText = await EmployeesPage.GetDeleteButtonText();
        await EmployeesPage.ConfirmDelete();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(buttonText, Is.EqualTo("Delete"));
            Assert.That(await EmployeesPage.RowExists(data.EmployeeNo), Is.False, "employee is gone");
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-EMP-005 Employee with request history is deactivated, not deleted (confirmation page explains)")]
    public async Task Delete_EmployeeWithHistory_ExplainsDeactivation()
    {
        await EmployeesPage.OpenDelete("EMP-0004"); // Juan has requests in the seed data

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await EmployeesPage.GetDeleteWarning(), Does.Contain("deactivated"));
            Assert.That(await EmployeesPage.GetDeleteButtonText(), Is.EqualTo("Deactivate"));
        }

        await EmployeesPage.CancelDelete(); // keep the seed account active for other tests
    }

    [Test]
    [Category("regression")]
    [Description("TC-EMP-006 Required fields show errors")]
    public async Task Create_EmptyRequiredFields_ShowsErrors()
    {
        await EmployeesPage.OpenCreateForm();
        await EmployeeFormPage.ClearRequiredFields();

        await EmployeeFormPage.Save();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await EmployeeFormPage.GetFieldError("EmployeeNo"), Is.EqualTo("Employee No. is required."));
            Assert.That(await EmployeeFormPage.GetFieldError("FirstName"), Is.EqualTo("First name is required."));
            Assert.That(await EmployeeFormPage.GetFieldError("LastName"), Is.EqualTo("Last name is required."));
            Assert.That(await EmployeeFormPage.GetFieldError("Email"), Is.EqualTo("Email is required."));
            Assert.That(await EmployeeFormPage.GetFieldError("Position"), Is.EqualTo("Position is required."));
        }
    }
}
