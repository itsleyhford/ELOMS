namespace ELOMS.UITests.Pages;

/// <summary>
/// Every page object inherits this. It holds the browser page and the parts that are the
/// same on every screen: the top navigation bar, the green/red toast message, the red
/// validation messages, and a helper to open a URL.
/// </summary>
public abstract class BasePage
{
    protected readonly IPage Page;

    protected BasePage(IPage page)
    {
        Page = page;
    }

    /// <summary>The address of this screen, e.g. "/LeaveRequest". Each page object sets it.</summary>
    protected abstract string Path { get; }

    // ----- Parts found on every page -----
    public ILocator Navbar => Page.Locator("[data-test=navbar]");
    public ILocator NavUser => Page.Locator("[data-test=nav-user]");
    public ILocator NavRole => Page.Locator("[data-test=nav-role]");
    public ILocator LogoutButton => Page.Locator("[data-test=nav-logout]");
    public ILocator AboutLink => Page.Locator("[data-test=nav-about]");
    public ILocator ContactLink => Page.Locator("[data-test=nav-contact]");
    public ILocator ToastMessage => Page.Locator("[data-test=toast-message]");
    public ILocator PageTitle => Page.Locator("h1").First;
    public ILocator ValidationSummary => Page.Locator("[data-test=validation-summary]");

    /// <summary>The red message under one field, e.g. ErrorFor("Reason").</summary>
    public ILocator ErrorFor(string field) => Page.Locator($"[data-test=error-{field}]");

    /// <summary>Opens this screen.</summary>
    public virtual async Task GoToAsync()
    {
        await Page.GotoAsync(Path);
    }

    /// <summary>Reads the toast text (the message shown after saving, deleting, etc.).</summary>
    public async Task<string> ReadToastAsync()
    {
        await ToastMessage.First.WaitForAsync();
        return (await ToastMessage.First.InnerTextAsync()).Trim();
    }

    /// <summary>
    /// Clicks a submit button. The button is focused first: the jQuery validation messages
    /// can move the layout, and a click on a moving button can miss.
    /// </summary>
    protected static async Task SubmitAsync(ILocator button)
    {
        await button.FocusAsync();
        await button.ClickAsync();
    }
}
