using ELOMS.Data;
using ELOMS.Controllers.Extensions;
using ELOMS.Models.Enums;
using ELOMS.Data.Services;
using ELOMS.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.Controllers;

/// <summary>
/// Request tracking: processed requests (Approved / Rejected / Cancelled) and the
/// request_logs timeline of each request.
/// Admin sees everything, a Manager sees their department, an Employee sees their own.
/// </summary>
[Authorize]
public class RequestHistoryController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly RequestQueryService _requests;
    private readonly ApprovalService _approvals;

    public RequestHistoryController(ApplicationDbContext db, RequestQueryService requests, ApprovalService approvals)
    {
        _db = db;
        _requests = requests;
        _approvals = approvals;
    }

    public async Task<IActionResult> Index(RequestKind? kind, RequestStatus? status, string? search, int? departmentId, int page = 1)
    {
        var filter = new RequestFilter
        {
            Kind = kind,
            Search = search,
            Statuses = status.HasValue
                ? new() { status.Value }
                : new() { RequestStatus.Approved, RequestStatus.Rejected, RequestStatus.Cancelled }
        };
        await ApplyScopeAsync(filter);
        if (User.IsAdmin())
        {
            // Only the Admin sees every department, so only the Admin gets the department filter.
            filter.DepartmentId = departmentId;
            ViewData["Departments"] = new SelectList(await _db.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", departmentId);
        }

        ViewData["Kind"] = kind;
        ViewData["Status"] = status;
        ViewData["Search"] = search;
        return View("RequestHistoryListView", PagedResult<HistoryItemViewModel>.Create(await _requests.GetRequestsAsync(filter), page, 15));
    }

    public async Task<IActionResult> Details(RequestKind kind, int id)
    {
        var request = await _approvals.FindAsync(kind, id);
        if (request?.Employee == null)
        {
            return NotFound();
        }
        if (!await _approvals.CanViewAsync(User.IsAdmin(), User.IsManager(), User.GetEmployeeId(),
                request.EmployeeId, request.Employee.DepartmentId))
        {
            return Forbid();
        }

        var item = (await _requests.GetRequestsAsync(new RequestFilter { Kind = kind, EmployeeId = request.EmployeeId }))
            .First(i => i.Id == id);
        var logs = await _db.RequestLogs.Include(l => l.ActedBy).ThenInclude(u => u!.Employee)
            .Where(l => l.RequestKind == kind && l.RequestId == id)
            .OrderBy(l => l.ActedAt).ThenBy(l => l.Id)
            .ToListAsync();
        return View("DetailsRequestHistoryView", new RequestDetailsViewModel { Request = item, Logs = logs });
    }

    /// <summary>Limits what each role may see (checked on the server).</summary>
    private async Task ApplyScopeAsync(RequestFilter filter)
    {
        if (User.IsAdmin()) return;
        if (User.IsManager())
        {
            filter.DepartmentId = await _approvals.GetDepartmentIdAsync(User.GetEmployeeId()) ?? -1;
            return;
        }
        filter.EmployeeId = User.GetEmployeeId() ?? -1;
    }
}
