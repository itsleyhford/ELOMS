using System.Globalization;
using ELOMS.UITests.TestData;

namespace ELOMS.UITests.Pages;

/// <summary>Leave list, file/edit form and cancel page.</summary>
public class LeaveRequestPage : BasePage
{
    public LeaveRequestPage(IPage page) : base(page) { }

    private ILocator LeaveTypeSelect => Page.Locator("[data-test='leave-type']");
    private ILocator StartInput => Page.Locator("[data-test='leave-start']");
    private ILocator EndInput => Page.Locator("[data-test='leave-end']");
    private ILocator ReasonInput => Page.Locator("[data-test='leave-reason']");
    private ILocator SubmitButton => Page.Locator("[data-test='leave-submit']");
    private ILocator BalanceRemaining => Page.Locator("[data-test='leave-balance-remaining']");
    private ILocator CancelConfirmButton => Page.Locator("[data-test='cancel-confirm-button']");
    private ILocator Row(string reason) => Page.Locator("[data-test='leave-row']", new() { HasText = reason });
    private ILocator BalanceCard(string leaveType) =>
        Page.Locator($"[data-test='balance-card'][data-leave-type='{leaveType}'] [data-test='balance-remaining']");

    public Task Navigate() => Open("/LeaveRequests");

    public Task NavigateToCreate() => Open("/LeaveRequests/Create");

    public async Task FillForm(string leaveType, DateTime start, DateTime end, string reason)
    {
        // Start date first: the AJAX balance uses the year of the start date.
        await StartInput.FillAsync(TestDates.Format(start));
        await EndInput.FillAsync(TestDates.Format(end));
        await LeaveTypeSelect.SelectOptionAsync(new SelectOptionValue { Label = leaveType });
        await ReasonInput.FillAsync(reason);
    }

    /// <summary>Fills and submits the leave form (does not wait: an invalid form stays on the page).</summary>
    public async Task SubmitLeave(string leaveType, DateTime start, DateTime end, string reason)
    {
        await FillForm(leaveType, start, end, reason);
        await ClickSubmit(SubmitButton);
    }

    /// <summary>Selects a leave type and returns the remaining days loaded by AJAX.</summary>
    public async Task<decimal> GetRemainingBalance(string leaveType, DateTime? start = null)
    {
        if (start.HasValue)
        {
            await StartInput.FillAsync(TestDates.Format(start.Value));
        }
        await LeaveTypeSelect.SelectOptionAsync(new SelectOptionValue { Label = leaveType });
        var text = await BalanceRemaining.InnerTextAsync();
        return decimal.Parse(text.Trim(), CultureInfo.InvariantCulture);
    }

    /// <summary>Remaining days shown on the balance card of the leave list page.</summary>
    public async Task<decimal> GetIndexBalance(string leaveType)
    {
        var text = await BalanceCard(leaveType).InnerTextAsync();
        return decimal.Parse(text.Trim(), CultureInfo.InvariantCulture);
    }

    public async Task<string> GetStatus(string reason) =>
        (await Row(reason).Locator("[data-test='status-badge']").InnerTextAsync()).Trim();

    public async Task Cancel(string reason)
    {
        await Navigate();
        await Row(reason).Locator("[data-test='leave-cancel']").ClickAsync();
        await SubmitAndWait(CancelConfirmButton);
    }
}
