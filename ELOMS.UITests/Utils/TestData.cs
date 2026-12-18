namespace ELOMS.UITests.Utils;

/// <summary>
/// Test data used by the tests. The lists below feed [TestCaseSource]: NUnit runs the test
/// once for every row, so one test method checks many wrong inputs.
/// Dates are counted from today, so the data never goes out of date.
/// </summary>
public static class TestData
{
    private static readonly Random Random = new();

    /// <summary>
    /// A short text that is different on every run, e.g. "1214-203015". Used in names, emails
    /// and reasons so a test can find "its" row, and so "already taken" checks never fail
    /// when the suite runs again.
    /// </summary>
    public static string Stamp() => DateTime.Now.ToString("MMdd-HHmmss") + Random.Next(10, 99);

    /// <summary>
    /// A Monday 10 to 50 weeks from now, picked at random. Leave filed on random weeks does not
    /// overlap leave left behind by an earlier run.
    /// </summary>
    public static DateTime RandomFutureMonday()
    {
        var monday = NextWeekday(DateTime.Today, DayOfWeek.Monday);
        return monday.AddDays(7 * Random.Next(10, 50));
    }

    /// <summary>
    /// A Monday 2 to 8 years from now, picked at random (about 300 possible Mondays). Used for the
    /// leave that gets APPROVED: an approved leave stays on the calendar, so later runs must pick
    /// other dates, and each year has its own fresh balance.
    /// </summary>
    public static DateTime RandomFarFutureMonday()
    {
        var monday = NextWeekday(DateTime.Today, DayOfWeek.Monday);
        return monday.AddDays(7 * Random.Next(104, 416));
    }

    /// <summary>The next given weekday after the date, e.g. the next Saturday.</summary>
    public static DateTime NextWeekday(DateTime from, DayOfWeek day)
    {
        var date = from.Date.AddDays(1);
        while (date.DayOfWeek != day)
        {
            date = date.AddDays(1);
        }
        return date;
    }

    /// <summary>Format for &lt;input type="date"&gt;.</summary>
    public static string ForDateInput(DateTime date) => date.ToString("yyyy-MM-dd");

    // ------------------------------------------------------------------
    // Leave: wrong inputs. Columns: leave type, which date the offsets start from
    // ("future" = a random Monday some weeks ahead, "today"), start offset in days,
    // end offset in days, reason, field that shows the error, expected message.
    // The arguments are fixed values (no random dates) so every test keeps the same
    // name in Test Explorer.
    // ------------------------------------------------------------------
    public static IEnumerable<TestCaseData> InvalidLeaveRequests()
    {
        yield return new TestCaseData("", "future", 0, 0, "Family trip to Cebu", "LeaveTypeId", "Please select a leave type.");
        yield return new TestCaseData("Vacation", "future", 0, 0, "", "Reason", "Reason is required.");
        yield return new TestCaseData("Vacation", "future", 0, 0, "abc", "Reason", "Reason must be between 5 and 500 characters.");
        yield return new TestCaseData("Vacation", "future", 2, 0, "Family trip to Cebu", "EndDate", "End date must be on or after the start date.");
        yield return new TestCaseData("Vacation", "today", -45, -45, "Forgot to file this leave", "StartDate", "cannot start more than 30 days in the past");
        yield return new TestCaseData("Vacation", "future", 5, 6, "Weekend trip only", "EndDate", "do not include any working day");
        yield return new TestCaseData("Bereavement", "future", 0, 4, "Five days for a funeral", "EndDate", "Not enough leave balance.");
    }

    // ------------------------------------------------------------------
    // Overtime: wrong inputs. Columns: start, end, reason, field, message.
    // ------------------------------------------------------------------
    public static IEnumerable<TestCaseData> InvalidOvertimeRequests()
    {
        yield return new TestCaseData("20:00", "18:00", "Server patching", "EndTime", "End time must be after start time.");
        yield return new TestCaseData("08:00", "17:00", "Inventory count", "EndTime", "Overtime must be between 0.5 and 8.0 hours.");
        yield return new TestCaseData("18:00", "18:15", "Quick fix", "EndTime", "Overtime must be between 0.5 and 8.0 hours.");
        yield return new TestCaseData("18:00", "18:45", "Quick fix", "EndTime", "Overtime must be in 30-minute (0.5 hour) steps.");
        yield return new TestCaseData("18:00", "20:00", "", "Reason", "Reason is required.");
    }

    // ------------------------------------------------------------------
    // Undertime: wrong inputs. Columns: time out, reason, field, message.
    // The shift ends at 5:00 PM, so undertime must be 0.5 to 4 hours (time out 1:00 PM to 4:30 PM).
    // ------------------------------------------------------------------
    public static IEnumerable<TestCaseData> InvalidUndertimeRequests()
    {
        yield return new TestCaseData("12:00", "Doctor's appointment", "RequestedTimeOut", "Undertime must be between 0.5 and 4.0 hours");
        yield return new TestCaseData("16:45", "Doctor's appointment", "RequestedTimeOut", "Undertime must be between 0.5 and 4.0 hours");
        yield return new TestCaseData("15:00", "", "Reason", "Reason is required.");
        yield return new TestCaseData("15:00", "abc", "Reason", "Reason must be between 5 and 500 characters.");
    }

    // ------------------------------------------------------------------
    // Role access: pages a role is NOT allowed to open. Columns: user, URL.
    // ------------------------------------------------------------------
    public static IEnumerable<TestCaseData> ForbiddenPages()
    {
        yield return new TestCaseData(TestConfig.EmployeeUser, "/Approval");
        yield return new TestCaseData(TestConfig.EmployeeUser, "/Employee");
        yield return new TestCaseData(TestConfig.ManagerUser, "/Employee");
    }

    /// <summary>Pages that need a login. An anonymous visitor is sent to the login page.</summary>
    public static IEnumerable<TestCaseData> PagesThatNeedLogin()
    {
        foreach (var path in new[] { "/LeaveRequest", "/Approval", "/Employee" })
        {
            yield return new TestCaseData(path);
        }
    }
}
