namespace ELOMS.UITests.Pages;

public class LoginPage : BasePage
{
    public LoginPage(IPage page) : base(page) { }

    private ILocator UsernameInput => Page.Locator("[data-test='login-username']");
    private ILocator PasswordInput => Page.Locator("[data-test='login-password']");
    private ILocator LoginButton => Page.Locator("[data-test='login-submit']");
    private ILocator ErrorSummary => Page.Locator("[data-test='login-error'] li");

    public Task Navigate() => Open("/Account/Login");

    /// <summary>Fills the form and clicks Login (does not wait, because a failed login stays on the page).</summary>
    public async Task Login(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await ClickSubmit(LoginButton);
    }

    /// <summary>Logs in and waits until the dashboard is shown.</summary>
    public async Task LoginAndWait(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await SubmitAndWait(LoginButton);
    }

    public async Task<string> GetErrorMessage() => (await ErrorSummary.First.InnerTextAsync()).Trim();

    public Task<bool> IsLoginFormVisible() => LoginButton.IsVisibleAsync();
}
