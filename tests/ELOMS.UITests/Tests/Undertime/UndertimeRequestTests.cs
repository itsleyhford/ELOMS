using ELOMS.UITests.TestData;

namespace ELOMS.UITests.Tests.Undertime;

[TestFixture]
[NonParallelizable]
public class UndertimeRequestTests : BaseTest
{
    [SetUp]
    public async Task LoginAndOpenForm()
    {
        await LoginAsEmployee();
        await UndertimeRequestPage.NavigateToCreate();
    }

    [Test]
    [Category("smoke")]
    [Description("TC-UT-001 Employee submits an undertime request")]
    public async Task Submit_ValidUndertime_IsPending()
    {
        var reason = UniqueReason("ut");

        await UndertimeRequestPage.SubmitUndertime(DateTime.Today, "15:30", reason);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await UndertimeRequestPage.GetToastMessage(), Is.EqualTo("Undertime request submitted (1.5 hours). Status: Pending."));
            Assert.That(await UndertimeRequestPage.GetStatus(reason), Is.EqualTo("Pending"));
        }
    }

    [Category("regression")]
    [TestCaseSource(typeof(UndertimeHoursTestData), nameof(UndertimeHoursTestData.Cases))]
    public async Task Submit_HourBoundaries(string timeOut, bool accepted)
    {
        await UndertimeRequestPage.SubmitUndertime(DateTime.Today, timeOut, UniqueReason("uthours"));

        if (accepted)
        {
            Assert.That(await UndertimeRequestPage.GetToastMessage(), Does.StartWith("Undertime request submitted"));
        }
        else
        {
            Assert.That(await UndertimeRequestPage.GetFieldError("RequestedTimeOut"), Does.StartWith("Undertime must be between 0.5 and 4.0 hours"));
        }
    }
}
