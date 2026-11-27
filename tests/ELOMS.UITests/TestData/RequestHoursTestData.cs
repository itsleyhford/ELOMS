namespace ELOMS.UITests.TestData;

/// <summary>Boundary data for the overtime and undertime forms (CLAUDE.md §8.4).</summary>
public static class OvertimeHoursTestData
{
    /// <summary>start, end, accepted?</summary>
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return new TestCaseData("18:00", "18:00", false).SetDescription("TC-OT-002 0 hours is rejected");
            yield return new TestCaseData("18:00", "18:30", true).SetDescription("TC-OT-003 0.5 hours is accepted");
            yield return new TestCaseData("08:00", "16:00", true).SetDescription("TC-OT-004 8.0 hours is accepted");
            yield return new TestCaseData("08:00", "16:30", false).SetDescription("TC-OT-005 8.5 hours is rejected");
        }
    }
}

public static class UndertimeHoursTestData
{
    /// <summary>requested time out (shift ends 17:00), accepted?</summary>
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return new TestCaseData("17:00", false).SetDescription("TC-UT-002 0 hours (time out 5:00 PM) is rejected");
            yield return new TestCaseData("16:30", true).SetDescription("TC-UT-003 0.5 hours (time out 4:30 PM) is accepted");
            yield return new TestCaseData("13:00", true).SetDescription("TC-UT-004 4.0 hours (time out 1:00 PM) is accepted");
            yield return new TestCaseData("12:30", false).SetDescription("TC-UT-005 4.5 hours (time out 12:30 PM) is rejected");
        }
    }
}

public static class LeaveBalanceTestData
{
    /// <summary>offset from the remaining balance, accepted?</summary>
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return new TestCaseData(-1, true).SetDescription("TC-LV-003 Balance minus 1 day is accepted");
            yield return new TestCaseData(0, true).SetDescription("TC-LV-004 Exactly the balance is accepted");
            yield return new TestCaseData(1, false).SetDescription("TC-LV-005 Balance plus 1 day shows the exceeds-balance error");
        }
    }
}
