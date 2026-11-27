namespace ELOMS.UITests.Pages;

/// <summary>
/// Manager/HR approval queue. A request is identified by its key, e.g. "Leave-12",
/// taken from the row's data-request-key attribute.
/// </summary>
public class ApprovalsPage : BasePage
{
    public ApprovalsPage(IPage page) : base(page) { }

    private ILocator Rows => Page.Locator("[data-test='approval-row']");
    private ILocator Row(string requestKey) => Page.Locator($"[data-test='approval-row'][data-request-key='{requestKey}']");

    public Task Navigate() => Open("/Approvals");

    /// <summary>Finds the pending request with this (unique) reason and returns its key.</summary>
    public async Task<string> GetRequestKeyByReason(string reason)
    {
        var row = Rows.Filter(new() { Has = Page.Locator("[data-test='approval-reason']", new() { HasText = reason }) });
        return await row.First.GetAttributeAsync("data-request-key") ?? "";
    }

    public async Task<bool> HasRequestWithReason(string reason) =>
        await Rows.Filter(new() { HasText = reason }).CountAsync() > 0;

    public async Task SetRemarks(string requestKey, string remarks) =>
        await Row(requestKey).Locator("[data-test='approval-remarks']").FillAsync(remarks);

    /// <summary>Clicks Approve and waits for the AJAX result.</summary>
    public async Task Approve(string requestKey, string? remarks = null)
    {
        if (remarks != null) await SetRemarks(requestKey, remarks);
        await Row(requestKey).Locator("[data-test='approval-approve']").ClickAsync();
        await Row(requestKey).Locator("[data-test='approval-result']:not(:empty)").WaitForAsync();
    }

    /// <summary>Clicks Reject and waits for the AJAX result.</summary>
    public async Task Reject(string requestKey, string remarks)
    {
        await SetRemarks(requestKey, remarks);
        await Row(requestKey).Locator("[data-test='approval-reject']").ClickAsync();
        await Row(requestKey).Locator("[data-test='approval-result']:not(:empty)").WaitForAsync();
    }

    /// <summary>Clicks Reject with empty remarks (should show an error and keep the request pending).</summary>
    public async Task RejectWithoutRemarks(string requestKey)
    {
        await SetRemarks(requestKey, "");
        await Row(requestKey).Locator("[data-test='approval-reject']").ClickAsync();
    }

    public async Task<string> GetStatus(string requestKey) =>
        (await Row(requestKey).Locator("[data-test='status-badge']").InnerTextAsync()).Trim();

    public async Task<string> GetRowError(string requestKey) =>
        (await Row(requestKey).Locator("[data-test='approval-error']:not(:empty)").InnerTextAsync()).Trim();

    public async Task<string> GetRowResult(string requestKey) =>
        (await Row(requestKey).Locator("[data-test='approval-result']").InnerTextAsync()).Trim();
}
