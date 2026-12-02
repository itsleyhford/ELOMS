namespace ELOMS.Data.Services;

/// <summary>Counts how many working days (Monday to Friday) a leave covers.</summary>
public class LeaveDayCalculator
{
    /// <summary>
    /// Returns the number of working days between <paramref name="start"/> and
    /// <paramref name="end"/>, counting both dates. Saturdays and Sundays are skipped.
    /// Returns 0 when the end date is before the start date (invalid range).
    /// </summary>
    public int CountWorkingDays(DateTime start, DateTime end)
    {
        var first = start.Date;
        var last = end.Date;
        if (last < first)
        {
            return 0;
        }

        // Walk day by day. A leave is at most a few weeks long, so this simple loop
        // is fast enough and much easier to explain than a week-counting formula.
        var count = 0;
        for (var day = first; day <= last; day = day.AddDays(1))
        {
            if (day.DayOfWeek != DayOfWeek.Saturday && day.DayOfWeek != DayOfWeek.Sunday)
            {
                count++;
            }
        }
        return count;
    }
}
