namespace ELOMS.UITests.Pages;

/// <summary>
/// Page object for /Account/Login. The tests call these methods instead of
/// repeating locators, so if the page changes only this file needs updating.
/// </summary>
public class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page)
    {
        _page = page;
    }

    // Find: the login form shares the page with the (hidden) register form,
    // so every locator starts from the login form.
    private ILocator Form => _page.Locator("[data-test=login-form]");
    public ILocator UsernameInput => Form.GetByPlaceholder("e.g. employee.juan");
    public ILocator PasswordInput => Form.GetByPlaceholder("Your password");
    public ILocator SignInButton => Form.GetByRole(AriaRole.Button, new() { Name = "Sign in" });
    public ILocator ErrorSummary => Form.Locator("[data-test=login-error]");
    public ILocator UsernameError => Form.Locator("[data-test=error-Username]");
    public ILocator PasswordError => Form.Locator("[data-test=error-Password]");

    // These are on every page after logging in (top navigation bar and the dashboard).
    public ILocator LogoutButton => _page.GetByRole(AriaRole.Button, new() { Name = "Logout" });
    public ILocator DashboardTitle => _page.Locator("[data-test=dashboard-title]");
    public ILocator ToastMessage => _page.Locator("[data-test=toast-message]");

    public async Task GoToAsync()
    {
        await _page.GotoAsync("/Account/Login");
    }

    /// <summary>
    /// Makes sure the login form is showing. If a test before this one left the browser
    /// logged in (for example it failed before logging out), log out first.
    /// </summary>
    public async Task MakeSureLoginFormIsShownAsync()
    {
        if (await LogoutButton.CountAsync() > 0)
        {
            await LogoutAsync();
        }
        if (!_page.Url.Contains("/Account/Login"))
        {
            await GoToAsync();
        }
    }

    // Act
    public async Task LoginAsync(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await SignInButton.ClickAsync();
    }

    public async Task LogoutAsync()
    {
        await LogoutButton.ClickAsync();
        await _page.WaitForURLAsync("**/Account/Login");
    }
}
