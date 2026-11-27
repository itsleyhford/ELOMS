using ELOMS.UITests.Utils;

namespace ELOMS.UITests.TestData;

public static class LoginTestData
{
    /// <summary>username, expected role badge text.</summary>
    public static IEnumerable<TestCaseData> ValidLogins
    {
        get
        {
            yield return new TestCaseData(TestConfig.AdminUser, "Admin").SetDescription("TC-AUTH-001 Valid login as Admin");
            yield return new TestCaseData(TestConfig.ManagerUser, "Manager").SetDescription("TC-AUTH-002 Valid login as Manager");
            yield return new TestCaseData(TestConfig.EmployeeUser, "Employee").SetDescription("TC-AUTH-003 Valid login as Employee");
        }
    }

    /// <summary>username, password, where the error shows ("summary" or a field name), expected message.</summary>
    public static IEnumerable<TestCaseData> InvalidLogins
    {
        get
        {
            yield return new TestCaseData(TestConfig.AdminUser, "WrongPass!1", "summary", "Invalid username or password.")
                .SetDescription("TC-AUTH-004 Wrong password");
            yield return new TestCaseData("", TestConfig.DemoPassword, "Username", "Username is required.")
                .SetDescription("TC-AUTH-005 Empty username");
            yield return new TestCaseData(TestConfig.AdminUser, "", "Password", "Password is required.")
                .SetDescription("TC-AUTH-006 Empty password");
            yield return new TestCaseData(TestConfig.InactiveUser, TestConfig.DemoPassword, "summary", "Your account is inactive. Please contact HR.")
                .SetDescription("TC-AUTH-007 Inactive user");
        }
    }
}
