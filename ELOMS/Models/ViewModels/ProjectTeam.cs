namespace ELOMS.Models.ViewModels;

/// <summary>
/// The project authors shown on the About and Contact pages.
/// Names come from the SRS cover page. Change the roles here if the team splits the work differently.
/// </summary>
public static class ProjectTeam
{
    public static readonly IReadOnlyList<(string Name, string Role)> Members = new[]
    {
        ("Anthony John Plaza", "Developer"),
        ("Russle Jude Navarro", "Developer"),
        ("Denmark Arenas", "Developer"),
        ("Lifford Lawas", "Developer")
    };
}
