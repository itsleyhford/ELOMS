using ELOMS.Web.Models.Enums;

namespace ELOMS.Web.Models;

/// <summary>One row per status change. Together these rows are the request history.</summary>
public class RequestLog
{
    public int Id { get; set; }
    public RequestKind RequestKind { get; set; }
    public int RequestId { get; set; }
    public RequestAction Action { get; set; }
    public RequestStatus? FromStatus { get; set; }
    public RequestStatus ToStatus { get; set; }
    public int ActedByUserId { get; set; }
    public string? Remarks { get; set; }
    public DateTime ActedAt { get; set; } = DateTime.Now;

    public User? ActedBy { get; set; }
}
