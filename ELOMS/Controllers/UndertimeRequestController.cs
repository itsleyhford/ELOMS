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
public class UndertimeRequestController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly RequestValidationService _rules;
    private readonly ApprovalService _approvals;
    private readonly IAiAssistant _ai;

    public UndertimeRequestController(ApplicationDbContext db, RequestValidationService rules, ApprovalService approvals, IAiAssistant ai)
    {
        _db = db;
        _rules = rules;
        _approvals = approvals;
        _ai = ai;
    }

    public async Task<IActionResult> Index(RequestStatus? status, string? search, int? departmentId, int page = 1)
    {
        var query = _db.UndertimeRequests.Include(r => r.Employee).AsQueryable();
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
        return View("UndertimeRequestListView", await PagedResult<UndertimeRequest>.CreateAsync(query.OrderByDescending(r => r.CreatedAt), page));
    }

    public async Task<IActionResult> Details(int id)
    {
        var request = await _db.UndertimeRequests.Include(r => r.Employee)
            .Include(r => r.ProcessedBy).ThenInclude(u => u!.Employee)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (request == null) return NotFound();
        if (!await CanViewAsync(request.EmployeeId, request.Employee!.DepartmentId)) return Forbid();
        return View("DetailsUndertimeRequestView", request);
    }

    public IActionResult Create()
    {
        if (User.GetEmployeeId() == null)
        {
            TempData["Error"] = "Only employees can file requests. The Admin account has no employee record.";
            return RedirectToAction(nameof(Index));
        }
        return View("AddUndertimeRequestView", new UndertimeRequestFormViewModel
        {
            UtDate = DateTime.Today,
            RequestedTimeOut = new TimeSpan(16, 0, 0)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UndertimeRequestFormViewModel model)
    {
        var employeeId = User.GetEmployeeId();
        if (employeeId == null) return Forbid();

        ValidateUndertime(model);
        if (!ModelState.IsValid)
        {
            return View("AddUndertimeRequestView", model);
        }

        var request = new UndertimeRequest
        {
            EmployeeId = employeeId.Value,
            UtDate = model.UtDate!.Value.Date,
            RequestedTimeOut = model.RequestedTimeOut!.Value,
            Hours = _rules.CalculateUndertimeHours(model.RequestedTimeOut.Value),
            Reason = model.Reason.Trim(),
            Status = RequestStatus.Pending
        };
        _db.UndertimeRequests.Add(request);
        await _db.SaveChangesAsync();
        _db.RequestLogs.Add(ApprovalService.CreateLog(RequestKind.Undertime, request.Id, RequestAction.Submitted,
            null, RequestStatus.Pending, User.GetUserId(), null, DateTime.Now));
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Undertime request submitted ({request.Hours:0.##} hours). Status: Pending.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var request = await _db.UndertimeRequests.FindAsync(id);
        if (request == null) return NotFound();
        if (!_rules.IsOwnRequest(request.EmployeeId, User.GetEmployeeId())) return Forbid();
        if (!_rules.CanModify(request.Status))
        {
            TempData["Error"] = "Only pending requests can be edited.";
            return RedirectToAction(nameof(Index));
        }
        return View("EditUndertimeRequestView", new UndertimeRequestFormViewModel
        {
            Id = request.Id, UtDate = request.UtDate, RequestedTimeOut = request.RequestedTimeOut, Reason = request.Reason
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UndertimeRequestFormViewModel model)
    {
        var request = await _db.UndertimeRequests.FindAsync(id);
        if (request == null) return NotFound();
        if (!_rules.IsOwnRequest(request.EmployeeId, User.GetEmployeeId())) return Forbid();
        if (!_rules.CanModify(request.Status))
        {
            TempData["Error"] = "Only pending requests can be edited.";
            return RedirectToAction(nameof(Index));
        }

        model.Id = id;
        ValidateUndertime(model);
        if (!ModelState.IsValid)
        {
            return View("EditUndertimeRequestView", model);
        }

        request.UtDate = model.UtDate!.Value.Date;
        request.RequestedTimeOut = model.RequestedTimeOut!.Value;
        request.Hours = _rules.CalculateUndertimeHours(request.RequestedTimeOut);
        request.Reason = model.Reason.Trim();
        request.UpdatedAt = DateTime.Now;
        _db.RequestLogs.Add(ApprovalService.CreateLog(RequestKind.Undertime, id, RequestAction.Edited,
            RequestStatus.Pending, RequestStatus.Pending, User.GetUserId(), null, DateTime.Now));
        await _db.SaveChangesAsync();
        TempData["Success"] = "Undertime request updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Cancel(int id)
    {
        var request = await _db.UndertimeRequests.FindAsync(id);
        if (request == null) return NotFound();
        if (!_rules.IsOwnRequest(request.EmployeeId, User.GetEmployeeId())) return Forbid();
        return View("CancelUndertimeRequestView", request);
    }

    [HttpPost, ActionName("Cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelConfirmed(int id)
    {
        var request = await _db.UndertimeRequests.FindAsync(id);
        if (request == null) return NotFound();
        if (!_rules.IsOwnRequest(request.EmployeeId, User.GetEmployeeId())) return Forbid();
        if (!_rules.CanModify(request.Status))
        {
            TempData["Error"] = "Only pending requests can be cancelled.";
            return RedirectToAction(nameof(Index));
        }
        _db.RequestLogs.Add(_approvals.ApplyCancel(request, User.GetUserId(), DateTime.Now));
        await _db.SaveChangesAsync();
        TempData["Success"] = "Undertime request cancelled.";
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
        var text = await _ai.ImproveReasonAsync(input.Notes, "undertime");
        return text == null ? Json(new { success = false, message = unavailable }) : Json(new { success = true, text });
    }

    /// <summary>Business rule 6 (0.5–4.0 hours before the 5:00 PM shift end).</summary>
    private void ValidateUndertime(UndertimeRequestFormViewModel model)
    {
        if (!ModelState.IsValid) return; // required/format errors first
        var error = _rules.ValidateUndertime(model.RequestedTimeOut!.Value);
        if (error != null)
        {
            ModelState.AddModelError(nameof(model.RequestedTimeOut), error);
        }
    }

    private Task<bool> CanViewAsync(int ownerEmployeeId, int ownerDepartmentId) =>
        _approvals.CanViewAsync(User.IsAdmin(), User.IsManager(), User.GetEmployeeId(), ownerEmployeeId, ownerDepartmentId);
}
