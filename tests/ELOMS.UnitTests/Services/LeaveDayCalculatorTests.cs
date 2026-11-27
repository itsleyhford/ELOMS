using ELOMS.UnitTests.TestData;
using ELOMS.Web.Services;

namespace ELOMS.UnitTests.Services;

[TestFixture]
[Category("unit")]
public class LeaveDayCalculatorTests
{
    private LeaveDayCalculator _calculator = null!;

    [SetUp]
    public void SetUp()
    {
        _calculator = new LeaveDayCalculator();
    }

    [TestCaseSource(typeof(WorkingDayTestData), nameof(WorkingDayTestData.Cases))]
    public int CountWorkingDays_ReturnsExpectedDays(DateTime start, DateTime end)
    {
        return _calculator.CountWorkingDays(start, end);
    }

    [Test]
    [Description("TC-UNIT-CAL-008 Time of day is ignored")]
    public void CountWorkingDays_IgnoresTimeOfDay()
    {
        var days = _calculator.CountWorkingDays(new DateTime(2026, 11, 2, 23, 59, 0), new DateTime(2026, 11, 3, 0, 1, 0));

        Assert.That(days, Is.EqualTo(2), "Monday 23:59 to Tuesday 00:01 should count as 2 working days");
    }
}
