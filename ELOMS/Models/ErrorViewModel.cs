namespace ELOMS.Models;

/// <summary>Data for the shared error page (Views/Shared/Error.cshtml).</summary>
public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
