namespace ELOMS.UITests.Pages;

/// <summary>The dashboard ("/") after signing in. What it shows depends on the role.</summary>
public class DashboardPage : BasePage
{
    public DashboardPage(IPage page) : base(page) { }

    protected override string Path => "/";

    public ILocator Title => Page.Locator("[data-test=dashboard-title]");
    public ILocator Welcome => Page.Locator("[data-test=dashboard-welcome]");

    // Quick buttons
    public ILocator FileLeaveButton => Page.Locator("[data-test=quick-leave]");
    public ILocator FileOvertimeButton => Page.Locator("[data-test=quick-overtime]");
    public ILocator FileUndertimeButton => Page.Locator("[data-test=quick-undertime]");

    // Number cards
    public ILocator MyPendingCount => Page.Locator("[data-test=stat-my-pending]");
    public ILocator MyApprovedCount => Page.Locator("[data-test=stat-my-approved]");
    public ILocator PendingApprovalsCount => Page.Locator("[data-test=stat-pending-approvals]");
    public ILocator ActiveEmployeesCount => Page.Locator("[data-test=stat-employees]");
    public ILocator DepartmentsCount => Page.Locator("[data-test=stat-departments]");

    public ILocator BalanceRows => Page.Locator("[data-test=balance-row]");
    public ILocator RecentTable => Page.Locator("[data-test=recent-table]");
    public ILocator ViewHistoryLink => Page.Locator("[data-test=recent-view-history]");

    /// <summary>A menu link in the top bar, by its data-test name (e.g. "nav-approvals").</summary>
    public ILocator MenuLink(string dataTest) => Page.Locator($"[data-test={dataTest}]");
}
