using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Requests;

// Leave requests as employee.juan, in ONE browser window and in this order:
// list + balances, wrong inputs, live balance/day count, file a leave, the overlap rule,
// edit it, cancel it. Each run files on a random future week so runs do not collide.
[TestFixture]
[Category("Leave")]
public class LeaveRequestTests : BaseTest
{
    private LeaveRequestPage _leave = null!;

    // The leave filed in test 4 (used by tests 5 to 8).
    private static readonly DateTime Start = TestData.RandomFutureMonday();
    private static readonly DateTime End = Start.AddDays(1);              // Monday + Tuesday = 2 working days
    private static readonly string Reason = $"UI test vacation {TestData.Stamp()}";
    private static readonly string EditedReason = Reason + " (edited)";

    [SetUp]
    public async Task SignInAsEmployee()
    {
        _leave = new LeaveRequestPage(Page);
        await LoginAsAsync(TestConfig.EmployeeUser);
    }

    [Test, Order(1), Category("smoke")]
    public async Task List_ShowsBalancesAndMyRequests()
    {
        await _leave.GoToAsync();

        var title = await _leave.PageTitle.InnerTextAsync();
        var balanceCards = await _leave.BalanceCards.CountAsync();
        var vacationCard = await _leave.BalanceCard("Vacation").CountAsync();
        var createButton = await _leave.CreateButton.IsVisibleAsync();

        Assert.Multiple(() =>
        {
            Assert.That(title, Is.EqualTo("My Leave Requests"));
            Assert.That(balanceCards, Is.GreaterThanOrEqualTo(5), "One card per leave type (5 are seeded)");
            Assert.That(vacationCard, Is.EqualTo(1));
            Assert.That(createButton, Is.True);
        });
    }

    [Order(2), Category("regression")]
    [TestCaseSource(typeof(TestData), nameof(TestData.InvalidLeaveRequests))]
    public async Task InvalidInput_ShowsFieldError(string leaveType, string countFrom, int startOffset, int endOffset,
        string reason, string errorField, string expectedMessage)
    {
        // The dates are counted from a random future Monday, or from today.
        var baseDate = countFrom == "today" ? DateTime.Today : TestData.RandomFutureMonday();
        await _leave.FileLeaveAsync(leaveType, baseDate.AddDays(startOffset), baseDate.AddDays(endOffset), reason);

        var error = _leave.ErrorFor(errorField);
        await error.Filter(new() { HasText = expectedMessage }).WaitForAsync();
        var message = await error.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(message, Does.Contain(expectedMessage));
            Assert.That(Page.Url, Does.Contain("/LeaveRequest/Create"), "Should stay on the form");
        });
    }

    // The form fetches the remaining balance with AJAX and counts the working days live.
    [Test, Order(3), Category("regression")]
    public async Task Form_ShowsBalanceAndWorkingDays()
    {
        await _leave.OpenCreateFormAsync();
        await _leave.FillFormAsync("Vacation", Start, Start.AddDays(4), "Checking the live preview");

        await _leave.BalanceRemaining.WaitForAsync();
        var balanceText = await _leave.BalanceBox.InnerTextAsync();
        var days = await _leave.WorkingDaysBox.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(balanceText, Does.Contain("day(s) left"));
            Assert.That(days, Is.EqualTo("5 day(s)"), "Monday to Friday = 5 working days");
        });
    }

    [Test, Order(4), Category("smoke")]
    public async Task ValidLeave_IsSubmittedAsPending()
    {
        await _leave.FileLeaveAsync("Vacation", Start, End, Reason);

        var toast = await _leave.ReadToastAsync();
        var row = _leave.RowWithReason(Reason);
        var status = await _leave.StatusBadgeOf(row).InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Does.Contain("Leave request submitted (2 working day/s)"));
            Assert.That(status, Is.EqualTo("Pending"));
        });
    }

    [Test, Order(5), Category("regression")]
    public async Task OverlappingLeave_IsRejected()
    {
        await _leave.FileLeaveAsync("Vacation", Start, End, "Same dates again");

        var error = await _leave.ErrorFor("StartDate").InnerTextAsync();

        Assert.That(error, Does.Contain("overlaps these dates"));
    }

    [Test, Order(6), Category("regression")]
    public async Task PendingLeave_CanBeEdited()
    {
        await _leave.GoToAsync();
        await _leave.EditButtonOf(_leave.RowWithReason(Reason)).ClickAsync();
        await _leave.ReasonInput.FillAsync(EditedReason);
        await _leave.SaveAsync();

        var toast = await _leave.ReadToastAsync();
        var rows = await _leave.RowWithReason(EditedReason).CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo("Leave request updated."));
            Assert.That(rows, Is.EqualTo(1));
        });
    }

    [Test, Order(7), Category("regression")]
    public async Task PendingLeave_CanBeCancelled()
    {
        await _leave.GoToAsync();
        await _leave.CancelRequestAsync(EditedReason);

        var toast = await _leave.ReadToastAsync();
        var row = _leave.RowWithReason(EditedReason);
        var status = await _leave.StatusBadgeOf(row).InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Is.EqualTo("Leave request cancelled."));
            Assert.That(status, Is.EqualTo("Cancelled"));
        });
    }

    [Test, Order(8), Category("regression")]
    public async Task CancelledLeave_HasNoEditOrCancelButtons()
    {
        await _leave.GoToAsync();
        var row = _leave.RowWithReason(EditedReason);

        var editButtons = await _leave.EditButtonOf(row).CountAsync();
        var cancelButtons = await _leave.CancelButtonOf(row).CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(editButtons, Is.EqualTo(0));
            Assert.That(cancelButtons, Is.EqualTo(0));
        });
    }

    [Test, Order(9), Category("regression")]
    public async Task FilterByStatus_ShowsOnlyThatStatus()
    {
        await _leave.GoToAsync();
        await _leave.FilterByStatusAsync("Cancelled");

        var statuses = await _leave.ReadAllStatusesAsync();

        Assert.Multiple(() =>
        {
            Assert.That(statuses, Is.Not.Empty);
            Assert.That(statuses, Has.All.EqualTo("Cancelled"));
        });
    }
}
