namespace ELOMS.UITests.Utils;

/// <summary>Shared configuration for every UI test (static values only).</summary>
public static class TestConfig
{
    public static string BaseUrl =>
        (Environment.GetEnvironmentVariable("BASE_URL") ?? "https://localhost:7001").TrimEnd('/');

    public static int DefaultTimeout => 10_000;

    // Seed accounts from database/02_seed_data.sql (demo only).
    public static string AdminUser => "admin";
    public static string ManagerUser => "manager.it";
    public static string EmployeeUser => "employee.juan";
    public static string InactiveUser => "employee.inactive";

    public static string DemoPassword =>
        Environment.GetEnvironmentVariable("ELOMS_DEMO_PASSWORD") ?? "Demo@1234";

    // Display names of the seed accounts, as shown in the navbar and history.
    public static string ManagerFullName => "Ramon Dela Cruz";
    public static string EmployeeFullName => "Juan Dela Pena";

    // Must match src/ELOMS.Web/ViewModels/ProjectTeam.cs.
    public static readonly string[] TeamMembers = { "Team Member 1", "Team Member 2", "Team Member 3", "Team Member 4" };

    public static string ScreenshotFolder => Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots");
}
