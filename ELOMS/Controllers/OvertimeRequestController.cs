using ELOMS.Data;
using ELOMS.Controllers.Extensions;
using ELOMS.Models;
using ELOMS.Models.Enums;
using ELOMS.Data.Services;
using ELOMS.Data.Services.Ai;
using ELOMS.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.Controllers;

[Authorize]
public class OvertimeRequestController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly RequestValidationService _rules;
    private readonly ApprovalService _approvals;
    private readonly IAiAssistant _ai;

    public OvertimeRequestController(ApplicationDbContext db, RequestValidationService rules, ApprovalService approvals, IAiAssistant ai)
    {
        _db = db;
        _rules = rules;
        _approvals = approvals;
        _ai = ai;
    }

    public async Task<IActionResult> Index(RequestStatus? status, string? search, int? departmentId, int page = 1)
    {
        var query = _db.OvertimeRequests.Include(r => r.Employee).AsQueryable();
        if (!User.IsAdmin())
        {
            var employeeId = User.GetEmployeeId();
            query = query.Where(r => r.EmployeeId == employeeId);
        }
        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status);
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(r => r.Reason.Contains(s) || r.Employee!.FirstName.Contains(s) || r.Employee.LastName.Contains(s));
        }
        if (User.IsAdmin())
        {
            // Only the Admin lists every employee's requests, so only the Admin filters by department.
            if (departmentId.HasValue)
            {
                query = query.Where(r => r.Employee!.DepartmentId == departmentId);
            }
            ViewData["Departments"] = new SelectList(await _db.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", departmentId);
        }
        ViewData["Search"] = search;
        ViewData["Status"] = status;
        return View("OvertimeRequestListView", await PagedResult<OvertimeRequest>.CreateAsync(query.OrderByDescending(r => r.CreatedAt), page));
    }

    public async Task<IActionResult> Details(int id)
    {
        var request = await _db.OvertimeRequests.Include(r => r.Employee)
            .Include(r => r.ProcessedBy).ThenInclude(u => u!.Employee)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (request == null) return NotFound();
        if (!await CanViewAsync(request.EmployeeId, request.Employee!.DepartmentId)) return Forbid();
        return View("DetailsOvertimeRequestView", request);
    }

    public IActionResult Create()
    {
        if (User.GetEmployeeId() == null)
        {
            TempData["Error"] = "Only employees can file requests. The Admin account has no employee record.";
            return RedirectToAction(nameof(Index));
        }
        return View("AddOvertimeRequestView", new OvertimeRequestFormViewModel
        {
            OtDate = DateTime.Today,
            StartTime = new TimeSpan(17, 0, 0),
            EndTime = new TimeSpan(19, 0, 0)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OvertimeRequestFormViewModel model)
    {
        var employeeId = User.GetEmployeeId();
        if (employeeId == null) return Forbid();

        ValidateOvertime(model);
        if (!ModelState.IsValid)
        {
            return View("AddOvertimeRequestView", model);
        }

        var request = new OvertimeRequest
        {
            EmployeeId = employeeId.Value,
            OtDate = model.OtDate!.Value.Date,
            StartTime = model.StartTime!.Value,
            EndTime = model.EndTime!.Value,
            Hours = _rules.CalculateOvertimeHours(model.StartTime.Value, model.EndTime.Value),
            Reason = model.Reason.Trim(),
            Status = RequestStatus.Pending
        };
        _db.OvertimeRequests.Add(request);
        await _db.SaveChangesAsync();
        _db.RequestLogs.Add(ApprovalService.CreateLog(RequestKind.Overtime, request.Id, RequestAction.Submitted,
            null, RequestStatus.Pending, User.GetUserId(), null, DateTime.Now));
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Overtime request submitted ({request.Hours:0.0} hours). Status: Pending.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var request = await _db.OvertimeRequests.FindAsync(id);
        if (request == null) return NotFound();
        if (!_rules.IsOwnRequest(request.EmployeeId, User.GetEmployeeId())) return Forbid();
        if (!_rules.CanModify(request.Status))
        {
            TempData["Error"] = "Only pending requests can be edited.";
            return RedirectToAction(nameof(Index));
        }
        return View("EditOvertimeRequestView", new OvertimeRequestFormViewModel
        {
            Id = request.Id, OtDate = request.OtDate, StartTime = request.StartTime, EndTime = request.EndTime, Reason = request.Reason
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OvertimeRequestFormViewModel model)
    {
        var request = await _db.OvertimeRequests.FindAsync(id);
        if (request == null) return NotFound();
        if (!_rules.IsOwnRequest(request.EmployeeId, User.GetEmployeeId())) return Forbid();
        if (!_rules.CanModify(request.Status))
        {
            TempData["Error"] = "Only pending requests can be edited.";
            return RedirectToAction(nameof(Index));
        }

        model.Id = id;
        ValidateOvertime(model);
        if (!ModelState.IsValid)
        {
            return View("EditOvertimeRequestView", model);
        }

        request.OtDate = model.OtDate!.Value.Date;
        request.StartTime = model.StartTime!.Value;
        request.EndTime = model.EndTime!.Value;
        request.Hours = _rules.CalculateOvertimeHours(request.StartTime, request.EndTime);
        request.Reason = model.Reason.Trim();
        request.UpdatedAt = DateTime.Now;
        _db.RequestLogs.Add(ApprovalService.CreateLog(RequestKind.Overtime, id, RequestAction.Edited,
            RequestStatus.Pending, RequestStatus.Pending, User.GetUserId(), null, DateTime.Now));
        await _db.SaveChangesAsync();
        TempData["Success"] = "Overtime request updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Cancel(int id)
    {
        var request = await _db.OvertimeRequests.FindAsync(id);
        if (request == null) return NotFound();
        if (!_rules.IsOwnRequest(request.EmployeeId, User.GetEmployeeId())) return Forbid();
        return View("CancelOvertimeRequestView", request);
    }

    [HttpPost, ActionName("Cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelConfirmed(int id)
    {
        var request = await _db.OvertimeRequests.FindAsync(id);
        if (request == null) return NotFound();
        if (!_rules.IsOwnRequest(request.EmployeeId, User.GetEmployeeId())) return Forbid();
        if (!_rules.CanModify(request.Status))
        {
            TempData["Error"] = "Only pending requests can be cancelled.";
            return RedirectToAction(nameof(Index));
        }
        _db.RequestLogs.Add(_approvals.ApplyCancel(request, User.GetUserId(), DateTime.Now));
        await _db.SaveChangesAsync();
        TempData["Success"] = "Overtime request cancelled.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImproveReason([FromBody] AiReasonViewModel input)
    {
        const string unavailable = "AI assistant is not available right now. You can still type the reason yourself.";
        if (!_ai.IsEnabled || string.IsNullOrWhiteSpace(input.Notes))
        {
            return Json(new { success = false, message = unavailable });
        }
        var text = await _ai.ImproveReasonAsync(input.Notes, "overtime");
        return text == null ? Json(new { success = false, message = unavailable }) : Json(new { success = true, text });
    }

    /// <summary>Business rule 5 (hours 0.5–8.0 in 0.5 steps). Errors are shown under End Time.</summary>
    private void ValidateOvertime(OvertimeRequestFormViewModel model)
    {
        if (!ModelState.IsValid) return; // required/format errors first
        var error = _rules.ValidateOvertime(model.StartTime!.Value, model.EndTime!.Value);
        if (error != null)
        {
            ModelState.AddModelError(nameof(model.EndTime), error);
        }
    }

    private Task<bool> CanViewAsync(int ownerEmployeeId, int ownerDepartmentId) =>
        _approvals.CanViewAsync(User.IsAdmin(), User.IsManager(), User.GetEmployeeId(), ownerEmployeeId, ownerDepartmentId);
}
