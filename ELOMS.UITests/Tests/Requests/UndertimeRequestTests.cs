using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Requests;

// Undertime requests as employee.juan. The shift ends at 5:00 PM, so leaving at 3:00 PM is 2 hours.
[TestFixture]
[Category("Undertime")]
public class UndertimeRequestTests : BaseTest
{
    private UndertimeRequestPage _undertime = null!;

    private static readonly DateTime UtDate = DateTime.Today.AddDays(1);
    private static readonly string Reason = $"UI test undertime {TestData.Stamp()}";
    private static readonly string EditedReason = Reason + " (edited)";

    [SetUp]
    public async Task SignInAsEmployee()
    {
        _undertime = new UndertimeRequestPage(Page);
        await LoginAsAsync(TestConfig.EmployeeUser);
    }

    [Test, Order(1), Category("smoke")]
    public async Task List_ShowsMyUndertime()
    {
        await _undertime.GoToAsync();

        var title = await _undertime.PageTitle.InnerTextAsync();
        var tableShown = await _undertime.Table.IsVisibleAsync();

        Assert.Multiple(() =>
        {
            Assert.That(title, Does.Contain("Undertime"));
            Assert.That(tableShown, Is.True);
        });
    }

    [Test, Order(2), Category("regression")]
    [TestCaseSource(typeof(TestData), nameof(TestData.InvalidUndertimeRequests))]
    public async Task InvalidInput_ShowsFieldError(string timeOut, string reason, string errorField, string expectedMessage)
    {
        await _undertime.FileUndertimeAsync(UtDate, timeOut, reason);

        var error = _undertime.ErrorFor(errorField);
        await error.Filter(new() { HasText = expectedMessage }).WaitForAsync();
        var message = await error.InnerTextAsync();

        Assert.That(message, Does.Contain(expectedMessage));
    }

    [Order(3), Category("regression")]
    [TestCase("15:00", "2.00 hour(s)")]
    [TestCase("16:30", "0.50 hour(s)")]
    [TestCase("11:00", "Time out must be from 1:00 PM to 4:30 PM")]
    public async Task Form_ShowsHoursPreview(string timeOut, string expectedPreview)
    {
        await _undertime.OpenCreateFormAsync();
        await _undertime.TimeOutInput.FillAsync(timeOut);
        await _undertime.TimeOutInput.BlurAsync();

        var preview = await _undertime.HoursPreview.InnerTextAsync();

        Assert.That(preview, Is.EqualTo(expectedPreview));
    }

    [Test, Order(4), Category("smoke")]
    public async Task ValidUndertime_IsSubmittedAsPending()
    {
        await _undertime.FileUndertimeAsync(UtDate, "15:00", Reason);

        var toast = await _undertime.ReadToastAsync();
        var status = await _undertime.StatusBadgeOf(_undertime.RowWithReason(Reason)).InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Does.Contain("Undertime request submitted (2 hours)"));
            Assert.That(status, Is.EqualTo("Pending"));
        });
    }

    [Test, Order(5), Category("regression")]
    public async Task PendingUndertime_CanBeEdited()
    {
        await _undertime.GoToAsync();
        await _undertime.EditButtonOf(_undertime.RowWithReason(Reason)).ClickAsync();
        await _undertime.ReasonInput.FillAsync(EditedReason);
        await _undertime.SaveAsync();

        var toast = await _undertime.ReadToastAsync();
        var rows = await _undertime.RowWithReason(EditedReason).CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo("Undertime request updated."));
            Assert.That(rows, Is.EqualTo(1));
        });
    }

    [Test, Order(6), Category("regression")]
    public async Task PendingUndertime_CanBeCancelled()
    {
        await _undertime.GoToAsync();
        await _undertime.CancelRequestAsync(EditedReason);

        var toast = await _undertime.ReadToastAsync();
        var status = await _undertime.StatusBadgeOf(_undertime.RowWithReason(EditedReason)).InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo("Undertime request cancelled."));
            Assert.That(status, Is.EqualTo("Cancelled"));
        });
    }
}
