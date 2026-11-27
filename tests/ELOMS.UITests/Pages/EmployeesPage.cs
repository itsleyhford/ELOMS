namespace ELOMS.UITests.Pages;

/// <summary>Employee list, details and delete pages.</summary>
public class EmployeesPage : BasePage
{
    public EmployeesPage(IPage page) : base(page) { }

    private ILocator CreateButton => Page.Locator("[data-test='employee-create']");
    private ILocator SearchInput => Page.Locator("[data-test='employee-search']");
    private ILocator SearchButton => Page.Locator("[data-test='employee-search-submit']");
    private ILocator Rows => Page.Locator("[data-test='employee-row']");
    private ILocator Row(string employeeNo) =>
        Rows.Filter(new() { Has = Page.Locator("[data-test='employee-no']", new() { HasText = employeeNo }) });
    private ILocator DeleteConfirmButton => Page.Locator("[data-test='delete-confirm-button']");
    private ILocator DeleteCancelButton => Page.Locator("[data-test='delete-cancel']");
    private ILocator DeleteWarning => Page.Locator("[data-test='delete-warning']");
    private ILocator DetailsName => Page.Locator("[data-test='employee-details-name']");
    private ILocator DetailDepartment => Page.Locator("[data-test='detail-department']");
    private ILocator DetailEmail => Page.Locator("[data-test='detail-email']");
    private ILocator DetailStatus => Page.Locator("[data-test='detail-status']");
    private ILocator AccessDenied => Page.Locator("[data-test='access-denied']");

    public Task Navigate() => Open("/Employees");

    /// <summary>Opens the list and searches for the text.</summary>
    public async Task Search(string text)
    {
        await Navigate();
        await SearchInput.FillAsync(text);
        await SubmitAndWait(SearchButton);
    }

    public async Task OpenCreateForm()
    {
        await Navigate();
        await CreateButton.ClickAsync();
    }

    public async Task<bool> RowExists(string employeeNo)
    {
        await Search(employeeNo);
        return await Row(employeeNo).CountAsync() > 0;
    }

    public async Task<string> GetStatus(string employeeNo) =>
        (await Row(employeeNo).Locator("[data-test='employee-status']").InnerTextAsync()).Trim();

    public async Task OpenDetails(string employeeNo)
    {
        await Search(employeeNo);
        await Row(employeeNo).Locator("[data-test='employee-details']").ClickAsync();
    }

    public async Task OpenEdit(string employeeNo)
    {
        await Search(employeeNo);
        await Row(employeeNo).Locator("[data-test='employee-edit']").ClickAsync();
    }

    public async Task OpenDelete(string employeeNo)
    {
        await Search(employeeNo);
        await Row(employeeNo).Locator("[data-test='employee-delete']").ClickAsync();
    }

    public async Task ConfirmDelete() => await SubmitAndWait(DeleteConfirmButton);

    public async Task CancelDelete() => await DeleteCancelButton.ClickAsync();

    public async Task<string> GetDeleteWarning() => (await DeleteWarning.InnerTextAsync()).Trim();

    public async Task<string> GetDeleteButtonText() => (await DeleteConfirmButton.InnerTextAsync()).Trim();

    public async Task<string> GetDetailsName() => (await DetailsName.InnerTextAsync()).Trim();
    public async Task<string> GetDetailsDepartment() => (await DetailDepartment.InnerTextAsync()).Trim();
    public async Task<string> GetDetailsEmail() => (await DetailEmail.InnerTextAsync()).Trim();
    public async Task<string> GetDetailsStatus() => (await DetailStatus.InnerTextAsync()).Trim();

    public Task<bool> IsAccessDeniedShown() => AccessDenied.IsVisibleAsync();
}
