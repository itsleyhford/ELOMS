using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Approvals;

// The full approval flow in ONE browser window:
//   1. employee.juan files an overtime, an undertime and a leave request
//   2. manager.it (Juan's manager) sees them in the Approvals queue
//   3. rejecting without remarks is blocked
//   4. the overtime and undertime are approved, the leave is rejected with remarks
//   5. Juan sees the decisions in Request History
// Approving overtime/undertime does not use up leave balance, so the test can run again and again.
[TestFixture]
[Category("Approval")]
public class ApprovalTests : BaseTest
{
    private static readonly string Stamp = TestData.Stamp();
    private static readonly string OvertimeReason = $"UI approval overtime {Stamp}";
    private static readonly string UndertimeReason = $"UI approval undertime {Stamp}";
    private static readonly string LeaveReason = $"UI approval leave {Stamp}";
    private const string RejectRemarks = "Please file this on another week.";

    private ApprovalPage _approvals = null!;

    [SetUp]
    public void CreatePageObject()
    {
        _approvals = new ApprovalPage(Page);
    }

    [Test, Order(1), Category("smoke")]
    public async Task Employee_FilesThreeRequests()
    {
        await LoginAsAsync(TestConfig.EmployeeUser);

        var overtime = new OvertimeRequestPage(Page);
        await overtime.FileOvertimeAsync(DateTime.Today.AddDays(-2), "18:00", "19:30", OvertimeReason);
        var overtimeToast = await overtime.ReadToastAsync();

        var undertime = new UndertimeRequestPage(Page);
        await undertime.FileUndertimeAsync(DateTime.Today.AddDays(2), "16:00", UndertimeReason);
        var undertimeToast = await undertime.ReadToastAsync();

        var leave = new LeaveRequestPage(Page);
        var monday = TestData.RandomFutureMonday();
        await leave.FileLeaveAsync("Vacation", monday, monday, LeaveReason);
        var leaveToast = await leave.ReadToastAsync();

        Assert.Multiple(() =>
        {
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
            Assert.That(rows, Is.EqualTo(3), "Overtime + undertime + leave");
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

    [Test, Order(6), Category("smoke")]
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

    [Test, Order(7), Category("regression")]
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

    [Test, Order(8), Category("regression")]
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

        Assert.Multiple(() =>
        {
            Assert.That(overtimeStatus, Is.EqualTo("Approved"));
            Assert.That(undertimeStatus, Is.EqualTo("Approved"));
            Assert.That(leaveStatus, Is.EqualTo("Rejected"));
            Assert.That(processedBy, Is.EqualTo(TestConfig.ManagerFullName));
        });
    }

    [Test, Order(9), Category("regression")]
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
