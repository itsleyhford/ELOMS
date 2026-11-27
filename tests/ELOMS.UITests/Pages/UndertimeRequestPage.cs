namespace ELOMS.UITests.Pages;

public class UndertimeRequestPage : BasePage
{
    public UndertimeRequestPage(IPage page) : base(page) { }

    private ILocator DateInput => Page.Locator("[data-test='undertime-date']");
    private ILocator TimeOutInput => Page.Locator("[data-test='undertime-timeout']");
    private ILocator ReasonInput => Page.Locator("[data-test='undertime-reason']");
    private ILocator SubmitButton => Page.Locator("[data-test='undertime-submit']");
    private ILocator Row(string reason) => Page.Locator("[data-test='undertime-row']", new() { HasText = reason });

    public Task Navigate() => Open("/UndertimeRequests");

    public Task NavigateToCreate() => Open("/UndertimeRequests/Create");

    public async Task SubmitUndertime(DateTime date, string requestedTimeOut, string reason)
    {
        await DateInput.FillAsync(date.ToString("yyyy-MM-dd"));
        await TimeOutInput.FillAsync(requestedTimeOut);
        await ReasonInput.FillAsync(reason);
        await ClickSubmit(SubmitButton);
    }

    public async Task<string> GetStatus(string reason) =>
        (await Row(reason).Locator("[data-test='status-badge']").InnerTextAsync()).Trim();

    public async Task<string> GetHours(string reason) =>
        (await Row(reason).Locator("[data-test='undertime-hours']").InnerTextAsync()).Trim();
}
