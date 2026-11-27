namespace ELOMS.UITests.Pages;

public class AboutPage : BasePage
{
    public AboutPage(IPage page) : base(page) { }

    private ILocator Title => Page.Locator("[data-test='about-title']");
    private ILocator Description => Page.Locator("[data-test='about-description']");
    private ILocator TeamMemberNames => Page.Locator("[data-test='team-member-name']");

    public Task Navigate() => Open("/Home/About");

    public async Task<string> GetTitle() => (await Title.InnerTextAsync()).Trim();

    public async Task<string> GetDescription() => (await Description.InnerTextAsync()).Trim();

    public async Task<IReadOnlyList<string>> GetTeamMemberNames() =>
        (await TeamMemberNames.AllInnerTextsAsync()).Select(n => n.Trim()).ToList();
}
