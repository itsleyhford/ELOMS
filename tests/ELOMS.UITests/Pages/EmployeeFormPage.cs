namespace ELOMS.UITests.Pages;

/// <summary>Values typed into the employee form.</summary>
public record EmployeeFormData(
    string EmployeeNo,
    string FirstName,
    string LastName,
    string Email,
    string Position,
    string Department,
    string DateHired,
    string? ContactNo = null);

/// <summary>The Create / Edit employee form.</summary>
public class EmployeeFormPage : BasePage
{
    public EmployeeFormPage(IPage page) : base(page) { }

    private ILocator EmployeeNoInput => Page.Locator("[data-test='employee-no-input']");
    private ILocator FirstNameInput => Page.Locator("[data-test='employee-firstname-input']");
    private ILocator LastNameInput => Page.Locator("[data-test='employee-lastname-input']");
    private ILocator EmailInput => Page.Locator("[data-test='employee-email-input']");
    private ILocator ContactInput => Page.Locator("[data-test='employee-contact-input']");
    private ILocator PositionInput => Page.Locator("[data-test='employee-position-input']");
    private ILocator DepartmentSelect => Page.Locator("[data-test='employee-department-input']");
    private ILocator DateHiredInput => Page.Locator("[data-test='employee-datehired-input']");
    private ILocator SaveButton => Page.Locator("[data-test='employee-save']");

    public Task Navigate() => Page.GotoAsync(Utils.TestConfig.BaseUrl + "/Employees/Create");

    public async Task Fill(EmployeeFormData data)
    {
        await EmployeeNoInput.FillAsync(data.EmployeeNo);
        await FirstNameInput.FillAsync(data.FirstName);
        await LastNameInput.FillAsync(data.LastName);
        await EmailInput.FillAsync(data.Email);
        await ContactInput.FillAsync(data.ContactNo ?? "");
        await PositionInput.FillAsync(data.Position);
        await DepartmentSelect.SelectOptionAsync(new SelectOptionValue { Label = data.Department });
        await DateHiredInput.FillAsync(data.DateHired);
    }

    public async Task SetPosition(string position) => await PositionInput.FillAsync(position);

    /// <summary>Clears the required text fields (used to test required-field errors).</summary>
    public async Task ClearRequiredFields()
    {
        await EmployeeNoInput.FillAsync("");
        await FirstNameInput.FillAsync("");
        await LastNameInput.FillAsync("");
        await EmailInput.FillAsync("");
        await PositionInput.FillAsync("");
    }

    /// <summary>Save and wait for the next page (use when the form is valid).</summary>
    public async Task SaveAndWait() => await SubmitAndWait(SaveButton);

    /// <summary>Click Save without waiting (use when validation should keep you on the form).</summary>
    public async Task Save() => await ClickSubmit(SaveButton);
}
