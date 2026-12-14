using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Requests;

// Overtime requests as employee.juan: wrong inputs, live hours preview, file, edit, cancel.
[TestFixture]
[Category("Overtime")]
public class OvertimeRequestTests : BaseTest
{
    private OvertimeRequestPage _overtime = null!;

    private static readonly DateTime OtDate = DateTime.Today.AddDays(-1);
    private static readonly string Reason = $"UI test overtime {TestData.Stamp()}";
    private static readonly string EditedReason = Reason + " (edited)";

    [SetUp]
    public async Task SignInAsEmployee()
    {
        _overtime = new OvertimeRequestPage(Page);
        await LoginAsAsync(TestConfig.EmployeeUser);
    }

    [Test, Order(1), Category("smoke")]
    public async Task List_ShowsMyOvertime()
    {
        await _overtime.GoToAsync();

        var title = await _overtime.PageTitle.InnerTextAsync();
        var tableShown = await _overtime.Table.IsVisibleAsync();

        Assert.Multiple(() =>
        {
            Assert.That(title, Does.Contain("Overtime"));
            Assert.That(tableShown, Is.True);
        });
    }

    [Test, Order(2), Category("regression")]
    [TestCaseSource(typeof(TestData), nameof(TestData.InvalidOvertimeRequests))]
    public async Task InvalidInput_ShowsFieldError(string start, string end, string reason, string errorField, string expectedMessage)
    {
        await _overtime.FileOvertimeAsync(OtDate, start, end, reason);

        var error = _overtime.ErrorFor(errorField);
        await error.Filter(new() { HasText = expectedMessage }).WaitForAsync();
        var message = await error.InnerTextAsync();

        Assert.That(message, Does.Contain(expectedMessage));
    }

    [Test, Order(3), Category("regression")]
    public async Task OvertimeDate_MoreThan30DaysAgo_ShowsError()
    {
        await _overtime.FileOvertimeAsync(DateTime.Today.AddDays(-45), "18:00", "20:00", "Late filing test");

        var message = await _overtime.ErrorFor("OtDate").InnerTextAsync();

        Assert.That(message, Does.Contain("cannot be more than 30 days in the past"));
    }

    // [TestCase] rows: start, end, what the live preview should say.
    [Order(4), Category("regression")]
    [TestCase("18:00", "20:30", "2.5 hour(s)")]
    [TestCase("18:00", "18:45", "0.75 hour(s): use 30-minute steps")]
    [TestCase("20:00", "18:00", "End must be after start")]
    public async Task Form_ShowsHoursPreview(string start, string end, string expectedPreview)
    {
        await _overtime.OpenCreateFormAsync();
        await _overtime.StartTimeInput.FillAsync(start);
        await _overtime.EndTimeInput.FillAsync(end);
        await _overtime.EndTimeInput.BlurAsync();

        var preview = await _overtime.HoursPreview.InnerTextAsync();

        Assert.That(preview, Is.EqualTo(expectedPreview));
    }

    [Test, Order(5), Category("smoke")]
    public async Task ValidOvertime_IsSubmittedAsPending()
    {
        await _overtime.FileOvertimeAsync(OtDate, "18:00", "20:00", Reason);

        var toast = await _overtime.ReadToastAsync();
        var row = _overtime.RowWithReason(Reason);
        var status = await _overtime.StatusBadgeOf(row).InnerTextAsync();
        var hours = await _overtime.HoursOf(row).InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Does.Contain("Overtime request submitted (2.0 hours)"));
            Assert.That(status, Is.EqualTo("Pending"));
            Assert.That(hours, Is.EqualTo("2.0"));
        });
    }

    [Test, Order(6), Category("regression")]
    public async Task PendingOvertime_CanBeEdited()
    {
        await _overtime.GoToAsync();
        await _overtime.EditButtonOf(_overtime.RowWithReason(Reason)).ClickAsync();
        await _overtime.EndTimeInput.FillAsync("21:00");
        await _overtime.ReasonInput.FillAsync(EditedReason);
        await _overtime.SaveAsync();

        var toast = await _overtime.ReadToastAsync();
        var hours = await _overtime.HoursOf(_overtime.RowWithReason(EditedReason)).InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo("Overtime request updated."));
            Assert.That(hours, Is.EqualTo("3.0"), "18:00 to 21:00 = 3 hours");
        });
    }

    [Test, Order(7), Category("regression")]
    public async Task PendingOvertime_CanBeCancelled()
    {
        await _overtime.GoToAsync();
        await _overtime.CancelRequestAsync(EditedReason);

        var toast = await _overtime.ReadToastAsync();
        var status = await _overtime.StatusBadgeOf(_overtime.RowWithReason(EditedReason)).InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo("Overtime request cancelled."));
            Assert.That(status, Is.EqualTo("Cancelled"));
        });
    }
}
