using System.Diagnostics;
using ELOMS.Data;
using ELOMS.Models;
using ELOMS.Controllers.Extensions;
using ELOMS.Models.Enums;
using ELOMS.Data.Services;
using ELOMS.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly LeaveBalanceService _balances;
    private readonly RequestQueryService _requests;
    private readonly ApprovalService _approvals;

    public HomeController(ApplicationDbContext db, LeaveBalanceService balances, RequestQueryService requests, ApprovalService approvals)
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
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
