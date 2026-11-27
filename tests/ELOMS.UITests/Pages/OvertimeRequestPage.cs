namespace ELOMS.UITests.Pages;

public class OvertimeRequestPage : BasePage
{
    public OvertimeRequestPage(IPage page) : base(page) { }

    private ILocator DateInput => Page.Locator("[data-test='overtime-date']");
    private ILocator StartInput => Page.Locator("[data-test='overtime-start']");
    private ILocator EndInput => Page.Locator("[data-test='overtime-end']");
    private ILocator ReasonInput => Page.Locator("[data-test='overtime-reason']");
    private ILocator SubmitButton => Page.Locator("[data-test='overtime-submit']");
    private ILocator Row(string reason) => Page.Locator("[data-test='overtime-row']", new() { HasText = reason });

    public Task Navigate() => Open("/OvertimeRequests");

    public Task NavigateToCreate() => Open("/OvertimeRequests/Create");

    /// <summary>Times use the HTML time format, e.g. "18:30". Does not wait after clicking.</summary>
    public async Task SubmitOvertime(DateTime date, string startTime, string endTime, string reason)
    {
        await DateInput.FillAsync(date.ToString("yyyy-MM-dd"));
        await StartInput.FillAsync(startTime);
        await EndInput.FillAsync(endTime);
        await ReasonInput.FillAsync(reason);
        await ClickSubmit(SubmitButton);
    }

    public async Task<string> GetStatus(string reason) =>
        (await Row(reason).Locator("[data-test='status-badge']").InnerTextAsync()).Trim();

    public async Task<string> GetHours(string reason) =>
        (await Row(reason).Locator("[data-test='overtime-hours']").InnerTextAsync()).Trim();
}
