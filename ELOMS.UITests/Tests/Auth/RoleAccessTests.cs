using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Auth;

// Role-based access: each role only sees and opens the pages it is allowed to use.
// The rows come from TestData (ForbiddenPages, PagesThatNeedLogin, MenuLinksByRole).
[TestFixture]
[Category("Auth")]
public class RoleAccessTests : BaseTest
{
    [Test, Order(1), Category("regression")]
    [TestCaseSource(typeof(TestData), nameof(TestData.PagesThatNeedLogin))]
    public async Task AnonymousVisitor_IsSentToLogin(string path)
    {
        await LogoutAsync();

        await Page.GotoAsync(path);

        Assert.That(Page.Url, Does.Contain("/Account/Login"), $"{path} should need a login");
    }

    [Test, Order(2), Category("regression")]
    [TestCaseSource(typeof(TestData), nameof(TestData.MenuLinksByRole))]
    public async Task MenuShowsOnlyAllowedLinks(string username, string linkDataTest, bool shouldBeVisible)
    {
        await LoginAsAsync(username);
        var dashboard = new DashboardPage(Page);
        await dashboard.GoToAsync();

        var count = await dashboard.MenuLink(linkDataTest).CountAsync();

        Assert.That(count, Is.EqualTo(shouldBeVisible ? 1 : 0), $"{linkDataTest} for {username}");
    }

    [Test, Order(3), Category("regression")]
    [TestCaseSource(typeof(TestData), nameof(TestData.ForbiddenPages))]
    public async Task ForbiddenPage_ShowsAccessDenied(string username, string path)
    {
        await LoginAsAsync(username);

        await Page.GotoAsync(path);
        var accessDenied = new AccessDeniedPage(Page);
        var shown = await accessDenied.Message.IsVisibleAsync();

        Assert.Multiple(() =>
        {
            Assert.That(Page.Url, Does.Contain("/Account/AccessDenied"));
            Assert.That(shown, Is.True, "The Access denied message should show");
        });
    }

    // The Admin account has no employee record, so it cannot file requests.
    [Test, Order(4), Category("regression")]
    public async Task Admin_CannotFileLeave_ShowsMessage()
    {
        await LoginAsAsync(TestConfig.AdminUser);
        var leave = new LeaveRequestPage(Page);

        await leave.OpenCreateFormAsync();
        var toast = await leave.ReadToastAsync();

        Assert.Multiple(() =>
        {
            Assert.That(toast, Does.Contain("Only employees can file requests."));
            Assert.That(Page.Url, Does.Not.Contain("/Create"));
        });
    }

    // An employee may not open another employee's request (here: the manager's own leave).
    [Test, Order(5), Category("regression")]
    public async Task Employee_CannotEditSomeoneElsesRequest()
    {
        await LoginAsAsync(TestConfig.ManagerUser);
        var leave = new LeaveRequestPage(Page);
        await leave.GoToAsync();
        // The manager's first request in their own list (seed data gives Ramon a pending leave).
        var id = await leave.Rows.First.GetAttributeAsync("data-id");

        await LoginAsAsync(TestConfig.EmployeeUser);
        await Page.GotoAsync($"/LeaveRequest/Edit/{id}");

        Assert.That(Page.Url, Does.Contain("/Account/AccessDenied"));
    }
}
