using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests;

/// <summary>
/// Every test class inherits this. It opens the browser before each test and closes it after,
/// so every test starts with a fresh browser (no cookies, not logged in).
/// </summary>
public abstract class BaseTest
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;

    protected IPage Page { get; private set; } = null!;

    [SetUp]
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

    [TearDown]
    public async Task CloseBrowser()
    {
        // The "?" skips a step if SetUp failed before that object was created
        // (for example when the browser is not installed).
        if (_context != null) await _context.CloseAsync();
        if (_browser != null) await _browser.CloseAsync();
        _playwright?.Dispose();
    }
}
