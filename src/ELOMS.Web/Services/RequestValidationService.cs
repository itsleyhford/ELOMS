using ELOMS.Web.Models;
using ELOMS.Web.Models.Enums;

namespace ELOMS.Web.Services;

/// <summary>
/// Business rules for leave, overtime and undertime requests (CLAUDE.md §5).
/// Every method is pure (no database), so each rule can be unit tested.
/// Methods return an error message, or null when the input is valid.
/// </summary>
public class RequestValidationService
{
    public const int MaxDaysLateFiling = 30;
    public const decimal MinOvertimeHours = 0.5m;
    public const decimal MaxOvertimeHours = 8.0m;
    public const decimal MinUndertimeHours = 0.5m;
    public const decimal MaxUndertimeHours = 4.0m;

    /// <summary>The regular shift ends at 5:00 PM; undertime is counted back from this.</summary>
    public static readonly TimeSpan ShiftEnd = new(17, 0, 0);

    // ----- Leave -----

    /// <summary>Rule 1: end date on/after start date; no more than 30 days in the past except sick leave.</summary>
    public string? ValidateLeaveDates(DateTime start, DateTime end, DateTime today, bool isSickLeave)
    {
        if (end.Date < start.Date)
        {
            return "End date must be on or after the start date.";
        }
        if (!isSickLeave && start.Date < today.Date.AddDays(-MaxDaysLateFiling))
        {
            return $"Leave cannot start more than {MaxDaysLateFiling} days in the past. Only sick leave may be filed late.";
        }
        return null;
    }

    /// <summary>Rule 3: requested days must not exceed the remaining balance.</summary>
    public string? ValidateBalance(decimal requestedDays, decimal remainingDays)
    {
        if (requestedDays <= 0)
        {
            return "The selected dates do not include any working day (Monday to Friday).";
        }
        if (requestedDays > remainingDays)
        {
            return $"Not enough leave balance. Remaining: {remainingDays:0.#} day(s), requested: {requestedDays:0.#} day(s).";
        }
        return null;
    }

    /// <summary>
    /// Rule 4: true when [start, end] overlaps another Pending or Approved leave of the same employee.
    /// Two ranges overlap when each one starts on or before the other one ends.
    /// <paramref name="excludeRequestId"/> skips the request being edited.
    /// </summary>
    public bool HasOverlap(DateTime start, DateTime end, IEnumerable<LeaveRequest> existing, int? excludeRequestId = null)
    {
        return existing.Any(r =>
            r.Id != excludeRequestId &&
            (r.Status == RequestStatus.Pending || r.Status == RequestStatus.Approved) &&
            r.StartDate.Date <= end.Date &&
            start.Date <= r.EndDate.Date);
    }

    // ----- Overtime -----

    public decimal CalculateOvertimeHours(TimeSpan start, TimeSpan end) =>
        Math.Round((decimal)(end - start).TotalHours, 2);

    /// <summary>Rule 5: 0.5 to 8.0 hours inclusive, in 0.5-hour steps.</summary>
    public bool IsValidOvertimeHours(decimal hours) =>
        hours >= MinOvertimeHours && hours <= MaxOvertimeHours && hours % 0.5m == 0;

    /// <summary>Rule 5: end time after start time, and the hours rule above.</summary>
    public string? ValidateOvertime(TimeSpan start, TimeSpan end)
    {
        if (end <= start)
        {
            return "End time must be after start time.";
        }
        var hours = CalculateOvertimeHours(start, end);
        if (hours < MinOvertimeHours || hours > MaxOvertimeHours)
        {
            return $"Overtime must be between {MinOvertimeHours:0.0} and {MaxOvertimeHours:0.0} hours.";
        }
        if (hours % 0.5m != 0)
        {
            return "Overtime must be in 30-minute (0.5 hour) steps.";
        }
        return null;
    }

    // ----- Undertime -----

    /// <summary>Hours between the requested time out and the end of the shift (5:00 PM).</summary>
    public decimal CalculateUndertimeHours(TimeSpan requestedTimeOut) =>
        Math.Round((decimal)(ShiftEnd - requestedTimeOut).TotalHours, 2);

    /// <summary>Rule 6: 0.5 to 4.0 hours inclusive.</summary>
    public bool IsValidUndertimeHours(decimal hours) =>
        hours >= MinUndertimeHours && hours <= MaxUndertimeHours;

    public string? ValidateUndertime(TimeSpan requestedTimeOut)
    {
        var hours = CalculateUndertimeHours(requestedTimeOut);
        if (!IsValidUndertimeHours(hours))
        {
            return $"Undertime must be between {MinUndertimeHours:0.0} and {MaxUndertimeHours:0.0} hours " +
                   "(time out between 1:00 PM and 4:30 PM).";
        }
        return null;
    }

    // ----- Ownership / status -----

    /// <summary>Rule 7: only Pending requests can be edited, cancelled, approved or rejected.</summary>
    public bool CanModify(RequestStatus status) => status == RequestStatus.Pending;

    /// <summary>True when the request belongs to the logged-in user's employee record.</summary>
    public bool IsOwnRequest(int requestEmployeeId, int? userEmployeeId) =>
        userEmployeeId.HasValue && requestEmployeeId == userEmployeeId.Value;
}
