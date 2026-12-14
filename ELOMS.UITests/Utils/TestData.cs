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
    // Leave: wrong inputs. Columns: name, leave type, start, end, reason,
    // field that shows the error, expected message.
    // ------------------------------------------------------------------
    public static IEnumerable<TestCaseData> InvalidLeaveRequests()
    {
        var monday = RandomFutureMonday();
        var saturday = NextWeekday(DateTime.Today, DayOfWeek.Saturday).AddDays(70);

        yield return new TestCaseData("", monday, monday, "Family trip to Cebu", "LeaveTypeId", "Please select a leave type.")
            .SetName("Leave_NoLeaveType_ShowsError");
        yield return new TestCaseData("Vacation", monday, monday, "", "Reason", "Reason is required.")
            .SetName("Leave_EmptyReason_ShowsError");
        yield return new TestCaseData("Vacation", monday, monday, "abc", "Reason", "Reason must be between 5 and 500 characters.")
            .SetName("Leave_ReasonTooShort_ShowsError");
        yield return new TestCaseData("Vacation", monday.AddDays(2), monday, "Family trip to Cebu", "EndDate", "End date must be on or after the start date.")
            .SetName("Leave_EndBeforeStart_ShowsError");
        yield return new TestCaseData("Vacation", DateTime.Today.AddDays(-45), DateTime.Today.AddDays(-45), "Forgot to file this leave", "StartDate", "cannot start more than 30 days in the past")
            .SetName("Leave_StartsTooFarInThePast_ShowsError");
        yield return new TestCaseData("Vacation", saturday, saturday.AddDays(1), "Weekend trip only", "EndDate", "do not include any working day")
            .SetName("Leave_WeekendOnly_ShowsNoWorkingDayError");
        yield return new TestCaseData("Bereavement", monday, monday.AddDays(4), "Five days for a funeral", "EndDate", "Not enough leave balance.")
            .SetName("Leave_MoreDaysThanBalance_ShowsBalanceError");
    }

    // ------------------------------------------------------------------
    // Overtime: wrong inputs. Columns: start, end, reason, field, message.
    // ------------------------------------------------------------------
    public static IEnumerable<TestCaseData> InvalidOvertimeRequests()
    {
        yield return new TestCaseData("20:00", "18:00", "Server patching", "EndTime", "End time must be after start time.")
            .SetName("Overtime_EndBeforeStart_ShowsError");
        yield return new TestCaseData("08:00", "17:00", "Inventory count", "EndTime", "Overtime must be between 0.5 and 8.0 hours.")
            .SetName("Overtime_MoreThan8Hours_ShowsError");
        yield return new TestCaseData("18:00", "18:15", "Quick fix", "EndTime", "Overtime must be between 0.5 and 8.0 hours.")
            .SetName("Overtime_LessThan30Minutes_ShowsError");
        yield return new TestCaseData("18:00", "18:45", "Quick fix", "EndTime", "Overtime must be in 30-minute (0.5 hour) steps.")
            .SetName("Overtime_Not30MinuteSteps_ShowsError");
        yield return new TestCaseData("18:00", "20:00", "", "Reason", "Reason is required.")
            .SetName("Overtime_EmptyReason_ShowsError");
    }

    // ------------------------------------------------------------------
    // Undertime: wrong inputs. Columns: time out, reason, field, message.
    // The shift ends at 5:00 PM, so undertime must be 0.5 to 4 hours (time out 1:00 PM to 4:30 PM).
    // ------------------------------------------------------------------
    public static IEnumerable<TestCaseData> InvalidUndertimeRequests()
    {
        yield return new TestCaseData("12:00", "Doctor's appointment", "RequestedTimeOut", "Undertime must be between 0.5 and 4.0 hours")
            .SetName("Undertime_MoreThan4Hours_ShowsError");
        yield return new TestCaseData("16:45", "Doctor's appointment", "RequestedTimeOut", "Undertime must be between 0.5 and 4.0 hours")
            .SetName("Undertime_LessThan30Minutes_ShowsError");
        yield return new TestCaseData("15:00", "", "Reason", "Reason is required.")
            .SetName("Undertime_EmptyReason_ShowsError");
        yield return new TestCaseData("15:00", "abc", "Reason", "Reason must be between 5 and 500 characters.")
            .SetName("Undertime_ReasonTooShort_ShowsError");
    }

    // ------------------------------------------------------------------
    // Register: wrong inputs. Columns: field to change, value, field with the error, message.
    // Every other field keeps a valid value.
    // ------------------------------------------------------------------
    public static IEnumerable<TestCaseData> InvalidRegistrations()
    {
        yield return new TestCaseData("FirstName", "", "FirstName", "First name is required.")
            .SetName("Register_EmptyFirstName_ShowsError");
        yield return new TestCaseData("Email", "not-an-email", "Email", "Enter a valid email address.")
            .SetName("Register_InvalidEmail_ShowsError");
        yield return new TestCaseData("Email", "juan.delapena@eloms.test", "Email", "This email is already registered.")
            .SetName("Register_EmailAlreadyUsed_ShowsError");
        yield return new TestCaseData("Username", "ab", "Username", "Username must be 4 to 50 characters.")
            .SetName("Register_UsernameTooShort_ShowsError");
        yield return new TestCaseData("Username", "juan dela cruz", "Username", "Use letters, numbers, dots, dashes or underscores only.")
            .SetName("Register_UsernameWithSpaces_ShowsError");
        yield return new TestCaseData("Username", "employee.juan", "Username", "This username is already taken.")
            .SetName("Register_UsernameAlreadyTaken_ShowsError");
        yield return new TestCaseData("Password", "short", "Password", "Password must be at least 8 characters.")
            .SetName("Register_PasswordTooShort_ShowsError");
        yield return new TestCaseData("ConfirmPassword", "Different@1234", "ConfirmPassword", "Passwords do not match.")
            .SetName("Register_PasswordsDoNotMatch_ShowsError");
    }

    // ------------------------------------------------------------------
    // Role access: pages a role is NOT allowed to open. Columns: user, URL.
    // ------------------------------------------------------------------
    public static IEnumerable<TestCaseData> ForbiddenPages()
    {
        yield return new TestCaseData(TestConfig.EmployeeUser, "/Approval").SetName("Employee_CannotOpen_Approvals");
        yield return new TestCaseData(TestConfig.EmployeeUser, "/Employee").SetName("Employee_CannotOpen_Employees");
        yield return new TestCaseData(TestConfig.EmployeeUser, "/Department").SetName("Employee_CannotOpen_Departments");
        yield return new TestCaseData(TestConfig.EmployeeUser, "/LeaveType").SetName("Employee_CannotOpen_LeaveTypes");
        yield return new TestCaseData(TestConfig.ManagerUser, "/Employee").SetName("Manager_CannotOpen_Employees");
        yield return new TestCaseData(TestConfig.ManagerUser, "/Department").SetName("Manager_CannotOpen_Departments");
        yield return new TestCaseData(TestConfig.ManagerUser, "/LeaveType").SetName("Manager_CannotOpen_LeaveTypes");
    }

    /// <summary>Pages that need a login. An anonymous visitor is sent to the login page.</summary>
    public static IEnumerable<TestCaseData> PagesThatNeedLogin()
    {
        foreach (var path in new[] { "/LeaveRequest", "/OvertimeRequest", "/UndertimeRequest", "/RequestHistory", "/Approval", "/Employee" })
        {
            yield return new TestCaseData(path).SetName($"Anonymous_IsSentToLogin_From{path.TrimStart('/')}");
        }
    }

    /// <summary>Which menu links each role sees. Columns: user, link data-test, should it be visible.</summary>
    public static IEnumerable<TestCaseData> MenuLinksByRole()
    {
        yield return new TestCaseData(TestConfig.EmployeeUser, "nav-approvals", false).SetName("Employee_DoesNotSee_ApprovalsMenu");
        yield return new TestCaseData(TestConfig.EmployeeUser, "nav-admin", false).SetName("Employee_DoesNotSee_ManageMenu");
        yield return new TestCaseData(TestConfig.EmployeeUser, "nav-requests", true).SetName("Employee_Sees_RequestsMenu");
        yield return new TestCaseData(TestConfig.ManagerUser, "nav-approvals", true).SetName("Manager_Sees_ApprovalsMenu");
        yield return new TestCaseData(TestConfig.ManagerUser, "nav-admin", false).SetName("Manager_DoesNotSee_ManageMenu");
        yield return new TestCaseData(TestConfig.AdminUser, "nav-approvals", true).SetName("Admin_Sees_ApprovalsMenu");
        yield return new TestCaseData(TestConfig.AdminUser, "nav-admin", true).SetName("Admin_Sees_ManageMenu");
    }
}
