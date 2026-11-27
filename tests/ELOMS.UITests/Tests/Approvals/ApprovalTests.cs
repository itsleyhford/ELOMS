using ELOMS.UITests.TestData;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Approvals;

/// <summary>Each test: the employee files a request, then the IT manager processes it.</summary>
[TestFixture]
[NonParallelizable]
public class ApprovalTests : BaseTest
{
    [SetUp]
    public async Task LoginAsEmployeeFirst()
    {
        await LoginAsEmployee();
    }

    private async Task<string> FileOvertimeAndOpenApprovals(string reason)
    {
        await OvertimeRequestPage.NavigateToCreate();
        await OvertimeRequestPage.SubmitOvertime(DateTime.Today, "18:00", "20:00", reason);
        await OvertimeRequestPage.GetToastMessage();
        await SwitchUser(TestConfig.ManagerUser);
        await ApprovalsPage.Navigate();
        return await ApprovalsPage.GetRequestKeyByReason(reason);
    }

    [Test]
    [Category("smoke")]
    [Description("TC-APR-001 Manager approves a request; status becomes Approved without reloading")]
    public async Task Manager_ApprovesRequest_StatusIsApproved()
    {
        var key = await FileOvertimeAndOpenApprovals(UniqueReason("approve"));

        await ApprovalsPage.Approve(key);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await ApprovalsPage.GetStatus(key), Is.EqualTo("Approved"));
            Assert.That(await ApprovalsPage.GetRowResult(key), Does.Contain(TestConfig.ManagerFullName));
            Assert.That(ApprovalsPage.GetCurrentUrl(), Does.EndWith("/Approvals"), "page was not reloaded");
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-APR-002 Rejecting without remarks shows an error and keeps the request pending")]
    public async Task Manager_RejectsWithoutRemarks_ShowsError()
    {
        var key = await FileOvertimeAndOpenApprovals(UniqueReason("noremarks"));

        await ApprovalsPage.RejectWithoutRemarks(key);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await ApprovalsPage.GetRowError(key), Is.EqualTo("Remarks are required when rejecting a request."));
            Assert.That(await ApprovalsPage.GetStatus(key), Is.EqualTo("Pending"));
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-APR-003 Manager rejects a leave request with remarks")]
    public async Task Manager_RejectsLeaveWithRemarks_StatusIsRejected()
    {
        var reason = UniqueReason("reject");
        var monday = TestDates.RandomFutureMonday();
        await LeaveRequestPage.NavigateToCreate();
        await LeaveRequestPage.SubmitLeave("Vacation", monday, monday, reason);
        await LeaveRequestPage.GetToastMessage();
        await SwitchUser(TestConfig.ManagerUser);
        await ApprovalsPage.Navigate();
        var key = await ApprovalsPage.GetRequestKeyByReason(reason);

        await ApprovalsPage.Reject(key, "Team is short-staffed that week.");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(key, Does.StartWith("Leave-"));
            Assert.That(await ApprovalsPage.GetStatus(key), Is.EqualTo("Rejected"));
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-APR-004 A manager's own requests are not in their approval queue")]
    public async Task Manager_DoesNotSeeOwnRequest()
    {
        var reason = UniqueReason("own");
        await SwitchUser(TestConfig.ManagerUser);
        await OvertimeRequestPage.NavigateToCreate();
        await OvertimeRequestPage.SubmitOvertime(DateTime.Today, "18:00", "19:00", reason);
        await OvertimeRequestPage.GetToastMessage();

        await ApprovalsPage.Navigate();

        Assert.That(await ApprovalsPage.HasRequestWithReason(reason), Is.False);
    }
}
