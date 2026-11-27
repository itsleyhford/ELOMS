namespace ELOMS.UITests.Pages;

public class ContactPage : BasePage
{
    public ContactPage(IPage page) : base(page) { }

    private ILocator Title => Page.Locator("[data-test='contact-title']");
    private ILocator Email => Page.Locator("[data-test='contact-email']");
    private ILocator TeamMembers => Page.Locator("[data-test='contact-team-member']");

    public Task Navigate() => Open("/Home/Contact");

    public async Task<string> GetTitle() => (await Title.InnerTextAsync()).Trim();

    public async Task<string> GetEmail() => (await Email.InnerTextAsync()).Trim();

    public async Task<IReadOnlyList<string>> GetTeamMembers() =>
        (await TeamMembers.AllInnerTextsAsync()).Select(n => n.Trim()).ToList();
}
