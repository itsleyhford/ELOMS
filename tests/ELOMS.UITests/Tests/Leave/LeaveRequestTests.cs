using ELOMS.UITests.TestData;

namespace ELOMS.UITests.Tests.Leave;

[TestFixture]
[NonParallelizable]
public class LeaveRequestTests : BaseTest
{
    [SetUp]
    public async Task LoginAndOpenForm()
    {
        await LoginAsEmployee();
        await LeaveRequestPage.NavigateToCreate();
    }

    [Test]
    [Category("smoke")]
    [Description("TC-LV-001 Employee submits a leave request")]
    public async Task Submit_ValidLeave_IsPending()
    {
        var reason = UniqueReason("leave");
        var monday = TestDates.RandomFutureMonday();

        await LeaveRequestPage.SubmitLeave("Vacation", monday, monday, reason);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await LeaveRequestPage.GetToastMessage(), Is.EqualTo("Leave request submitted (1 working day/s). Status: Pending."));
            Assert.That(await LeaveRequestPage.GetStatus(reason), Is.EqualTo("Pending"));
        }

        await LeaveRequestPage.Cancel(reason); // clean up so the dates stay free
    }

    [Test]
    [Category("regression")]
    [Description("TC-LV-002 Remaining balance loads by AJAX when a leave type is selected")]
    public async Task SelectLeaveType_LoadsBalanceWithAjax()
    {
        var ajaxBalance = await LeaveRequestPage.GetRemainingBalance("Vacation", DateTime.Today);

        await LeaveRequestPage.Navigate();
        var listBalance = await LeaveRequestPage.GetIndexBalance("Vacation");

        Assert.That(ajaxBalance, Is.EqualTo(listBalance), "AJAX balance should match the balance on the leave list");
    }

    [Category("regression")]
    [TestCaseSource(typeof(LeaveBalanceTestData), nameof(LeaveBalanceTestData.Cases))]
    public async Task Submit_DaysAroundBalance(int offset, bool accepted)
    {
        var monday = TestDates.RandomFutureMonday();
        var remaining = (int)await LeaveRequestPage.GetRemainingBalance("Bereavement", monday);
        var days = remaining + offset;
        Assume.That(days, Is.InRange(1, 5), "test needs a small Bereavement balance (seed: 3 days)");
        var reason = UniqueReason("balance");

        await LeaveRequestPage.SubmitLeave("Bereavement", monday, TestDates.EndForWorkingDays(monday, days), reason);

        if (accepted)
        {
            Assert.That(await LeaveRequestPage.GetToastMessage(), Does.StartWith($"Leave request submitted ({days} working day/s)"));
            await LeaveRequestPage.Cancel(reason);
        }
        else
        {
            Assert.That(await LeaveRequestPage.GetFieldError("EndDate"),
                Is.EqualTo($"Not enough leave balance. Remaining: {remaining} day(s), requested: {days} day(s)."));
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-LV-006 End date before start date shows an error")]
    public async Task Submit_EndBeforeStart_ShowsError()
    {
        var monday = TestDates.RandomFutureMonday();

        await LeaveRequestPage.SubmitLeave("Vacation", monday, monday.AddDays(-3), UniqueReason("dates"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await LeaveRequestPage.GetFieldError("EndDate"), Is.EqualTo("End date must be on or after the start date."));
            Assert.That(LeaveRequestPage.GetCurrentUrl(), Does.Contain("/LeaveRequests/Create"));
        }
    }

    [Test]
    [Category("regression")]
    [Description("TC-LV-007 Employee cancels a pending leave request")]
    public async Task Cancel_PendingLeave_IsCancelled()
    {
        var reason = UniqueReason("cancel");
        var monday = TestDates.RandomFutureMonday();
        await LeaveRequestPage.SubmitLeave("Vacation", monday, monday.AddDays(1), reason);
        await LeaveRequestPage.GetToastMessage();

        await LeaveRequestPage.Cancel(reason);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await LeaveRequestPage.GetToastMessage(), Is.EqualTo("Leave request cancelled."));
            Assert.That(await LeaveRequestPage.GetStatus(reason), Is.EqualTo("Cancelled"));
        }
    }
}
