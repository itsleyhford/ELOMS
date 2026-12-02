using System.Text;
using ELOMS.Data;
using ELOMS.Models;
using ELOMS.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.Data.Services;

/// <summary>Result of an approve/reject action, returned to the controller (and to AJAX as JSON).</summary>
public record ApprovalResult(bool Success, string Message, RequestStatus? NewStatus = null);

/// <summary>
/// Approve / reject / cancel rules and the request_logs history (business rules 7-11).
/// The rule methods are pure so they can be unit tested; ProcessAsync does the database work.
/// </summary>
public class ApprovalService
{
    private readonly ApplicationDbContext _db;
    private readonly LeaveBalanceService _balances;
    private readonly RequestValidationService _rules;

    public ApprovalService(ApplicationDbContext db, LeaveBalanceService balances, RequestValidationService rules)
    {
        _db = db;
        _balances = balances;
        _rules = rules;
    }

    // ----- Pure rules -----

    /// <summary>
    /// Checks rules 7, 8 and 9. Returns an error message, or null when the action is allowed.
    /// </summary>
    public string? CheckCanProcess(IApprovableRequest request, int? actingEmployeeId, bool approve, string? remarks)
    {
        if (!_rules.CanModify(request.Status))
        {
            return "Only pending requests can be approved or rejected.";
        }
        if (_rules.IsOwnRequest(request.EmployeeId, actingEmployeeId))
        {
            return "You cannot approve or reject your own request.";
        }
        if (!approve && string.IsNullOrWhiteSpace(remarks))
        {
            return "Remarks are required when rejecting a request.";
        }
        return null;
    }

    /// <summary>
    /// Authorization check: an Admin can process any request; a Manager only requests of
    /// employees in their own department. We check this on the server and never trust
    /// values sent by the browser.
    /// </summary>
    public bool CanManage(UserRole role, int? managerDepartmentId, int requestOwnerDepartmentId)
    {
        return role switch
        {
            UserRole.Admin => true,
            UserRole.Manager => managerDepartmentId.HasValue && managerDepartmentId.Value == requestOwnerDepartmentId,
            _ => false
        };
    }

    /// <summary>Builds one request_logs row (rule 11: every status change is logged).</summary>
    public static RequestLog CreateLog(RequestKind kind, int requestId, RequestAction action,
        RequestStatus? fromStatus, RequestStatus toStatus, int actedByUserId, string? remarks, DateTime actedAt)
    {
        return new RequestLog
        {
            RequestKind = kind,
            RequestId = requestId,
            Action = action,
            FromStatus = fromStatus,
            ToStatus = toStatus,
            ActedByUserId = actedByUserId,
            Remarks = string.IsNullOrWhiteSpace(remarks) ? null : remarks.Trim(),
            ActedAt = actedAt
        };
    }

    /// <summary>Changes the request to Approved/Rejected and returns the matching log row.</summary>
    public RequestLog ApplyDecision(IApprovableRequest request, bool approve, int actingUserId, string? remarks, DateTime now)
    {
        var from = request.Status;
        var to = approve ? RequestStatus.Approved : RequestStatus.Rejected;

        request.Status = to;
        request.ProcessedByUserId = actingUserId;
        request.ProcessedAt = now;
        request.Remarks = string.IsNullOrWhiteSpace(remarks) ? null : remarks.Trim();
        request.UpdatedAt = now;

        return CreateLog(request.Kind, request.Id, approve ? RequestAction.Approved : RequestAction.Rejected,
            from, to, actingUserId, remarks, now);
    }

    /// <summary>Owner cancels their own pending request.</summary>
    public RequestLog ApplyCancel(IApprovableRequest request, int actingUserId, DateTime now)
    {
        var from = request.Status;
        request.Status = RequestStatus.Cancelled;
        request.ProcessedByUserId = actingUserId;
        request.ProcessedAt = now;
        request.UpdatedAt = now;
        return CreateLog(request.Kind, request.Id, RequestAction.Cancelled, from, RequestStatus.Cancelled,
            actingUserId, "Cancelled by employee", now);
    }

    // ----- Database methods -----

    public async Task<IApprovableRequest?> FindAsync(RequestKind kind, int id)
    {
        return kind switch
        {
            RequestKind.Leave => await _db.LeaveRequests.Include(r => r.Employee).Include(r => r.LeaveType)
                .FirstOrDefaultAsync(r => r.Id == id),
            RequestKind.Overtime => await _db.OvertimeRequests.Include(r => r.Employee)
                .FirstOrDefaultAsync(r => r.Id == id),
            RequestKind.Undertime => await _db.UndertimeRequests.Include(r => r.Employee)
                .FirstOrDefaultAsync(r => r.Id == id),
            _ => null
        };
    }

    /// <summary>Department of a manager (looked up fresh from the database, not from the cookie).</summary>
    public async Task<int?> GetDepartmentIdAsync(int? employeeId)
    {
        if (employeeId == null) return null;
        return await _db.Employees.Where(e => e.Id == employeeId).Select(e => (int?)e.DepartmentId).FirstOrDefaultAsync();
    }

