namespace ELOMS.UITests.Pages;

/// <summary>
/// The Leave, Overtime and Undertime screens look the same: a list with a filter bar,
/// a form to file or edit a request, and a "Cancel request" confirmation page.
/// This class holds those shared parts. Every data-test name starts with a prefix
/// ("leave", "overtime" or "undertime"), which the child class passes in.
/// </summary>
public abstract class RequestListPage : BasePage
{
    private readonly string _prefix;

    protected RequestListPage(IPage page, string prefix) : base(page)
    {
        _prefix = prefix;
    }

    // ----- List -----
    public ILocator CreateButton => Page.Locator($"[data-test={_prefix}-create]");
    public ILocator Table => Page.Locator($"[data-test={_prefix}-table]");
    public ILocator Rows => Page.Locator($"[data-test={_prefix}-row]");
    public ILocator EmptyRow => Page.Locator("[data-test=empty-row]");
    public ILocator StatusFilter => Page.Locator($"[data-test={_prefix}-filter-status]");
    public ILocator SearchInput => Page.Locator($"[data-test={_prefix}-search]");
    public ILocator SearchButton => Page.Locator($"[data-test={_prefix}-search-submit]");

    /// <summary>The list row whose reason contains this text.</summary>
    public ILocator RowWithReason(string reason) => Rows.Filter(new() { HasText = reason });

    public ILocator StatusBadgeOf(ILocator row) => row.Locator("[data-test=status-badge]");
    public ILocator EditButtonOf(ILocator row) => row.Locator($"[data-test={_prefix}-edit]");
    public ILocator CancelButtonOf(ILocator row) => row.Locator($"[data-test={_prefix}-cancel]");
    public ILocator DetailsButtonOf(ILocator row) => row.Locator($"[data-test={_prefix}-details]");

    // ----- Form (file / edit) -----
    public ILocator ReasonInput => Page.Locator($"[data-test={_prefix}-reason]");
    public ILocator SaveButton => Page.Locator($"[data-test={_prefix}-submit]");

    // ----- Cancel confirmation page -----
    public ILocator CancelConfirmButton => Page.Locator("[data-test=cancel-confirm-button]");

    /// <summary>Opens the "file a request" form directly.</summary>
    public async Task OpenCreateFormAsync()
    {
        await Page.GotoAsync(Path + "/Create");
    }

    public async Task SaveAsync()
    {
        await SubmitAsync(SaveButton);
    }

    /// <summary>Clicks Cancel on the row, then confirms on the next page.</summary>
    public async Task CancelRequestAsync(string reason)
    {
        await CancelButtonOf(RowWithReason(reason)).ClickAsync();
        await CancelConfirmButton.ClickAsync();
    }

    /// <summary>Types in the search box and presses Filter.</summary>
    public async Task SearchAsync(string text)
    {
        await SearchInput.FillAsync(text);
        await SearchButton.ClickAsync();
    }

    /// <summary>Picks a status in the filter (the page reloads by itself).</summary>
    public async Task FilterByStatusAsync(string status)
    {
        await StatusFilter.SelectOptionAsync(new SelectOptionValue { Label = status });
        await Page.WaitForURLAsync($"**status={status}**");
    }

    /// <summary>The text of every status badge in the list.</summary>
    public async Task<IReadOnlyList<string>> ReadAllStatusesAsync()
    {
        return await Rows.Locator("[data-test=status-badge]").AllInnerTextsAsync();
    }
}

/// <summary>/LeaveRequest: file, edit and cancel leave, and see the leave balances.</summary>
public class LeaveRequestPage : RequestListPage
{
    public LeaveRequestPage(IPage page) : base(page, "leave") { }

    protected override string Path => "/LeaveRequest";

    // Balance cards above the list
    public ILocator BalanceCards => Page.Locator("[data-test=balance-card]");
    public ILocator BalanceCard(string leaveType) => Page.Locator($"[data-test=balance-card][data-leave-type='{leaveType}']");

    // Form fields
    public ILocator LeaveTypeSelect => Page.Locator("[data-test=leave-type]");
    public ILocator StartDateInput => Page.Locator("[data-test=leave-start]");
    public ILocator EndDateInput => Page.Locator("[data-test=leave-end]");
    public ILocator BalanceBox => Page.Locator("[data-test=leave-balance]");
    public ILocator BalanceRemaining => Page.Locator("[data-test=leave-balance-remaining]");
    public ILocator WorkingDaysBox => Page.Locator("[data-test=leave-days]");
    public ILocator AttachmentNote => Page.Locator("[data-test=leave-attachment-note]");

