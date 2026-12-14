namespace ELOMS.UITests.Pages;

/// <summary>
/// /Approval: the manager's (or admin's) queue of pending requests.
/// Approve and Reject work without reloading the page (AJAX), so after a click the
/// tests wait for the row's status badge to change.
/// </summary>
public class ApprovalPage : BasePage
{
    public ApprovalPage(IPage page) : base(page) { }

    protected override string Path => "/Approval";

    public ILocator PendingCount => Page.Locator("[data-test=approvals-count]");
    public ILocator Rows => Page.Locator("[data-test=approval-row]");
    public ILocator EmptyRow => Page.Locator("[data-test=empty-row]");
    public ILocator KindFilter => Page.Locator("[data-test=approvals-filter-kind]");
    public ILocator SearchInput => Page.Locator("[data-test=approvals-search]");
    public ILocator SearchButton => Page.Locator("[data-test=approvals-search-submit]");
    public ILocator EmployeeNames => Page.Locator("[data-test=approval-employee]");

    public ILocator RowWithReason(string reason) => Rows.Filter(new() { HasText = reason });
    public ILocator RemarksOf(ILocator row) => row.Locator("[data-test=approval-remarks]");
    public ILocator ApproveButtonOf(ILocator row) => row.Locator("[data-test=approval-approve]");
    public ILocator RejectButtonOf(ILocator row) => row.Locator("[data-test=approval-reject]");
    public ILocator ErrorOf(ILocator row) => row.Locator("[data-test=approval-error]");
    public ILocator ResultOf(ILocator row) => row.Locator("[data-test=approval-result]");
    public ILocator StatusOf(ILocator row) => row.Locator("[data-test=status-badge]");

    /// <summary>Searches the queue (employee name or reason), so the row is on page 1.</summary>
    public async Task SearchAsync(string text)
    {
        await GoToAsync();
        await SearchInput.FillAsync(text);
        await SearchButton.ClickAsync();
        await Page.WaitForURLAsync("**search=**");
    }

    /// <summary>Types remarks (can be empty) and clicks Approve, then waits for the result text.</summary>
    public async Task ApproveAsync(string reason, string remarks = "")
    {
        var row = RowWithReason(reason);
        await RemarksOf(row).FillAsync(remarks);
        await ApproveButtonOf(row).ClickAsync();
        await ResultOf(row).Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex(".+") }).WaitForAsync();
    }

    /// <summary>Types remarks and clicks Reject. With empty remarks the page shows an error instead.</summary>
    public async Task RejectAsync(string reason, string remarks)
    {
        var row = RowWithReason(reason);
        await RemarksOf(row).FillAsync(remarks);
        await RejectButtonOf(row).ClickAsync();
    }
}
