using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Approvals;

// The full approval flow in ONE browser window:
//   1. employee.juan files an overtime, an undertime and two leave requests
//   2. manager.it (Juan's manager) sees them in the Approvals queue
//   3. rejecting without remarks is blocked
//   4. the overtime, undertime and one leave are approved, the other leave is rejected with remarks
//   5. approving the leave takes its day off Juan's leave balance
//   6. Juan sees the decisions in Request History
// The approved leave is filed on a random Monday 2 to 8 years ahead, so each run uses one
// Vacation day of a far-future year and the test can run again and again.
[TestFixture]
[Category("Approval")]
public class ApprovalTests : BaseTest
{
    private static readonly string Stamp = TestData.Stamp();
    private static readonly string OvertimeReason = $"UI approval overtime {Stamp}";
    private static readonly string UndertimeReason = $"UI approval undertime {Stamp}";
    private static readonly string LeaveReason = $"UI approval leave {Stamp}";
    private static readonly string ApprovedLeaveReason = $"UI approved leave {Stamp}";
    private const string RejectRemarks = "Please file this on another week.";

    // The leave that gets approved: one working day (a Monday), and Juan's Vacation balance
    // for that year as read before the approval (saved by test 1, checked by test 6).
    private static readonly DateTime ApprovedLeaveDay = TestData.RandomFarFutureMonday();
    private static decimal _vacationLeftBeforeApproval;
    private ApprovalPage _approvals = null!;

    [SetUp]
    public void CreatePageObject()
    {
        _approvals = new ApprovalPage(Page);
    }

    [Test, Order(1), Category("smoke")]
    public async Task Employee_FilesFourRequests()
    {
        await LoginAsAsync(TestConfig.EmployeeUser);

        var overtime = new OvertimeRequestPage(Page);
        await overtime.FileOvertimeAsync(DateTime.Today.AddDays(-2), "18:00", "19:30", OvertimeReason);
        var overtimeToast = await overtime.ReadToastAsync();

        var undertime = new UndertimeRequestPage(Page);
        await undertime.FileUndertimeAsync(DateTime.Today.AddDays(2), "16:00", UndertimeReason);
        var undertimeToast = await undertime.ReadToastAsync();

        var leave = new LeaveRequestPage(Page);
        var otherMonday = ApprovedLeaveDay.AddDays(7);      // a different week, so the two leaves never overlap
        await leave.FileLeaveAsync("Vacation", otherMonday, otherMonday, LeaveReason);
        var leaveToast = await leave.ReadToastAsync();

        await leave.FileLeaveAsync("Vacation", ApprovedLeaveDay, ApprovedLeaveDay, ApprovedLeaveReason);
        var approvedLeaveToast = await leave.ReadToastAsync();
        _vacationLeftBeforeApproval = await leave.ReadRemainingBalanceAsync("Vacation", ApprovedLeaveDay);

        Assert.Multiple(() =>
        {
            Assert.That(approvedLeaveToast, Does.Contain("Leave request submitted (1 working day/s)"));
            Assert.That(overtimeToast, Does.Contain("Overtime request submitted"));
            Assert.That(undertimeToast, Does.Contain("Undertime request submitted"));
            Assert.That(leaveToast, Does.Contain("Leave request submitted"));
        });
    }

    [Test, Order(2), Category("smoke")]
    public async Task Manager_SeesTheRequestsInTheQueue()
    {
        await LoginAsAsync(TestConfig.ManagerUser);

        await _approvals.SearchAsync(Stamp);
        var rows = await _approvals.Rows.CountAsync();
        var employees = await _approvals.EmployeeNames.AllInnerTextsAsync();
        var statuses = await _approvals.Rows.Locator("[data-test=status-badge]").AllInnerTextsAsync();

        Assert.Multiple(() =>
        {
            Assert.That(rows, Is.EqualTo(4), "Overtime + undertime + 2 leave requests");
            Assert.That(employees, Has.All.EqualTo(TestConfig.EmployeeFullName));
            Assert.That(statuses, Has.All.EqualTo("Pending"));
        });
    }

    // Rule: a manager never sees their own requests in the queue.
    [Test, Order(3), Category("regression")]
    public async Task Manager_DoesNotSeeOwnRequests()
    {
        await LoginAsAsync(TestConfig.ManagerUser);
        await _approvals.GoToAsync();

        var employees = await _approvals.EmployeeNames.AllInnerTextsAsync();

        Assert.That(employees, Has.None.EqualTo(TestConfig.ManagerFullName));
    }

