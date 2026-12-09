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

    public async Task GoToAsync()
    {
        await _page.GotoAsync("/Account/Login");
    }

    // Act
    public async Task LoginAsync(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await SignInButton.ClickAsync();
    }
}
