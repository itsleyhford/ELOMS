namespace ELOMS.Models.ViewModels;

/// <summary>
/// The project authors shown on the About and Contact pages (group "Pawerranger").
/// Names and roles come from the class grouping post.
/// </summary>
public static class ProjectTeam
{
    public const string GroupName = "Pawerranger";

    public static readonly IReadOnlyList<(string Name, string Role)> Members = new[]
    {
        ("Denmark T. Arenas", "Technical Writer, Frontend Developer"),
        ("Lifford E. Lawas", "Backend Developer, Frontend Developer"),
        ("Russle Jude S. Navarro", "Database Administrator, Backend Developer"),
        ("Anthony John Plaza", "Project Manager, QA")
    };
}