    [Test, Order(4), Category("regression")]
    public async Task Reject_WithoutRemarks_ShowsError()
    {
        await LoginAsAsync(TestConfig.ManagerUser);
        await _approvals.SearchAsync(LeaveReason);

        await _approvals.RejectAsync(LeaveReason, "");
        var row = _approvals.RowWithReason(LeaveReason);
        var error = await _approvals.ErrorOf(row).InnerTextAsync();
        var status = await _approvals.StatusOf(row).InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(error, Is.EqualTo("Remarks are required when rejecting a request."));
            Assert.That(status, Is.EqualTo("Pending"), "Nothing changes without remarks");
        });
    }

    // [TestCase] runs once for the overtime and once for the undertime request.
    [Order(5), Category("smoke")]
    [TestCase("overtime")]
    [TestCase("undertime")]
    public async Task Approve_ChangesStatusToApproved(string which)
    {
        var reason = which == "overtime" ? OvertimeReason : UndertimeReason;
        await LoginAsAsync(TestConfig.ManagerUser);
        await _approvals.SearchAsync(reason);

        await _approvals.ApproveAsync(reason, "Approved by UI test");
        var row = _approvals.RowWithReason(reason);
        var status = await _approvals.StatusOf(row).InnerTextAsync();
        var result = await _approvals.ResultOf(row).InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(status, Is.EqualTo("Approved"));
            Assert.That(result, Does.Contain("By " + TestConfig.ManagerFullName));
        });
    }

    // Business rule: approving a leave deducts its working days from the employee's balance.
    [Test, Order(6), Category("smoke")]
    public async Task ApproveLeave_DeductsTheDaysFromTheBalance()
    {
        await LoginAsAsync(TestConfig.ManagerUser);
        await _approvals.SearchAsync(ApprovedLeaveReason);

        await _approvals.ApproveAsync(ApprovedLeaveReason, "Enjoy your day off");
        var status = await _approvals.StatusOf(_approvals.RowWithReason(ApprovedLeaveReason)).InnerTextAsync();

        await LoginAsAsync(TestConfig.EmployeeUser);
        var leave = new LeaveRequestPage(Page);
        var vacationLeftAfter = await leave.ReadRemainingBalanceAsync("Vacation", ApprovedLeaveDay);

        Assert.Multiple(() =>
        {
            Assert.That(status, Is.EqualTo("Approved"));
            Assert.That(vacationLeftAfter, Is.EqualTo(_vacationLeftBeforeApproval - 1),
                "One working day should be taken off the Vacation balance");
        });
    }

    [Test, Order(7), Category("smoke")]
    public async Task Reject_WithRemarks_ChangesStatusToRejected()
    {
        await LoginAsAsync(TestConfig.ManagerUser);
        await _approvals.SearchAsync(LeaveReason);

        await _approvals.RejectAsync(LeaveReason, RejectRemarks);
        var row = _approvals.RowWithReason(LeaveReason);
        await _approvals.ResultOf(row).Filter(new() { HasText = "By" }).WaitForAsync();
        var status = await _approvals.StatusOf(row).InnerTextAsync();

        Assert.That(status, Is.EqualTo("Rejected"));
    }

    [Test, Order(8), Category("regression")]
    public async Task ProcessedRequests_LeaveTheQueue()
    {
        await LoginAsAsync(TestConfig.ManagerUser);

        await _approvals.SearchAsync(Stamp);
        var rows = await _approvals.Rows.CountAsync();
        var empty = await _approvals.EmptyRow.IsVisibleAsync();

        Assert.Multiple(() =>
        {
            Assert.That(rows, Is.EqualTo(0));
            Assert.That(empty, Is.True, "The 'No pending requests' row shows");
        });
    }

    [Test, Order(9), Category("regression")]
    public async Task Employee_SeesTheDecisionsInHistory()
    {
        await LoginAsAsync(TestConfig.EmployeeUser);
        var history = new RequestHistoryPage(Page);

        await history.FilterAsync(search: Stamp);
        var overtimeStatus = await history.StatusOf(history.RowWithReason(OvertimeReason)).InnerTextAsync();
        var undertimeStatus = await history.StatusOf(history.RowWithReason(UndertimeReason)).InnerTextAsync();
        var leaveRow = history.RowWithReason(LeaveReason);
        var leaveStatus = await history.StatusOf(leaveRow).InnerTextAsync();
        var processedBy = await history.ProcessedByOf(leaveRow).InnerTextAsync();
        var approvedLeaveStatus = await history.StatusOf(history.RowWithReason(ApprovedLeaveReason)).InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(overtimeStatus, Is.EqualTo("Approved"));
            Assert.That(undertimeStatus, Is.EqualTo("Approved"));
            Assert.That(leaveStatus, Is.EqualTo("Rejected"));
            Assert.That(approvedLeaveStatus, Is.EqualTo("Approved"));
            Assert.That(processedBy, Is.EqualTo(TestConfig.ManagerFullName));
        });
    }

    [Test, Order(10), Category("regression")]
    public async Task RejectedLeave_ShowsRemarksAndTimeline()
    {
        await LoginAsAsync(TestConfig.EmployeeUser);
        var history = new RequestHistoryPage(Page);
        await history.FilterAsync(search: LeaveReason);

        await history.DetailsButtonOf(history.RowWithReason(LeaveReason)).ClickAsync();
        var actions = await history.TimelineActions.AllInnerTextsAsync();
        var pageText = await Page.Locator("main").InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(actions, Does.Contain("Submitted"));
            Assert.That(actions, Does.Contain("Rejected"));
            Assert.That(pageText, Does.Contain(RejectRemarks));
        });
    }
}
