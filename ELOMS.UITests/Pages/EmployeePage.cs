namespace ELOMS.UITests.Pages;

/// <summary>/Employee (Admin only): list, search, add, edit, view and delete employees.</summary>
public class EmployeePage : BasePage
{
    public EmployeePage(IPage page) : base(page) { }

    protected override string Path => "/Employee";

    // ----- List -----
    public ILocator CreateButton => Page.Locator("[data-test=employee-create]");
    public ILocator Rows => Page.Locator("[data-test=employee-row]");
    public ILocator EmptyRow => Page.Locator("[data-test=empty-row]");
    public ILocator SearchInput => Page.Locator("[data-test=employee-search]");
    public ILocator SearchButton => Page.Locator("[data-test=employee-search-submit]");
    public ILocator RowWithText(string text) => Rows.Filter(new() { HasText = text });
    public ILocator StatusOf(ILocator row) => row.Locator("[data-test=employee-status]");
    public ILocator EditButtonOf(ILocator row) => row.Locator("[data-test=employee-edit]");
    public ILocator DeleteButtonOf(ILocator row) => row.Locator("[data-test=employee-delete]");
    public ILocator DetailsButtonOf(ILocator row) => row.Locator("[data-test=employee-details]");

    // ----- Form -----
    public ILocator EmployeeNoInput => Page.Locator("[data-test=employee-no-input]");
    public ILocator FirstNameInput => Page.Locator("[data-test=employee-firstname-input]");
    public ILocator LastNameInput => Page.Locator("[data-test=employee-lastname-input]");
    public ILocator EmailInput => Page.Locator("[data-test=employee-email-input]");
    public ILocator PositionInput => Page.Locator("[data-test=employee-position-input]");
    public ILocator DateHiredInput => Page.Locator("[data-test=employee-datehired-input]");
    public ILocator DepartmentSelect => Page.Locator("[data-test=employee-department-input]");
    public ILocator ActiveCheckbox => Page.Locator("[data-test=employee-active-input]");
    public ILocator UsernameInput => Page.Locator("[data-test=employee-username-input]");
    public ILocator PasswordInput => Page.Locator("[data-test=employee-password-input]");
    public ILocator SaveButton => Page.Locator("[data-test=employee-save]");

    // ----- Details / delete -----
    public ILocator DetailsName => Page.Locator("[data-test=employee-details-name]");
    public ILocator DetailsStatus => Page.Locator("[data-test=detail-status]");
    public ILocator DetailsEmail => Page.Locator("[data-test=detail-email]");
    public ILocator BalanceRows => Page.Locator("[data-test=balance-row]");
    public ILocator DeleteWarning => Page.Locator("[data-test=delete-warning]");
    public ILocator DeleteConfirmButton => Page.Locator("[data-test=delete-confirm-button]");

    // ----- Edit leave balance (from the details page) -----
    public ILocator EditBalanceButtonOf(ILocator balanceRow) => balanceRow.GetByTitle("Edit allocation");
    public ILocator AllocatedDaysInput => Page.Locator("[data-test=balance-allocated-input]");
    public ILocator SaveBalanceButton => Page.Locator("[data-test=balance-save]");

    public async Task SearchAsync(string text)
    {
        await GoToAsync();
        await SearchInput.FillAsync(text);
        await SearchButton.ClickAsync();
        await Page.WaitForURLAsync("**search=**");
    }

    /// <summary>Fills the required fields of the New Employee form (no login account).</summary>
    public async Task FillNewEmployeeAsync(string employeeNo, string firstName, string lastName, string email, string position)
    {
        await EmployeeNoInput.FillAsync(employeeNo);
        await FirstNameInput.FillAsync(firstName);
        await LastNameInput.FillAsync(lastName);
        await EmailInput.FillAsync(email);
        await PositionInput.FillAsync(position);
        await DateHiredInput.FillAsync(Utils.TestData.ForDateInput(DateTime.Today));
        await DepartmentSelect.SelectOptionAsync(new SelectOptionValue { Label = "Information Technology" });
    }

    public async Task SaveAsync()
    {
        await SubmitAsync(SaveButton);
    }
}