    /// <summary>Owner, Admin, or a Manager of the owner's department may view a request.</summary>
    public async Task<bool> CanViewAsync(bool isAdmin, bool isManager, int? userEmployeeId, int ownerEmployeeId, int ownerDepartmentId)
    {
        if (isAdmin || _rules.IsOwnRequest(ownerEmployeeId, userEmployeeId)) return true;
        return isManager && await GetDepartmentIdAsync(userEmployeeId) == ownerDepartmentId;
    }

    /// <summary>
    /// Approves or rejects a request. For leave approval the status change, the balance deduction
    /// (rule 10) and the history row (rule 11) are saved in ONE database transaction:
    /// either all of them are saved, or none of them.
    /// </summary>
    public async Task<ApprovalResult> ProcessAsync(RequestKind kind, int requestId, bool approve,
        int actingUserId, UserRole actingRole, int? actingEmployeeId, string? remarks)
    {
        var request = await FindAsync(kind, requestId);
        if (request?.Employee == null)
        {
            return new ApprovalResult(false, "Request not found.");
        }

        var managerDept = await GetDepartmentIdAsync(actingEmployeeId);
        if (!CanManage(actingRole, managerDept, request.Employee.DepartmentId))
        {
            return new ApprovalResult(false, "You can only process requests of employees in your department.");
        }

        var error = CheckCanProcess(request, actingEmployeeId, approve, remarks);
        if (error != null)
        {
            return new ApprovalResult(false, error);
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var log = ApplyDecision(request, approve, actingUserId, remarks, DateTime.Now);

            if (approve && request is LeaveRequest leave)
            {
                var balance = await _balances.GetOrCreateBalanceAsync(leave.EmployeeId, leave.LeaveTypeId, leave.StartDate.Year);
                if (balance == null || !_balances.HasEnoughBalance(_balances.GetRemaining(balance), leave.TotalDays))
                {
                    await transaction.RollbackAsync();
                    return new ApprovalResult(false, "Cannot approve: the employee no longer has enough leave balance.");
                }
                _balances.Deduct(balance, leave.TotalDays);
            }

            _db.RequestLogs.Add(log);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            var verb = approve ? "approved" : "rejected";
            return new ApprovalResult(true, $"{kind} request #{requestId} {verb}.", request.Status);
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// Facts about a request that the AI summary uses: remaining balance, requests this month,
    /// and teammates on leave at the same time. The AI only advises; the manager decides.
    /// </summary>
    public async Task<string> BuildSummaryContextAsync(IApprovableRequest request)
    {
        var emp = request.Employee!;
        var sb = new StringBuilder();
        sb.AppendLine($"Employee: {emp.FullName}, {emp.Position}");

        var monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var leaveCount = await _db.LeaveRequests.CountAsync(r => r.EmployeeId == emp.Id && r.CreatedAt >= monthStart);
        var otCount = await _db.OvertimeRequests.CountAsync(r => r.EmployeeId == emp.Id && r.CreatedAt >= monthStart);
        var utCount = await _db.UndertimeRequests.CountAsync(r => r.EmployeeId == emp.Id && r.CreatedAt >= monthStart);
        sb.AppendLine($"Requests filed this month: {leaveCount} leave, {otCount} overtime, {utCount} undertime");

        switch (request)
        {
            case LeaveRequest leave:
                sb.AppendLine($"Request: {leave.LeaveType?.Name} leave from {leave.StartDate:MMM d, yyyy} to {leave.EndDate:MMM d, yyyy} ({leave.TotalDays:0.#} working days)");
                sb.AppendLine($"Reason: {leave.Reason}");
                var balance = await _balances.GetOrCreateBalanceAsync(leave.EmployeeId, leave.LeaveTypeId, leave.StartDate.Year);
                if (balance != null)
                {
                    sb.AppendLine($"Remaining {leave.LeaveType?.Name} balance: {_balances.GetRemaining(balance):0.#} of {balance.AllocatedDays:0.#} days");
                }
                var overlaps = await _db.LeaveRequests.Include(r => r.Employee)
                    .Where(r => r.EmployeeId != leave.EmployeeId
                                && r.Employee!.DepartmentId == emp.DepartmentId
                                && (r.Status == RequestStatus.Pending || r.Status == RequestStatus.Approved)
                                && r.StartDate <= leave.EndDate && leave.StartDate <= r.EndDate)
                    .Select(r => r.Employee!.FirstName + " " + r.Employee.LastName + " (" + r.Status + ")")
                    .ToListAsync();
                sb.AppendLine(overlaps.Count == 0
                    ? "Teammates on leave in the same period: none"
                    : $"Teammates on leave in the same period: {string.Join(", ", overlaps)}");
                break;
            case OvertimeRequest ot:
                sb.AppendLine($"Request: overtime on {ot.OtDate:MMM d, yyyy} from {DateTime.Today.Add(ot.StartTime):h:mm tt} to {DateTime.Today.Add(ot.EndTime):h:mm tt} ({ot.Hours:0.0} hours)");
                sb.AppendLine($"Reason: {ot.Reason}");
                break;
            case UndertimeRequest ut:
                sb.AppendLine($"Request: undertime on {ut.UtDate:MMM d, yyyy}, leaving at {DateTime.Today.Add(ut.RequestedTimeOut):h:mm tt} ({ut.Hours:0.##} hours early)");
                sb.AppendLine($"Reason: {ut.Reason}");
                break;
        }
        return sb.ToString();
    }
}
