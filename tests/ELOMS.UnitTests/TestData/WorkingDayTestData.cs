namespace ELOMS.UnitTests.TestData;

/// <summary>Boundary cases for LeaveDayCalculator (CLAUDE.md §8.4).</summary>
public static class WorkingDayTestData
{
    // Nov 2, 2026 is a Monday.
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return new TestCaseData(new DateTime(2026, 11, 4), new DateTime(2026, 11, 4)).Returns(1)
                .SetDescription("TC-UNIT-CAL-001 Same weekday counts as 1 day");
            yield return new TestCaseData(new DateTime(2026, 11, 7), new DateTime(2026, 11, 7)).Returns(0)
                .SetDescription("TC-UNIT-CAL-002 Same day on a Saturday counts as 0");
            yield return new TestCaseData(new DateTime(2026, 11, 6), new DateTime(2026, 11, 9)).Returns(2)
                .SetDescription("TC-UNIT-CAL-003 Friday to Monday skips the weekend (2 days)");
            yield return new TestCaseData(new DateTime(2026, 11, 2), new DateTime(2026, 11, 8)).Returns(5)
                .SetDescription("TC-UNIT-CAL-004 Full week Monday to Sunday is 5 days");
            yield return new TestCaseData(new DateTime(2026, 11, 2), new DateTime(2026, 11, 13)).Returns(10)
                .SetDescription("TC-UNIT-CAL-005 Two full weeks is 10 days");
            yield return new TestCaseData(new DateTime(2026, 11, 9), new DateTime(2026, 11, 6)).Returns(0)
                .SetDescription("TC-UNIT-CAL-006 End before start returns 0");
            yield return new TestCaseData(new DateTime(2026, 12, 31), new DateTime(2027, 1, 1)).Returns(2)
                .SetDescription("TC-UNIT-CAL-007 Range across the new year (Thu-Fri)");
        }
    }
}
