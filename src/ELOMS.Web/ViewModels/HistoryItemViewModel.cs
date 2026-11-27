using ELOMS.Web.Models.Enums;

namespace ELOMS.Web.ViewModels;

/// <summary>One row of the combined request list (leave, overtime and undertime together).</summary>
public class HistoryItemViewModel
{
    public RequestKind Kind { get; set; }
    public int Id { get; set; }
    public string Key => $"{Kind}-{Id}";
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public RequestStatus Status { get; set; }
    public string? ProcessedBy { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public string? Remarks { get; set; }
    public DateTime FiledAt { get; set; }
}
