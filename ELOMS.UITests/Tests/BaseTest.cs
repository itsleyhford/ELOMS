using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests;

/// <summary>
/// Every test class inherits this. The browser opens ONCE before the first test of the class
/// and closes after the last one, so you see one Edge window per test class.
/// All tests in the class share the same window (Page) and the same cookies, and run
/// top to bottom in the order given by [Order].
/// </summary>
public abstract class BaseTest
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;

    // Who is signed in right now (null = nobody). Used by LoginAsAsync to skip a needless re-login.
    private string? _signedInUser;

    protected IPage Page { get; private set; } = null!;

    // [OneTimeSetUp] runs once per test class, before its first test.
    [OneTimeSetUp]
    public async Task OpenBrowser()
    {
        _playwright = await Playwright.CreateAsync();

        var options = new BrowserTypeLaunchOptions
        {
            Headless = TestConfig.Headless,
            SlowMo = TestConfig.SlowMo
        };
        // "chromium" means the plain browser from "playwright install"; any other value
        // (msedge, chrome) is a browser already installed on the computer.
        if (TestConfig.BrowserChannel != "chromium")
        {
            options.Channel = TestConfig.BrowserChannel;
        }
        _browser = await _playwright.Chromium.LaunchAsync(options);

        // The app runs on https://localhost with the .NET development certificate,
        // so tell the browser to accept it.
        _context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = TestConfig.BaseUrl,
            IgnoreHTTPSErrors = true,
            ViewportSize = new ViewportSize { Width = 1366, Height = 850 }
        });
        // Wait up to 15 seconds for an element before a test fails.
        _context.SetDefaultTimeout(15000);
        Page = await _context.NewPageAsync();
    }

    // [OneTimeTearDown] runs once per test class, after its last test.
    [OneTimeTearDown]
    public async Task CloseBrowser()
    {
        // The "!= null" checks skip a step if OpenBrowser failed before that object was
        // created (for example when the browser is not installed).
        if (_context != null) await _context.CloseAsync();
        if (_browser != null) await _browser.CloseAsync();
        _playwright?.Dispose();
    }

    /// <summary>
    /// Signs in as one of the demo accounts (password Demo@1234) and waits for the dashboard.
    /// If someone else is signed in, they are logged out first. If the same user is already
    /// signed in, nothing happens.
    /// </summary>
    protected async Task LoginAsAsync(string username)
    {
        var loginPage = new LoginPage(Page);
        if (_signedInUser == username && await loginPage.LogoutButton.CountAsync() > 0)
        {
            return;
        }

        await loginPage.MakeSureLoginFormIsShownAsync();
        // Open a clean login page: a "?ReturnUrl=..." left by an earlier test would send us
        // somewhere else after signing in, instead of the dashboard.
        await loginPage.GoToAsync();
        await loginPage.LoginAsync(username, TestConfig.DemoPassword);
        await loginPage.DashboardTitle.WaitForAsync();
        _signedInUser = username;
    }

    /// <summary>Logs out (if signed in) so the next steps run as an anonymous visitor.</summary>
    protected async Task LogoutAsync()
    {
        var loginPage = new LoginPage(Page);
        if (await loginPage.LogoutButton.CountAsync() > 0)
        {
            await loginPage.LogoutAsync();
        }
        _signedInUser = null;
    }
}
