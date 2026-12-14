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

/// <summary>/Department (Admin only): list, search, add, edit, view and delete departments.</summary>
public class DepartmentPage : BasePage
{
    public DepartmentPage(IPage page) : base(page) { }

    protected override string Path => "/Department";

    public ILocator CreateButton => Page.Locator("[data-test=department-create]");
    public ILocator Rows => Page.Locator("[data-test=department-row]");
    public ILocator Names => Page.Locator("[data-test=department-name]");
    public ILocator EmptyRow => Page.Locator("[data-test=empty-row]");
    public ILocator SearchInput => Page.Locator("[data-test=department-search]");
    public ILocator SearchButton => Page.Locator("[data-test=department-search-submit]");
    public ILocator RowWithName(string name) => Rows.Filter(new() { HasText = name });
    public ILocator EditButtonOf(ILocator row) => row.Locator("[data-test=department-edit]");
    public ILocator DeleteButtonOf(ILocator row) => row.Locator("[data-test=department-delete]");
    public ILocator DetailsButtonOf(ILocator row) => row.Locator("[data-test=department-details]");

    public ILocator NameInput => Page.Locator("[data-test=department-name-input]");
    public ILocator DescriptionInput => Page.Locator("[data-test=department-description-input]");
    public ILocator SaveButton => Page.Locator("[data-test=department-save]");
    public ILocator DetailsName => Page.Locator("[data-test=department-details-name]");
    public ILocator DeleteWarning => Page.Locator("[data-test=delete-warning]");
    public ILocator DeleteConfirmButton => Page.Locator("[data-test=delete-confirm-button]");

    public async Task SearchAsync(string text)
    {
        await GoToAsync();
        await SearchInput.FillAsync(text);
        await SearchButton.ClickAsync();
        await Page.WaitForURLAsync("**search=**");
    }

    public async Task FillFormAsync(string name, string description)
    {
        await NameInput.FillAsync(name);
        await DescriptionInput.FillAsync(description);
    }

    public async Task SaveAsync()
    {
        await SubmitAsync(SaveButton);
    }
}

/// <summary>/LeaveType (Admin only): add, edit and delete leave types.</summary>
public class LeaveTypePage : BasePage
{
    public LeaveTypePage(IPage page) : base(page) { }

    protected override string Path => "/LeaveType";

    public ILocator CreateButton => Page.Locator("[data-test=leavetype-create]");
    public ILocator Rows => Page.Locator("[data-test=leavetype-row]");
    public ILocator Names => Page.Locator("[data-test=leavetype-name]");
    public ILocator RowWithName(string name) => Rows.Filter(new() { HasText = name });
    public ILocator EditButtonOf(ILocator row) => row.Locator("[data-test=leavetype-edit]");
    public ILocator DeleteButtonOf(ILocator row) => row.Locator("[data-test=leavetype-delete]");

    public ILocator NameInput => Page.Locator("[data-test=leavetype-name-input]");
    public ILocator DaysInput => Page.Locator("[data-test=leavetype-days-input]");
    public ILocator PaidCheckbox => Page.Locator("[data-test=leavetype-paid-input]");
    public ILocator SaveButton => Page.Locator("[data-test=leavetype-save]");
    public ILocator DeleteWarning => Page.Locator("[data-test=delete-warning]");
    public ILocator DeleteConfirmButton => Page.Locator("[data-test=delete-confirm-button]");

    public async Task FillFormAsync(string name, string days)
    {
        await NameInput.FillAsync(name);
        await DaysInput.FillAsync(days);
    }

    public async Task SaveAsync()
    {
        await SubmitAsync(SaveButton);
    }
}
