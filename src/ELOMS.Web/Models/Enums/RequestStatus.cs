namespace ELOMS.Web.Models.Enums;

/// <summary>Lifecycle of every leave, overtime and undertime request.</summary>
public enum RequestStatus
{
    Pending,
    Approved,
    Rejected,
    Cancelled
}
