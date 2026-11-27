using ELOMS.UITests.TestData;

namespace ELOMS.UITests.Tests.Overtime;

[TestFixture]
[NonParallelizable]
public class OvertimeRequestTests : BaseTest
{
    [SetUp]
    public async Task LoginAndOpenForm()
    {
        await LoginAsEmployee();
        await OvertimeRequestPage.NavigateToCreate();
    }

    [Test]
    [Category("smoke")]
    [Description("TC-OT-001 Employee submits an overtime request")]
    public async Task Submit_ValidOvertime_IsPending()
    {
        var reason = UniqueReason("ot");

        await OvertimeRequestPage.SubmitOvertime(DateTime.Today, "17:00", "19:30", reason);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await OvertimeRequestPage.GetToastMessage(), Is.EqualTo("Overtime request submitted (2.5 hours). Status: Pending."));
            Assert.That(await OvertimeRequestPage.GetStatus(reason), Is.EqualTo("Pending"));
            Assert.That(await OvertimeRequestPage.GetHours(reason), Is.EqualTo("2.5"));
        }
    }

    [Category("regression")]
    [TestCaseSource(typeof(OvertimeHoursTestData), nameof(OvertimeHoursTestData.Cases))]
    public async Task Submit_HourBoundaries(string start, string end, bool accepted)
    {
        await OvertimeRequestPage.SubmitOvertime(DateTime.Today, start, end, UniqueReason("othours"));

        if (accepted)
        {
            Assert.That(await OvertimeRequestPage.GetToastMessage(), Does.StartWith("Overtime request submitted"));
        }
        else
        {
            Assert.That(await OvertimeRequestPage.GetFieldError("EndTime"),
                Is.EqualTo("End time must be after start time.").Or.EqualTo("Overtime must be between 0.5 and 8.0 hours."));
        }
    }
}
