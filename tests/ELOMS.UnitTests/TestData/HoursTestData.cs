namespace ELOMS.UnitTests.TestData;

/// <summary>Hour boundaries for overtime (0.5–8.0, 0.5 steps) and undertime (0.5–4.0).</summary>
public static class HoursTestData
{
    public static IEnumerable<TestCaseData> OvertimeHours
    {
        get
        {
            yield return new TestCaseData(0m).Returns(false).SetDescription("TC-UNIT-OT-001 0 hours is rejected");
            yield return new TestCaseData(0.5m).Returns(true).SetDescription("TC-UNIT-OT-002 0.5 hours (minimum) is accepted");
            yield return new TestCaseData(8.0m).Returns(true).SetDescription("TC-UNIT-OT-003 8.0 hours (maximum) is accepted");
            yield return new TestCaseData(8.5m).Returns(false).SetDescription("TC-UNIT-OT-004 8.5 hours is rejected");
            yield return new TestCaseData(1.25m).Returns(false).SetDescription("TC-UNIT-OT-005 1.25 hours is not a 0.5 step");
        }
    }

    public static IEnumerable<TestCaseData> UndertimeHours
    {
        get
        {
            yield return new TestCaseData(0m).Returns(false).SetDescription("TC-UNIT-UT-001 0 hours is rejected");
            yield return new TestCaseData(0.5m).Returns(true).SetDescription("TC-UNIT-UT-002 0.5 hours (minimum) is accepted");
            yield return new TestCaseData(4.0m).Returns(true).SetDescription("TC-UNIT-UT-003 4.0 hours (maximum) is accepted");
            yield return new TestCaseData(4.5m).Returns(false).SetDescription("TC-UNIT-UT-004 4.5 hours is rejected");
        }
    }

    /// <summary>Undertime by requested time out (shift ends 17:00): expected hours and validity.</summary>
    public static IEnumerable<TestCaseData> UndertimeTimeOuts
    {
        get
        {
            yield return new TestCaseData(new TimeSpan(17, 0, 0), 0m, false).SetDescription("TC-UNIT-UT-005 Time out 5:00 PM = 0 h, rejected");
            yield return new TestCaseData(new TimeSpan(16, 30, 0), 0.5m, true).SetDescription("TC-UNIT-UT-006 Time out 4:30 PM = 0.5 h, accepted");
            yield return new TestCaseData(new TimeSpan(13, 0, 0), 4.0m, true).SetDescription("TC-UNIT-UT-007 Time out 1:00 PM = 4.0 h, accepted");
            yield return new TestCaseData(new TimeSpan(12, 30, 0), 4.5m, false).SetDescription("TC-UNIT-UT-008 Time out 12:30 PM = 4.5 h, rejected");
        }
    }

    /// <summary>Overtime by start/end time: expected error (null = valid).</summary>
    public static IEnumerable<TestCaseData> OvertimeTimes
    {
        get
        {
            yield return new TestCaseData(new TimeSpan(18, 0, 0), new TimeSpan(18, 0, 0), false).SetDescription("TC-UNIT-OT-006 Same start and end (0 h) is rejected");
            yield return new TestCaseData(new TimeSpan(18, 0, 0), new TimeSpan(18, 30, 0), true).SetDescription("TC-UNIT-OT-007 30 minutes is accepted");
            yield return new TestCaseData(new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), true).SetDescription("TC-UNIT-OT-008 8 hours is accepted");
            yield return new TestCaseData(new TimeSpan(8, 0, 0), new TimeSpan(16, 30, 0), false).SetDescription("TC-UNIT-OT-009 8.5 hours is rejected");
            yield return new TestCaseData(new TimeSpan(20, 0, 0), new TimeSpan(18, 0, 0), false).SetDescription("TC-UNIT-OT-010 End before start is rejected");
        }
    }
}
