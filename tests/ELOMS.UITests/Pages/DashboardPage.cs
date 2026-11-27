namespace ELOMS.UITests.Pages;

public class DashboardPage : BasePage
{
    public DashboardPage(IPage page) : base(page) { }

    private ILocator Title => Page.Locator("[data-test='dashboard-title']");
    private ILocator Welcome => Page.Locator("[data-test='dashboard-welcome']");

    public Task Navigate() => Open("/");

    public async Task<string> GetTitle() => (await Title.InnerTextAsync()).Trim();

    public async Task<string> GetWelcomeText() => (await Welcome.InnerTextAsync()).Trim();
}
