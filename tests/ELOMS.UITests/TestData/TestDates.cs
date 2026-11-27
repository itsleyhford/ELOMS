namespace ELOMS.UITests.TestData;

/// <summary>
/// Dates for leave tests. Each test picks a random future week so its leave never overlaps
/// a leave from another test or an earlier run (business rule 4).
/// </summary>
public static class TestDates
{
    public static string Format(DateTime date) => date.ToString("yyyy-MM-dd");

    /// <summary>A Monday between 4 and 50 weeks from today.</summary>
    public static DateTime RandomFutureMonday()
    {
        var today = DateTime.Today;
        var daysToMonday = ((int)DayOfWeek.Monday - (int)today.DayOfWeek + 7) % 7;
        if (daysToMonday == 0) daysToMonday = 7;
        return today.AddDays(daysToMonday + 7 * Random.Shared.Next(4, 50));
    }

    /// <summary>The date that makes [monday, end] contain exactly <paramref name="workingDays"/> weekdays (max 5).</summary>
    public static DateTime EndForWorkingDays(DateTime monday, int workingDays) => monday.AddDays(workingDays - 1);
}
