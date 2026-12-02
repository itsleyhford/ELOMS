using ELOMS.Models.Enums;

namespace ELOMS.Models.ViewModels;

/// <summary>JSON body sent by approvals.js for Approve / Reject / AI summary.</summary>
public class ApprovalActionViewModel
{
    public RequestKind Kind { get; set; }
    public int Id { get; set; }
    public string? Remarks { get; set; }
}

/// <summary>JSON body for "Help me write the reason".</summary>
public class AiReasonViewModel
{
    public string? Notes { get; set; }
}
