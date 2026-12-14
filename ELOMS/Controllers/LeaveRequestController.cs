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
public class LeaveRequestController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly LeaveDayCalculator _calculator;
    private readonly LeaveBalanceService _balances;
    private readonly RequestValidationService _rules;
    private readonly ApprovalService _approvals;
    private readonly IAiAssistant _ai;

    public LeaveRequestController(ApplicationDbContext db, LeaveDayCalculator calculator, LeaveBalanceService balances,
        RequestValidationService rules, ApprovalService approvals, IAiAssistant ai)
    {
        _db = db;
        _calculator = calculator;
        _balances = balances;
        _rules = rules;
        _approvals = approvals;
        _ai = ai;
    }

    /// <summary>Employees and managers see their own leave requests; the Admin sees everyone's.</summary>
    public async Task<IActionResult> Index(RequestStatus? status, string? search, int? departmentId, int page = 1)
    {
        var employeeId = User.GetEmployeeId();
        var query = _db.LeaveRequests.Include(r => r.LeaveType).Include(r => r.Employee).AsQueryable();
        if (!User.IsAdmin())
        {
            query = query.Where(r => r.EmployeeId == employeeId);
        }
        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status);
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(r => r.Reason.Contains(s) || r.Employee!.FirstName.Contains(s) || r.Employee.LastName.Contains(s) || r.LeaveType!.Name.Contains(s));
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
        if (employeeId.HasValue)
        {
            ViewData["Balances"] = await _balances.GetBalancesAsync(employeeId.Value, DateTime.Today.Year);
        }
        return View("LeaveRequestListView", await PagedResult<LeaveRequest>.CreateAsync(query.OrderByDescending(r => r.CreatedAt), page));
    }

    public async Task<IActionResult> Details(int id)
    {
        var request = await _db.LeaveRequests
            .Include(r => r.LeaveType).Include(r => r.Employee).Include(r => r.ProcessedBy).ThenInclude(u => u!.Employee)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (request == null) return NotFound();
        if (!await CanViewAsync(request.EmployeeId, request.Employee!.DepartmentId)) return Forbid();
        return View("DetailsLeaveRequestView", request);
    }

    public async Task<IActionResult> Create()
    {
        if (User.GetEmployeeId() == null)
        {
            TempData["Error"] = "Only employees can file requests. The Admin account has no employee record.";
            return RedirectToAction(nameof(Index));
        }
        var model = new LeaveRequestFormViewModel { StartDate = DateTime.Today, EndDate = DateTime.Today };
        await FillLeaveTypesAsync(model);
        return View("AddLeaveRequestView", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LeaveRequestFormViewModel model)
    {
        var employeeId = User.GetEmployeeId();
        if (employeeId == null) return Forbid();

        var totalDays = ModelState.IsValid ? await ValidateLeaveAsync(model, employeeId.Value, null) : 0;
        if (!ModelState.IsValid)
        {
            await FillLeaveTypesAsync(model);
            return View("AddLeaveRequestView", model);
        }

        var request = new LeaveRequest
        {
            EmployeeId = employeeId.Value,
            LeaveTypeId = model.LeaveTypeId!.Value,
            StartDate = model.StartDate!.Value.Date,
            EndDate = model.EndDate!.Value.Date,
            TotalDays = totalDays,
            Reason = model.Reason.Trim(),
            Status = RequestStatus.Pending
        };
        _db.LeaveRequests.Add(request);
        await _db.SaveChangesAsync();

        _db.RequestLogs.Add(ApprovalService.CreateLog(RequestKind.Leave, request.Id, RequestAction.Submitted,
            null, RequestStatus.Pending, User.GetUserId(), null, DateTime.Now));
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Leave request submitted ({totalDays:0.#} working day/s). Status: Pending.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var request = await _db.LeaveRequests.FindAsync(id);
        if (request == null) return NotFound();
        if (!_rules.IsOwnRequest(request.EmployeeId, User.GetEmployeeId())) return Forbid();
        if (!_rules.CanModify(request.Status))
        {
            TempData["Error"] = "Only pending requests can be edited.";
            return RedirectToAction(nameof(Index));
        }

        var model = new LeaveRequestFormViewModel
        {
            Id = request.Id, LeaveTypeId = request.LeaveTypeId, StartDate = request.StartDate,
            EndDate = request.EndDate, Reason = request.Reason
        };
        await FillLeaveTypesAsync(model);
        return View("EditLeaveRequestView", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LeaveRequestFormViewModel model)
    {
        var request = await _db.LeaveRequests.FindAsync(id);
        if (request == null) return NotFound();
        // Ownership is checked against the database row, never against a hidden field.
        if (!_rules.IsOwnRequest(request.EmployeeId, User.GetEmployeeId())) return Forbid();
        if (!_rules.CanModify(request.Status))
        {
            TempData["Error"] = "Only pending requests can be edited.";
            return RedirectToAction(nameof(Index));
        }

        model.Id = id;
        var totalDays = ModelState.IsValid ? await ValidateLeaveAsync(model, request.EmployeeId, id) : 0;
        if (!ModelState.IsValid)
        {
            await FillLeaveTypesAsync(model);
            return View("EditLeaveRequestView", model);
        }

        request.LeaveTypeId = model.LeaveTypeId!.Value;
        request.StartDate = model.StartDate!.Value.Date;
        request.EndDate = model.EndDate!.Value.Date;
        request.TotalDays = totalDays;
        request.Reason = model.Reason.Trim();
        request.UpdatedAt = DateTime.Now;
        _db.RequestLogs.Add(ApprovalService.CreateLog(RequestKind.Leave, id, RequestAction.Edited,
            RequestStatus.Pending, RequestStatus.Pending, User.GetUserId(), null, DateTime.Now));
        await _db.SaveChangesAsync();

        TempData["Success"] = "Leave request updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Cancel(int id)
    {
        var request = await _db.LeaveRequests.Include(r => r.LeaveType).FirstOrDefaultAsync(r => r.Id == id);
        if (request == null) return NotFound();
        if (!_rules.IsOwnRequest(request.EmployeeId, User.GetEmployeeId())) return Forbid();
        return View("CancelLeaveRequestView", request);
    }

    [HttpPost, ActionName("Cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelConfirmed(int id)
    {
        var request = await _db.LeaveRequests.FindAsync(id);
        if (request == null) return NotFound();
        if (!_rules.IsOwnRequest(request.EmployeeId, User.GetEmployeeId())) return Forbid();
        if (!_rules.CanModify(request.Status))
        {
            TempData["Error"] = "Only pending requests can be cancelled.";
            return RedirectToAction(nameof(Index));
        }

        _db.RequestLogs.Add(_approvals.ApplyCancel(request, User.GetUserId(), DateTime.Now));
        await _db.SaveChangesAsync();
        TempData["Success"] = "Leave request cancelled.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// AJAX: GET /LeaveRequest/Balance?leaveTypeId=1&amp;year=2026
    /// Returns the logged-in employee's remaining balance for the selected leave type.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Balance(int leaveTypeId, int? year)
    {
        var employeeId = User.GetEmployeeId();
        if (employeeId == null)
        {
            return Json(new { success = false, message = "No employee record for this account." });
        }
        var balance = await _balances.GetOrCreateBalanceAsync(employeeId.Value, leaveTypeId, year ?? DateTime.Today.Year);
        if (balance == null)
        {
            return Json(new { success = false, message = "Leave type not found." });
        }
        return Json(new
        {
            success = true,
            leaveType = balance.LeaveType?.Name,
            year = balance.Year,
            allocated = balance.AllocatedDays,
            used = balance.UsedDays,
            remaining = _balances.GetRemaining(balance),
            requiresAttachment = balance.LeaveType?.RequiresAttachment ?? false
        });
    }

    /// <summary>AJAX (AI bonus): turns short notes into a professional reason.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImproveReason([FromBody] AiReasonViewModel input)
    {
        if (!_ai.IsEnabled || string.IsNullOrWhiteSpace(input.Notes))
        {
            return Json(new { success = false, message = "AI assistant is not available right now. You can still type the reason yourself." });
        }
        var text = await _ai.ImproveReasonAsync(input.Notes, "leave");
        return text == null
            ? Json(new { success = false, message = "AI assistant is not available right now. You can still type the reason yourself." })
            : Json(new { success = true, text });
    }

    /// <summary>
    /// Applies business rules 1-4 and adds errors to ModelState. Returns the working days.
    /// </summary>
    private async Task<decimal> ValidateLeaveAsync(LeaveRequestFormViewModel model, int employeeId, int? excludeId)
    {
        var leaveType = await _db.LeaveTypes.FindAsync(model.LeaveTypeId);
        if (leaveType == null)
        {
            ModelState.AddModelError(nameof(model.LeaveTypeId), "Please select a valid leave type.");
            return 0;
        }

        var start = model.StartDate!.Value.Date;
        var end = model.EndDate!.Value.Date;

        // Rule 1: date order and late filing.
        var dateError = _rules.ValidateLeaveDates(start, end, DateTime.Today, leaveType.IsSickLeave);
        if (dateError != null)
        {
            ModelState.AddModelError(dateError.StartsWith("End") ? nameof(model.EndDate) : nameof(model.StartDate), dateError);
            return 0;
        }

        // Rule 2: count working days only.
        decimal totalDays = _calculator.CountWorkingDays(start, end);

        // Rule 3: balance of the year in which the leave starts.
        var balance = await _balances.GetOrCreateBalanceAsync(employeeId, leaveType.Id, start.Year);
        var remaining = balance == null ? 0 : _balances.GetRemaining(balance);
        var balanceError = _rules.ValidateBalance(totalDays, remaining);
        if (balanceError != null)
        {
            ModelState.AddModelError(nameof(model.EndDate), balanceError);
            return 0;
        }

        // Rule 4: no overlap with another Pending/Approved leave.
        var existing = await _db.LeaveRequests
            .Where(r => r.EmployeeId == employeeId && r.StartDate <= end && r.EndDate >= start)
            .ToListAsync();
        if (_rules.HasOverlap(start, end, existing, excludeId))
        {
            ModelState.AddModelError(nameof(model.StartDate), "You already have a pending or approved leave that overlaps these dates.");
            return 0;
        }

        return totalDays;
    }

    private Task<bool> CanViewAsync(int ownerEmployeeId, int ownerDepartmentId) =>
        _approvals.CanViewAsync(User.IsAdmin(), User.IsManager(), User.GetEmployeeId(), ownerEmployeeId, ownerDepartmentId);

    private async Task FillLeaveTypesAsync(LeaveRequestFormViewModel model)
    {
        model.LeaveTypes = new SelectList(await _db.LeaveTypes.OrderBy(t => t.Name).ToListAsync(), "Id", "Name", model.LeaveTypeId);
    }
}
