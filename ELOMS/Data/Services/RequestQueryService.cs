using ELOMS.Data;
using ELOMS.Models;
using ELOMS.Models.Enums;
using ELOMS.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.Data.Services;

/// <summary>Which requests to load for the approvals queue, history and dashboard.</summary>
public class RequestFilter
{
    public int? EmployeeId { get; set; }          // only this employee's requests
    public int? DepartmentId { get; set; }        // only employees of this department
    public int? ExcludeEmployeeId { get; set; }   // e.g. hide the manager's own requests
    public List<RequestStatus>? Statuses { get; set; }
    public RequestKind? Kind { get; set; }
    public string? Search { get; set; }           // employee name or reason
}

/// <summary>
/// Reads leave, overtime and undertime requests and turns them into one combined list,
/// so the Approvals and History pages can show all three kinds in one table.
/// </summary>
public class RequestQueryService
{
    private readonly ApplicationDbContext _db;

    public RequestQueryService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<HistoryItemViewModel>> GetRequestsAsync(RequestFilter filter)
    {
        var items = new List<HistoryItemViewModel>();

        if (filter.Kind is null or RequestKind.Leave)
        {
            var leaves = await Apply(_db.LeaveRequests.Include(r => r.LeaveType), filter).ToListAsync();
            items.AddRange(leaves.Select(r => ToItem(r,
                $"{r.LeaveType?.Name} leave: {r.StartDate:MMM d, yyyy} – {r.EndDate:MMM d, yyyy} ({r.TotalDays:0.#} day/s)",
                r.Reason, r.CreatedAt)));
        }
        if (filter.Kind is null or RequestKind.Overtime)
        {
            var ots = await Apply(_db.OvertimeRequests.AsQueryable(), filter).ToListAsync();
            items.AddRange(ots.Select(r => ToItem(r,
                $"Overtime: {r.OtDate:MMM d, yyyy}, {FormatTime(r.StartTime)} – {FormatTime(r.EndTime)} ({r.Hours:0.0} h)",
                r.Reason, r.CreatedAt)));
        }
        if (filter.Kind is null or RequestKind.Undertime)
        {
            var uts = await Apply(_db.UndertimeRequests.AsQueryable(), filter).ToListAsync();
            items.AddRange(uts.Select(r => ToItem(r,
                $"Undertime: {r.UtDate:MMM d, yyyy}, out at {FormatTime(r.RequestedTimeOut)} ({r.Hours:0.##} h)",
                r.Reason, r.CreatedAt)));
        }

        return items.OrderByDescending(i => i.ProcessedAt ?? i.FiledAt).ToList();
    }

    public static string FormatTime(TimeSpan time) => DateTime.Today.Add(time).ToString("h:mm tt");

    /// <summary>Applies the same filters to any of the three request tables.</summary>
    private static IQueryable<T> Apply<T>(IQueryable<T> query, RequestFilter f) where T : class, IApprovableRequest
    {
        query = query
            .Include("Employee.Department")
            .Include("ProcessedBy.Employee");

        if (f.EmployeeId.HasValue) query = query.Where(r => r.EmployeeId == f.EmployeeId);
        if (f.DepartmentId.HasValue) query = query.Where(r => r.Employee!.DepartmentId == f.DepartmentId);
        if (f.ExcludeEmployeeId.HasValue) query = query.Where(r => r.EmployeeId != f.ExcludeEmployeeId);
        if (f.Statuses is { Count: > 0 }) query = query.Where(r => f.Statuses.Contains(r.Status));
        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            var s = f.Search.Trim();
            query = query.Where(r => r.Employee!.FirstName.Contains(s) || r.Employee.LastName.Contains(s)
                                     || EF.Property<string>(r, "Reason").Contains(s));
        }
        return query;
    }

    private static HistoryItemViewModel ToItem(IApprovableRequest r, string summary, string reason, DateTime filedAt)
    {
        var processedBy = r switch
        {
            LeaveRequest l => l.ProcessedBy,
            OvertimeRequest o => o.ProcessedBy,
            UndertimeRequest u => u.ProcessedBy,
            _ => null
        };
        return new HistoryItemViewModel
        {
            Kind = r.Kind,
            Id = r.Id,
            EmployeeId = r.EmployeeId,
            EmployeeName = r.Employee?.FullName ?? "",
            DepartmentName = r.Employee?.Department?.Name ?? "",
            Summary = summary,
            Reason = reason,
            Status = r.Status,
            ProcessedBy = processedBy == null ? null : (processedBy.Employee?.FullName ?? processedBy.Username),
            ProcessedAt = r.ProcessedAt,
            Remarks = r.Remarks,
            FiledAt = filedAt
        };
    }
}
