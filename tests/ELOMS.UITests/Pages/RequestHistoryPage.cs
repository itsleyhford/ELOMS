namespace ELOMS.UITests.Pages;

public class RequestHistoryPage : BasePage
{
    public RequestHistoryPage(IPage page) : base(page) { }

    private ILocator SearchInput => Page.Locator("[data-test='history-search']");
    private ILocator SearchButton => Page.Locator("[data-test='history-search-submit']");
    private ILocator Row(string reason) => Page.Locator("[data-test='history-row']", new() { HasText = reason });
    private ILocator TimelineActions => Page.Locator("[data-test='timeline-action']");

    public Task Navigate() => Open("/RequestHistory");

    /// <summary>Opens the list and searches for the text.</summary>
    public async Task Search(string text)
    {
        await Navigate();
        await SearchInput.FillAsync(text);
        await SubmitAndWait(SearchButton);
    }

    public async Task<string> GetStatus(string reason) =>
        (await Row(reason).Locator("[data-test='status-badge']").InnerTextAsync()).Trim();

    public async Task<string> GetProcessedBy(string reason) =>
        (await Row(reason).Locator("[data-test='history-processed-by']").InnerTextAsync()).Trim();

    public async Task<string> GetProcessedAt(string reason) =>
        (await Row(reason).Locator("[data-test='history-processed-at']").InnerTextAsync()).Trim();

    public async Task OpenTimeline(string reason) =>
        await Row(reason).Locator("[data-test='history-details']").ClickAsync();

    public async Task<IReadOnlyList<string>> GetTimelineActions()
    {
        await TimelineActions.First.WaitForAsync();
        return (await TimelineActions.AllInnerTextsAsync()).Select(a => a.Trim()).ToList();
    }
}
