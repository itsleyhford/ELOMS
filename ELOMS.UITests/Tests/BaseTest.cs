using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests;

/// <summary>
/// Every test class inherits this. The browser opens ONCE before the first test of the class
/// and closes after the last one, so you see one Edge window for the whole run.
/// All tests in the class share the same window (Page) and the same cookies.
/// </summary>
public abstract class BaseTest
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;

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
            IgnoreHTTPSErrors = true
        });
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
}
