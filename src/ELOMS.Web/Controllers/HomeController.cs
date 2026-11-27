using ELOMS.Web.Data;
using ELOMS.Web.Extensions;
using ELOMS.Web.Models.Enums;
using ELOMS.Web.Services;
using ELOMS.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.Web.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    private readonly LeaveBalanceService _balances;
    private readonly RequestQueryService _requests;
    private readonly ApprovalService _approvals;

    public HomeController(AppDbContext db, LeaveBalanceService balances, RequestQueryService requests, ApprovalService approvals)
    {
        _db = db;
        _balances = balances;
        _requests = requests;
        _approvals = approvals;
    }

    /// <summary>Dashboard: what the logged-in user needs to see first.</summary>
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var employeeId = User.GetEmployeeId();
        var model = new DashboardViewModel
        {
            FullName = User.GetFullName(),
            Role = User.IsAdmin() ? "Admin" : User.IsManager() ? "Manager" : "Employee"
        };

        if (employeeId.HasValue)
        {
            var mine = await _requests.GetRequestsAsync(new RequestFilter { EmployeeId = employeeId });
            model.MyPendingCount = mine.Count(r => r.Status == RequestStatus.Pending);
            model.MyApprovedCount = mine.Count(r => r.Status == RequestStatus.Approved);
            model.RecentActivity = mine.Take(5).ToList();
            model.Balances = await _balances.GetBalancesAsync(employeeId.Value, DateTime.Today.Year);
        }

        if (User.IsAdmin() || User.IsManager())
        {
            var filter = new RequestFilter { Statuses = new() { RequestStatus.Pending }, ExcludeEmployeeId = employeeId };
            if (User.IsManager())
            {
                filter.DepartmentId = await _approvals.GetDepartmentIdAsync(employeeId) ?? -1;
            }
            model.PendingApprovalsCount = (await _requests.GetRequestsAsync(filter)).Count;
        }

        if (User.IsAdmin())
        {
            model.ActiveEmployeesCount = await _db.Employees.CountAsync(e => e.IsActive);
            model.DepartmentsCount = await _db.Departments.CountAsync();
            model.RecentActivity = (await _requests.GetRequestsAsync(new RequestFilter())).Take(5).ToList();
        }

        return View(model);
    }

    [AllowAnonymous]
    public IActionResult About() => View();

    [AllowAnonymous]
    public IActionResult Contact() => View();

    [AllowAnonymous]
    public IActionResult Error() => View();
}
