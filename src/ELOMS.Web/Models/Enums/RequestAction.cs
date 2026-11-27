namespace ELOMS.Web.Models.Enums;

/// <summary>What happened to a request; stored in request_logs.action.</summary>
public enum RequestAction
{
    Submitted,
    Approved,
    Rejected,
    Cancelled,
    Edited
}
