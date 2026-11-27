using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Tracking;

[TestFixture]
[NonParallelizable]
public class RequestHistoryTests : BaseTest
{
    [SetUp]
    public async Task LoginAsEmployeeFirst()
    {
        await LoginAsEmployee();
    }

    [Test]
    [Category("regression")]
    [Description("TC-TRK-001 History shows a processed request with approver and date")]
    public async Task History_ShowsApprovedRequestWithApproverAndDate()
    {
        var reason = UniqueReason("history");
        await UndertimeRequestPage.NavigateToCreate();
        await UndertimeRequestPage.SubmitUndertime(DateTime.Today, "16:00", reason);
        await UndertimeRequestPage.GetToastMessage();
        await SwitchUser(TestConfig.ManagerUser);
        await ApprovalsPage.Navigate();
        await ApprovalsPage.Approve(await ApprovalsPage.GetRequestKeyByReason(reason));

        await SwitchUser(TestConfig.EmployeeUser);
        await RequestHistoryPage.Navigate();
        await RequestHistoryPage.Search(reason);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await RequestHistoryPage.GetStatus(reason), Is.EqualTo("Approved"));
            Assert.That(await RequestHistoryPage.GetProcessedBy(reason), Is.EqualTo(TestConfig.ManagerFullName));
            Assert.That(await RequestHistoryPage.GetProcessedAt(reason),
                Does.StartWith(DateTime.Today.ToString("MMM d, yyyy", System.Globalization.CultureInfo.InvariantCulture)));
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-TRK-002 Request timeline lists every status change")]
    public async Task Timeline_ListsSubmittedAndRejected()
    {
        var reason = UniqueReason("timeline");
        await OvertimeRequestPage.NavigateToCreate();
        await OvertimeRequestPage.SubmitOvertime(DateTime.Today, "17:00", "18:00", reason);
        await OvertimeRequestPage.GetToastMessage();
        await SwitchUser(TestConfig.ManagerUser);
        await ApprovalsPage.Navigate();
        await ApprovalsPage.Reject(await ApprovalsPage.GetRequestKeyByReason(reason), "Not needed this week");

        await RequestHistoryPage.Navigate();
        await RequestHistoryPage.Search(reason);
        await RequestHistoryPage.OpenTimeline(reason);

        Assert.That(await RequestHistoryPage.GetTimelineActions(), Is.EqualTo(new[] { "Submitted", "Rejected" }));
    }
}
