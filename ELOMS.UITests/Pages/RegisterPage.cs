namespace ELOMS.UITests.Pages;

/// <summary>Page object for /Account/Register (the "Create account" side of the sign-in card).</summary>
public class RegisterPage : BasePage
{
    public RegisterPage(IPage page) : base(page) { }

    protected override string Path => "/Account/Register";

    // The register form shares the page with the login form, so start every locator here.
    private ILocator Form => Page.Locator("[data-test=register-form]");
    public ILocator FirstNameInput => Form.Locator("[data-test=register-firstname]");
    public ILocator LastNameInput => Form.Locator("[data-test=register-lastname]");
    public ILocator EmailInput => Form.Locator("[data-test=register-email]");
    public ILocator DepartmentSelect => Form.Locator("[data-test=register-department]");
    public ILocator PositionInput => Form.Locator("[data-test=register-position]");
    public ILocator UsernameInput => Form.Locator("[data-test=register-username]");
    public ILocator PasswordInput => Form.Locator("[data-test=register-password]");
    public ILocator ConfirmPasswordInput => Form.Locator("[data-test=register-confirm]");
    public ILocator CreateAccountButton => Form.Locator("[data-test=register-submit]");

    /// <summary>The red message under one field of this form, e.g. RegisterErrorFor("Email").</summary>
    public ILocator RegisterErrorFor(string field) => Form.Locator($"[data-valmsg-for='Register.{field}']");

    /// <summary>Fills every field. Pass an empty string to leave a field blank.</summary>
    public async Task FillFormAsync(RegisterData data)
    {
        await FirstNameInput.FillAsync(data.FirstName);
        await LastNameInput.FillAsync(data.LastName);
        await EmailInput.FillAsync(data.Email);
        await DepartmentSelect.SelectOptionAsync(new SelectOptionValue { Label = data.Department });
        await PositionInput.FillAsync(data.Position);
        await UsernameInput.FillAsync(data.Username);
        await PasswordInput.FillAsync(data.Password);
        await ConfirmPasswordInput.FillAsync(data.ConfirmPassword);
    }

    public async Task SubmitAsync()
    {
        await SubmitAsync(CreateAccountButton);
    }
}

/// <summary>The values typed into the register form.</summary>
public record RegisterData(
    string FirstName,
    string LastName,
    string Email,
    string Department,
    string Position,
    string Username,
    string Password,
    string ConfirmPassword)
{
    /// <summary>
    /// A valid form with a username and email that have never been used, so the
    /// "already taken" checks do not fail when the test runs again.
    /// </summary>
    public static RegisterData Unique()
    {
        var stamp = Utils.TestData.Stamp().Replace("-", "");
        return new RegisterData(
            FirstName: "Tess",
            LastName: "Tester" + stamp,
            Email: $"test.{stamp}@example.com",
            Department: "Information Technology",
            Position: "QA Tester",
            Username: $"test.{stamp}",
            Password: "Test@1234",
            ConfirmPassword: "Test@1234");
    }

    /// <summary>A copy of this form with one field changed (used by the data-driven tests).</summary>
    public RegisterData With(string field, string value) => field switch
    {
        "FirstName" => this with { FirstName = value },
        "LastName" => this with { LastName = value },
        "Email" => this with { Email = value },
        "Position" => this with { Position = value },
        "Username" => this with { Username = value },
        "Password" => this with { Password = value, ConfirmPassword = value },
        "ConfirmPassword" => this with { ConfirmPassword = value },
        _ => throw new ArgumentException($"Unknown field {field}")
    };
}
