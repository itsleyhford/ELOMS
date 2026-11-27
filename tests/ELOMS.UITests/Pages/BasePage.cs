using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Pages;

/// <summary>
/// Parent of every page object. Holds the Playwright page and the helpers all pages share.
/// Page objects find elements and do actions; they never assert (assertions live in Tests/).
/// </summary>
public abstract class BasePage
{
    protected readonly IPage Page;

    protected BasePage(IPage page)
    {
        Page = page;
        Page.SetDefaultTimeout(TestConfig.DefaultTimeout);
    }

    private ILocator ToastMessage => Page.Locator("[data-test='toast-message']");

    public string GetCurrentUrl() => Page.Url;

    public async Task TakeScreenshot(string name)
    {
        Directory.CreateDirectory(TestConfig.ScreenshotFolder);
        await Page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = Path.Combine(TestConfig.ScreenshotFolder, $"{name}.png"),
            FullPage = true
        });
    }

    /// <summary>Text of the TempData toast (waits until it appears).</summary>
    public async Task<string> GetToastMessage() => (await ToastMessage.First.InnerTextAsync()).Trim();

    /// <summary>
    /// Text of the validation message under a field, e.g. GetFieldError("EndDate").
    /// Waits until the message is not empty (it can come from client- or server-side validation).
    /// </summary>
    public async Task<string> GetFieldError(string field) =>
        (await Page.Locator($"[data-test='error-{field}']:not(:empty)").First.InnerTextAsync()).Trim();

    protected Task Open(string path) => Page.GotoAsync(TestConfig.BaseUrl + path);

    /// <summary>
    /// Focus the button first, then click. Leaving a field can make jQuery validation remove an
    /// error message and move the button; focusing first lets the page settle so the click lands.
    /// </summary>
    protected static async Task ClickSubmit(ILocator button)
    {
        await button.FocusAsync();
        await button.ClickAsync();
    }

    /// <summary>Clicks a submit button and waits for the next page to load.</summary>
    protected async Task SubmitAndWait(ILocator button)
    {
        await button.FocusAsync();
        // Wait for the final HTML page of the navigation (skipping 302 redirects), then for it to load.
        await Page.RunAndWaitForResponseAsync(() => button.ClickAsync(),
            r => r.Request.IsNavigationRequest && (r.Status < 300 || r.Status >= 400));
        await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }
}
