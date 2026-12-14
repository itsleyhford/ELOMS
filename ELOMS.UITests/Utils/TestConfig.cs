namespace ELOMS.UITests.Utils;

/// <summary>
/// One place for the settings every test needs. Each value is read in this order:
/// 1. an environment variable set in the terminal, 2. eloms.runsettings, 3. the default below.
/// </summary>
public static class TestConfig
{
    /// <summary>URL of the running ELOMS app, from ELOMS/Properties/launchSettings.json.</summary>
    public static string BaseUrl => Read("BASE_URL", "https://localhost:7001").TrimEnd('/');

    /// <summary>"msedge" uses Microsoft Edge; "chromium" uses the browser installed by Playwright.</summary>
    public static string BrowserChannel => Read("BROWSER_CHANNEL", "msedge");

    public static bool Headless => bool.TryParse(Read("HEADLESS", "false"), out var value) && value;

    public static float SlowMo => float.TryParse(Read("SLOWMO", "300"), out var value) ? value : 0;

    /// <summary>Password of every demo account in database/02_seed_data.sql.</summary>
    public const string DemoPassword = "Demo@1234";

    // The demo accounts from database/02_seed_data.sql.
    public const string AdminUser = "admin";
    public const string ManagerUser = "manager.it";          // Ramon Dela Cruz, IT manager
    public const string EmployeeUser = "employee.juan";      // Juan Dela Pena, IT employee
    public const string ManagerFullName = "Ramon Dela Cruz";
    public const string EmployeeFullName = "Juan Dela Pena";

    private static string Read(string name, string fallback)
    {
        var value = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrWhiteSpace(value))
        {
            value = TestContext.Parameters[name];
        }
        return string.IsNullOrWhiteSpace(value) ? fallback : value;
    }
}
