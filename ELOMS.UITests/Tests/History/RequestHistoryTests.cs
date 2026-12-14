using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.History;

// Request History: one list for leave, overtime and undertime, with filters and a timeline.
// Uses the seed data (every demo employee has requests in several statuses).
[TestFixture]
[Category("History")]
public class RequestHistoryTests : BaseTest
{
    private RequestHistoryPage _history = null!;

    [SetUp]
    public void CreatePageObject()
    {
        _history = new RequestHistoryPage(Page);
    }

    [Test, Order(1), Category("smoke")]
    public async Task Employee_SeesOnlyOwnRequests()
    {
        await LoginAsAsync(TestConfig.EmployeeUser);
        await _history.GoToAsync();

        var rows = await _history.Rows.CountAsync();
        var employeeCells = await _history.Rows.Locator("td:nth-child(2) div").AllInnerTextsAsync();

        Assert.Multiple(() =>
        {
            Assert.That(rows, Is.GreaterThan(0));
            Assert.That(employeeCells, Has.All.EqualTo(TestConfig.EmployeeFullName));
        });
    }

    // [TestCase] runs once per request type.
    [Order(2), Category("regression")]
    [TestCase("Leave")]
    [TestCase("Overtime")]
    [TestCase("Undertime")]
    public async Task FilterByType_ShowsOnlyThatType(string kind)
    {
        await LoginAsAsync(TestConfig.EmployeeUser);

        await _history.FilterAsync(kind: kind);
        var kinds = await _history.ReadAllKindsAsync();

        Assert.Multiple(() =>
        {
            Assert.That(kinds, Is.Not.Empty);
            Assert.That(kinds, Has.All.EqualTo(kind));
        });
    }

    [Order(3), Category("regression")]
    [TestCase("Approved")]
    [TestCase("Rejected")]
    public async Task FilterByStatus_ShowsOnlyThatStatus(string status)
    {
        // The manager sees the whole IT department, which has Approved and Rejected requests in the seed data.
        await LoginAsAsync(TestConfig.ManagerUser);

        await _history.FilterAsync(status: status);
        var statuses = await _history.ReadAllStatusesAsync();

        Assert.Multiple(() =>
        {
            Assert.That(statuses, Is.Not.Empty);
            Assert.That(statuses, Has.All.EqualTo(status));
        });
    }

    [Test, Order(4), Category("regression")]
    public async Task Search_WithNoMatch_ShowsEmptyMessage()
    {
        await LoginAsAsync(TestConfig.EmployeeUser);

        await _history.FilterAsync(search: "no request has this text " + TestData.Stamp());
        var rows = await _history.Rows.CountAsync();
        var empty = await _history.EmptyRow.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(rows, Is.EqualTo(0));
            Assert.That(empty, Is.EqualTo("No requests match these filters."));
        });
    }

    [Test, Order(5), Category("regression")]
    public async Task Details_ShowsTimeline()
    {
        await LoginAsAsync(TestConfig.EmployeeUser);
        await _history.GoToAsync();

        await _history.DetailsButtonOf(_history.Rows.First).ClickAsync();
        var items = await _history.TimelineItems.CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(Page.Url, Does.Contain("/RequestHistory/Details"));
            Assert.That(items, Is.GreaterThan(0), "Every request has at least a 'Submitted' entry");
        });
    }

    [Test, Order(6), Category("regression")]
    public async Task Admin_FilterByDepartment_ShowsOnlyThatDepartment()
    {
        await LoginAsAsync(TestConfig.AdminUser);
        await _history.GoToAsync();

        // Only the Admin gets the department filter.
        await _history.DepartmentFilter.SelectOptionAsync(new SelectOptionValue { Label = "Finance" });
        await _history.SearchButton.ClickAsync();
        await Page.WaitForURLAsync("**departmentId=**");
        var departments = await _history.Rows.Locator("td:nth-child(2) small").AllInnerTextsAsync();

        Assert.Multiple(() =>
        {
            Assert.That(departments, Is.Not.Empty, "The seed data has Finance requests");
            Assert.That(departments, Has.All.EqualTo("Finance"));
        });
    }
}
