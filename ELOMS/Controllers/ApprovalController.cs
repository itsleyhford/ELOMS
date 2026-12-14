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
/// Manager/HR approval queue. Approve and Reject are JSON endpoints called with fetch()
/// from wwwroot/js/approvals.js, so the row updates without reloading the page.
/// </summary>
[Authorize(Roles = "Admin,Manager")]
public class ApprovalController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ApprovalService _approvals;
    private readonly RequestQueryService _requests;

    public ApprovalController(ApplicationDbContext db, ApprovalService approvals, RequestQueryService requests)
    {
        _db = db;
        _approvals = approvals;
        _requests = requests;
    }

    public async Task<IActionResult> Index(RequestKind? kind, string? search, int? departmentId, int page = 1)
    {
        var employeeId = User.GetEmployeeId();
        var filter = new RequestFilter
        {
            Statuses = new() { RequestStatus.Pending },
            Kind = kind,
            Search = search,
            ExcludeEmployeeId = employeeId // rule 8: own requests never appear in your queue
        };
        if (User.IsAdmin())
        {
            // The Admin sees every department and may narrow the queue to one of them.
            filter.DepartmentId = departmentId;
            ViewData["Departments"] = new SelectList(await _db.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", departmentId);
        }
        else
        {
            // A manager only sees employees of their own department (-1 = no department = nothing).
            filter.DepartmentId = await _approvals.GetDepartmentIdAsync(employeeId) ?? -1;
        }

        var items = (await _requests.GetRequestsAsync(filter)).OrderBy(i => i.FiledAt);
        ViewData["Kind"] = kind;
        ViewData["Search"] = search;
        return View("ApprovalListView", PagedResult<HistoryItemViewModel>.Create(items, page, 15));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Approve([FromBody] ApprovalActionViewModel input) => Process(input, approve: true);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reject([FromBody] ApprovalActionViewModel input) => Process(input, approve: false);

    private async Task<IActionResult> Process(ApprovalActionViewModel input, bool approve)
    {
        var role = User.IsAdmin() ? UserRole.Admin : UserRole.Manager;
        var result = await _approvals.ProcessAsync(input.Kind, input.Id, approve,
            User.GetUserId(), role, User.GetEmployeeId(), input.Remarks);

        if (!result.Success)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
        }
        return Json(new
        {
            success = result.Success,
            message = result.Message,
            status = result.NewStatus?.ToString(),
            processedBy = User.GetFullName(),
            processedAt = DateTime.Now.ToString("MMM d, yyyy h:mm tt")
        });
    }
}
