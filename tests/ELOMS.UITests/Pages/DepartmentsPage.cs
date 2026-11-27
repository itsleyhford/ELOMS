namespace ELOMS.UITests.Pages;

public class DepartmentsPage : BasePage
{
    public DepartmentsPage(IPage page) : base(page) { }

    private ILocator CreateButton => Page.Locator("[data-test='department-create']");
    private ILocator SearchInput => Page.Locator("[data-test='department-search']");
    private ILocator SearchButton => Page.Locator("[data-test='department-search-submit']");
    private ILocator NameInput => Page.Locator("[data-test='department-name-input']");
    private ILocator DescriptionInput => Page.Locator("[data-test='department-description-input']");
    private ILocator SaveButton => Page.Locator("[data-test='department-save']");
    private ILocator DeleteConfirmButton => Page.Locator("[data-test='delete-confirm-button']");
    private ILocator DeleteWarning => Page.Locator("[data-test='delete-warning']");
    private ILocator Rows => Page.Locator("[data-test='department-row']");
    private ILocator Row(string name) =>
        Rows.Filter(new() { Has = Page.Locator("[data-test='department-name']", new() { HasTextRegex = new System.Text.RegularExpressions.Regex($"^{System.Text.RegularExpressions.Regex.Escape(name)}$") }) });

    public Task Navigate() => Open("/Departments");

    /// <summary>Opens the list and searches for the text.</summary>
    public async Task Search(string text)
    {
        await Navigate();
        await SearchInput.FillAsync(text);
        await SubmitAndWait(SearchButton);
    }

    public async Task OpenCreateForm() => await CreateButton.ClickAsync();

    /// <summary>Fills the department form and clicks Save (stays on the page when invalid).</summary>
    public async Task FillAndSave(string name, string description)
    {
        await NameInput.FillAsync(name);
        await DescriptionInput.FillAsync(description);
        await ClickSubmit(SaveButton);
    }

    public async Task Create(string name, string description)
    {
        await Navigate();
        await OpenCreateForm();
        await NameInput.FillAsync(name);
        await DescriptionInput.FillAsync(description);
        await SubmitAndWait(SaveButton);
    }

    public async Task Edit(string currentName, string newName, string newDescription)
    {
        await Search(currentName);
        await Row(currentName).Locator("[data-test='department-edit']").ClickAsync();
        await NameInput.FillAsync(newName);
        await DescriptionInput.FillAsync(newDescription);
        await SubmitAndWait(SaveButton);
    }

    public async Task OpenDelete(string name)
    {
        await Search(name);
        await Row(name).Locator("[data-test='department-delete']").ClickAsync();
    }

    public async Task ConfirmDelete() => await SubmitAndWait(DeleteConfirmButton);

    public Task<bool> IsDeleteDisabled() => DeleteConfirmButton.IsDisabledAsync();

    public async Task<string> GetDeleteWarning() => (await DeleteWarning.InnerTextAsync()).Trim();

    public async Task<bool> RowExists(string name)
    {
        await Search(name);
        return await Row(name).CountAsync() > 0;
    }

    public async Task<string> GetDescription(string name) =>
        (await Row(name).Locator("td").Nth(1).InnerTextAsync()).Trim();
}
