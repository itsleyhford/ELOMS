namespace ELOMS.UITests.Pages;

/// <summary>
/// /RequestHistory: every leave, overtime and undertime request the user may see, with
/// filters, and a timeline page for each request.
/// </summary>
public class RequestHistoryPage : BasePage
{
    public RequestHistoryPage(IPage page) : base(page) { }

    protected override string Path => "/RequestHistory";

    // ----- List -----
    public ILocator Table => Page.Locator("[data-test=history-table]");
    public ILocator Rows => Page.Locator("[data-test=history-row]");
    public ILocator EmptyRow => Page.Locator("[data-test=empty-row]");
    public ILocator KindFilter => Page.Locator("[data-test=history-filter-kind]");
    public ILocator StatusFilter => Page.Locator("[data-test=history-filter-status]");
    public ILocator DepartmentFilter => Page.Locator("[data-test=history-filter-department]");
    public ILocator SearchInput => Page.Locator("[data-test=history-search]");
    public ILocator SearchButton => Page.Locator("[data-test=history-search-submit]");

    public ILocator RowWithReason(string reason) => Rows.Filter(new() { HasText = reason });
    public ILocator StatusOf(ILocator row) => row.Locator("[data-test=status-badge]");
    public ILocator ProcessedByOf(ILocator row) => row.Locator("[data-test=history-processed-by]");
    public ILocator DetailsButtonOf(ILocator row) => row.Locator("[data-test=history-details]");

    // ----- Details (timeline) -----
    public ILocator TimelineItems => Page.Locator("[data-test=timeline-item]");
    public ILocator TimelineActions => Page.Locator("[data-test=timeline-action]");
    public ILocator DetailsProcessedBy => Page.Locator("[data-test=processed-by]");

    /// <summary>Picks a request type and/or status, types a search and presses the search button.</summary>
    public async Task FilterAsync(string kind = "", string status = "", string search = "")
    {
        await GoToAsync();
        if (kind != "") await KindFilter.SelectOptionAsync(new SelectOptionValue { Label = kind });
        if (status != "") await StatusFilter.SelectOptionAsync(new SelectOptionValue { Label = status });
        await SearchInput.FillAsync(search);
        await SearchButton.ClickAsync();
        await Page.WaitForURLAsync("**search=**");
    }

    /// <summary>The "type" badge (Leave / Overtime / Undertime) of every row.</summary>
    public async Task<IReadOnlyList<string>> ReadAllKindsAsync()
    {
        return await Rows.Locator("td:first-child .badge").AllInnerTextsAsync();
    }

    public async Task<IReadOnlyList<string>> ReadAllStatusesAsync()
    {
        return await Rows.Locator("[data-test=status-badge]").AllInnerTextsAsync();
    }
}
