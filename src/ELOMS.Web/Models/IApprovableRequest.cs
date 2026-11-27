using ELOMS.Web.Models.Enums;

namespace ELOMS.Web.Models;

/// <summary>
/// The fields that leave, overtime and undertime requests have in common.
/// ApprovalService works with this interface so the approve/reject rules are written once.
/// </summary>
public interface IApprovableRequest
{
    int Id { get; }
    int EmployeeId { get; }
    RequestKind Kind { get; }
    RequestStatus Status { get; set; }
    int? ProcessedByUserId { get; set; }
    DateTime? ProcessedAt { get; set; }
    string? Remarks { get; set; }
    DateTime UpdatedAt { get; set; }
    Employee? Employee { get; }
}
