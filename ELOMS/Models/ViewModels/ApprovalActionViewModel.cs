using ELOMS.Models.Enums;

namespace ELOMS.Models.ViewModels;

/// <summary>JSON body sent by approvals.js for Approve / Reject.</summary>
public class ApprovalActionViewModel
{
    public RequestKind Kind { get; set; }
    public int Id { get; set; }
    public string? Remarks { get; set; }
}

