using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Dashboard;

// The dashboard shows different cards for each role.
[TestFixture]
[Category("Dashboard")]
public class DashboardTests : BaseTest
{
    private DashboardPage _dashboard = null!;

    [SetUp]
    public void CreatePageObject()
    {
        _dashboard = new DashboardPage(Page);
    }

    [Test, Order(1), Category("smoke")]
    public async Task Employee_SeesOwnCountsBalancesAndQuickButtons()
    {
        await LoginAsAsync(TestConfig.EmployeeUser);
        await _dashboard.GoToAsync();

        var welcome = await _dashboard.Welcome.InnerTextAsync();
        var pending = await _dashboard.MyPendingCount.InnerTextAsync();
        var balanceRows = await _dashboard.BalanceRows.CountAsync();
        var quickButtons = await _dashboard.FileLeaveButton.CountAsync()
                         + await _dashboard.FileOvertimeButton.CountAsync()
                         + await _dashboard.FileUndertimeButton.CountAsync();
        var adminCards = await _dashboard.ActiveEmployeesCount.CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(welcome, Does.Contain(TestConfig.EmployeeFullName));
            Assert.That(int.TryParse(pending, out _), Is.True, "Pending count is a number");
            Assert.That(balanceRows, Is.GreaterThan(0), "Leave balances are listed");
            Assert.That(quickButtons, Is.EqualTo(3), "File Leave / Overtime / Undertime buttons");
            Assert.That(adminCards, Is.EqualTo(0), "Employees do not see admin numbers");
        });
    }

    // [TestCase] runs once per quick button; each must open the right form.
    [Order(2), Category("regression")]
    [TestCase("quick-leave", "/LeaveRequest/Create")]
    [TestCase("quick-overtime", "/OvertimeRequest/Create")]
    [TestCase("quick-undertime", "/UndertimeRequest/Create")]
    public async Task Employee_QuickButton_OpensTheForm(string buttonDataTest, string expectedPath)
    {
        await LoginAsAsync(TestConfig.EmployeeUser);
        await _dashboard.GoToAsync();

        await _dashboard.MenuLink(buttonDataTest).ClickAsync();

        Assert.That(Page.Url, Does.Contain(expectedPath));
    }

    [Test, Order(3), Category("regression")]
    public async Task Employee_ViewHistoryLink_OpensHistory()
    {
        await LoginAsAsync(TestConfig.EmployeeUser);
        await _dashboard.GoToAsync();

        await _dashboard.ViewHistoryLink.ClickAsync();

        Assert.That(Page.Url, Does.Contain("/RequestHistory"));
    }

    [Test, Order(4), Category("smoke")]
    public async Task Manager_SeesPendingApprovalsCard()
    {
        await LoginAsAsync(TestConfig.ManagerUser);
        await _dashboard.GoToAsync();

        var pendingApprovals = await _dashboard.PendingApprovalsCount.InnerTextAsync();
        var role = await _dashboard.NavRole.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(role, Is.EqualTo("Manager"));
            Assert.That(int.TryParse(pendingApprovals, out _), Is.True);
        });
    }

    [Test, Order(5), Category("smoke")]
    public async Task Admin_SeesEmployeeAndDepartmentCounts()
    {
        await LoginAsAsync(TestConfig.AdminUser);
        await _dashboard.GoToAsync();

        var employees = await _dashboard.ActiveEmployeesCount.InnerTextAsync();
        var departments = await _dashboard.DepartmentsCount.InnerTextAsync();
        var role = await _dashboard.NavRole.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(role, Is.EqualTo("Admin"));
            Assert.That(int.Parse(employees), Is.GreaterThan(0));
            Assert.That(int.Parse(departments), Is.GreaterThanOrEqualTo(4), "4 departments are seeded");
        });
    }
}
