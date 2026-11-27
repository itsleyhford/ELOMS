namespace ELOMS.UITests.Pages;

/// <summary>Component object for the top navigation bar (shown on every page).</summary>
public class NavBar : BasePage
{
    public NavBar(IPage page) : base(page) { }

    private ILocator UserName => Page.Locator("[data-test='nav-user']");
    private ILocator RoleBadge => Page.Locator("[data-test='nav-role']");
    private ILocator LogoutButton => Page.Locator("[data-test='nav-logout']");
    private ILocator LoginLink => Page.Locator("[data-test='nav-login']");
    private ILocator Link(string name) => Page.Locator($"[data-test='nav-{name}']");

    public async Task<string> GetRole() => (await RoleBadge.InnerTextAsync()).Trim();

    public async Task<string> GetUserText() => (await UserName.InnerTextAsync()).Trim();

    public async Task Logout() => await SubmitAndWait(LogoutButton);

    public Task<bool> IsLoginLinkVisible() => LoginLink.IsVisibleAsync();

    /// <summary>True when a menu item exists for this user, e.g. "approvals" or "employees".</summary>
    public async Task<bool> HasLink(string name) => await Link(name).CountAsync() > 0;
}
