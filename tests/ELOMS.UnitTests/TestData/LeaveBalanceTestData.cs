namespace ELOMS.UnitTests.TestData;

/// <summary>Leave days vs. balance: balance − 1, exactly the balance, balance + 1.</summary>
public static class LeaveBalanceTestData
{
    public const decimal Remaining = 5m;

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return new TestCaseData(Remaining - 1).Returns(true).SetDescription("TC-UNIT-BAL-001 Balance minus 1 day is allowed");
            yield return new TestCaseData(Remaining).Returns(true).SetDescription("TC-UNIT-BAL-002 Exactly the balance is allowed");
            yield return new TestCaseData(Remaining + 1).Returns(false).SetDescription("TC-UNIT-BAL-003 Balance plus 1 day is rejected");
        }
    }
}
