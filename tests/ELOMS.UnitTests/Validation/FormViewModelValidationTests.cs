using ELOMS.Web.ViewModels;

namespace ELOMS.UnitTests.Validation;

[TestFixture]
[Category("unit")]
public class FormViewModelValidationTests
{
    private static EmployeeFormViewModel ValidEmployee() => new()
    {
        EmployeeNo = "EMP-0100", FirstName = "Test", LastName = "User", Email = "test.user@eloms.test",
        ContactNo = "09171234567", Position = "Developer", DateHired = DateTime.Today.AddYears(-1), DepartmentId = 1
    };

    [Test]
    [Description("TC-UNIT-VAL-004 A complete employee form has no errors")]
    public void Employee_Valid_HasNoErrors()
    {
        Assert.That(ModelValidationHelper.Validate(ValidEmployee()), Is.Empty);
    }

    [TestCase(nameof(EmployeeFormViewModel.EmployeeNo))]
    [TestCase(nameof(EmployeeFormViewModel.FirstName))]
    [TestCase(nameof(EmployeeFormViewModel.LastName))]
    [TestCase(nameof(EmployeeFormViewModel.Email))]
    [TestCase(nameof(EmployeeFormViewModel.Position))]
    [Description("TC-UNIT-VAL-005 Required employee fields")]
    public void Employee_MissingRequiredField_HasError(string field)
    {
        var model = ValidEmployee();
        typeof(EmployeeFormViewModel).GetProperty(field)!.SetValue(model, "");

        Assert.That(ModelValidationHelper.Validate(model).HasErrorFor(field), Is.True, $"{field} should be required");
    }

    [TestCase("not-an-email", false)]
    [TestCase("juan@eloms.test", true)]
    [Description("TC-UNIT-VAL-006 Email format")]
    public void Employee_EmailFormat(string email, bool expectedValid)
    {
        var model = ValidEmployee();
        model.Email = email;

        Assert.That(ModelValidationHelper.Validate(model).HasErrorFor("Email"), Is.EqualTo(!expectedValid));
    }

    [Test]
    [Description("TC-UNIT-VAL-007 Date hired cannot be in the future")]
    public void Employee_FutureDateHired_HasError()
    {
        var model = ValidEmployee();
        model.DateHired = DateTime.Today.AddDays(1);

        Assert.That(ModelValidationHelper.Validate(model).HasErrorFor("DateHired"), Is.True);
    }

    [Test]
    [Description("TC-UNIT-VAL-008 Leave end date before start date (IValidatableObject)")]
    public void LeaveForm_EndBeforeStart_HasEndDateError()
    {
        var model = new LeaveRequestFormViewModel
        {
            LeaveTypeId = 1, StartDate = new DateTime(2026, 12, 4), EndDate = new DateTime(2026, 12, 3), Reason = "Family event"
        };

        var errors = ModelValidationHelper.Validate(model);

        Assert.That(errors.Single().ErrorMessage, Is.EqualTo("End date must be on or after the start date."));
    }

    [Test]
    [Description("TC-UNIT-VAL-009 Leave reason shorter than 5 characters")]
    public void LeaveForm_ShortReason_HasError()
    {
        var model = new LeaveRequestFormViewModel { LeaveTypeId = 1, StartDate = DateTime.Today, EndDate = DateTime.Today, Reason = "abc" };

        Assert.That(ModelValidationHelper.Validate(model).HasErrorFor("Reason"), Is.True);
    }

    [Test]
    [Description("TC-UNIT-VAL-010 Overtime end time must be after start time")]
    public void OvertimeForm_EndNotAfterStart_HasError()
    {
        var model = new OvertimeRequestFormViewModel
        {
            OtDate = DateTime.Today, StartTime = new TimeSpan(18, 0, 0), EndTime = new TimeSpan(18, 0, 0), Reason = "Deployment"
        };

        Assert.That(ModelValidationHelper.Validate(model).HasErrorFor("EndTime"), Is.True);
    }

    [Test]
    [Description("TC-UNIT-VAL-011 Undertime date older than 30 days is rejected")]
    public void UndertimeForm_OldDate_HasError()
    {
        var model = new UndertimeRequestFormViewModel { UtDate = DateTime.Today.AddDays(-31), RequestedTimeOut = new TimeSpan(16, 0, 0), Reason = "Errand" };

        Assert.That(ModelValidationHelper.Validate(model).HasErrorFor("UtDate"), Is.True);
    }
}