    /// <summary>Fills the leave form. An empty leave type leaves "-- Select leave type --".</summary>
    public async Task FillFormAsync(string leaveType, DateTime start, DateTime end, string reason)
    {
        if (string.IsNullOrEmpty(leaveType))
        {
            await LeaveTypeSelect.SelectOptionAsync(new SelectOptionValue { Value = "" });
        }
        else
        {
            await LeaveTypeSelect.SelectOptionAsync(new SelectOptionValue { Label = leaveType });
        }
        await StartDateInput.FillAsync(Utils.TestData.ForDateInput(start));
        await EndDateInput.FillAsync(Utils.TestData.ForDateInput(end));
        await ReasonInput.FillAsync(reason);
    }

    /// <summary>
    /// Reads how many days of a leave type are left for the year of the given date. It opens the
    /// form, enters the date first and then picks the leave type, so the balance box loads the
    /// balance of that year (it shows e.g. "13 of 15 day(s) left (2027)"). Nothing is submitted.
    /// </summary>
    public async Task<decimal> ReadRemainingBalanceAsync(string leaveType, DateTime date)
    {
        await OpenCreateFormAsync();
        await StartDateInput.FillAsync(Utils.TestData.ForDateInput(date));
        await LeaveTypeSelect.SelectOptionAsync(new SelectOptionValue { Label = leaveType });
        await BalanceBox.Filter(new() { HasText = $"left ({date.Year})" }).WaitForAsync();
        var remaining = await BalanceRemaining.InnerTextAsync();
        return decimal.Parse(remaining, System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Opens the form, fills it and presses Submit.</summary>
    public async Task FileLeaveAsync(string leaveType, DateTime start, DateTime end, string reason)
    {
        await OpenCreateFormAsync();
        await FillFormAsync(leaveType, start, end, reason);
        await SaveAsync();
    }
}

/// <summary>/OvertimeRequest: file, edit and cancel overtime.</summary>
public class OvertimeRequestPage : RequestListPage
{
    public OvertimeRequestPage(IPage page) : base(page, "overtime") { }

    protected override string Path => "/OvertimeRequest";

    public ILocator DateInput => Page.Locator("[data-test=overtime-date]");
    public ILocator StartTimeInput => Page.Locator("[data-test=overtime-start]");
    public ILocator EndTimeInput => Page.Locator("[data-test=overtime-end]");
    public ILocator HoursPreview => Page.Locator("[data-test=overtime-hours-preview]");

    /// <summary>Hours column of a row.</summary>
    public ILocator HoursOf(ILocator row) => row.Locator("[data-test=overtime-hours]");

    /// <summary>Fills the overtime form. Times are "HH:mm" (24-hour), e.g. "18:00".</summary>
    public async Task FillFormAsync(DateTime date, string start, string end, string reason)
    {
        await DateInput.FillAsync(Utils.TestData.ForDateInput(date));
        await StartTimeInput.FillAsync(start);
        await EndTimeInput.FillAsync(end);
        await ReasonInput.FillAsync(reason);
    }

    public async Task FileOvertimeAsync(DateTime date, string start, string end, string reason)
    {
        await OpenCreateFormAsync();
        await FillFormAsync(date, start, end, reason);
        await SaveAsync();
    }
}

/// <summary>/UndertimeRequest: file, edit and cancel undertime (leaving before 5:00 PM).</summary>
public class UndertimeRequestPage : RequestListPage
{
    public UndertimeRequestPage(IPage page) : base(page, "undertime") { }

    protected override string Path => "/UndertimeRequest";

    public ILocator DateInput => Page.Locator("[data-test=undertime-date]");
    public ILocator TimeOutInput => Page.Locator("[data-test=undertime-timeout]");
    public ILocator HoursPreview => Page.Locator("[data-test=undertime-hours-preview]");

    public async Task FillFormAsync(DateTime date, string timeOut, string reason)
    {
        await DateInput.FillAsync(Utils.TestData.ForDateInput(date));
        await TimeOutInput.FillAsync(timeOut);
        await ReasonInput.FillAsync(reason);
    }

    public async Task FileUndertimeAsync(DateTime date, string timeOut, string reason)
    {
        await OpenCreateFormAsync();
        await FillFormAsync(date, timeOut, reason);
        await SaveAsync();
    }
}
