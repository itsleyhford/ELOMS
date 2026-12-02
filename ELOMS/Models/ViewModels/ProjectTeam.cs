namespace ELOMS.Models.ViewModels;

/// <summary>
/// The project authors shown on the About and Contact pages.
/// TODO (team): replace the placeholder names with your real names and roles,
/// and update TestConfig.TeamMembers in the UI tests to match.
/// </summary>
public static class ProjectTeam
{
    public static readonly IReadOnlyList<(string Name, string Role)> Members = new[]
    {
        ("Team Member 1", "Project Leader / Back-end Developer"),
        ("Team Member 2", "Front-end Developer / UI Designer"),
        ("Team Member 3", "Database Designer"),
        ("Team Member 4", "QA / Software Tester")
    };
}
