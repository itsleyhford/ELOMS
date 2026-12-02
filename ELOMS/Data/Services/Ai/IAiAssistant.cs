namespace ELOMS.Data.Services.Ai;

/// <summary>
/// AI Request Assistant. The app must work without it: when no API key is configured,
/// <see cref="IsEnabled"/> is false and the AI buttons are disabled.
/// Methods return null when the AI call fails.
/// </summary>
public interface IAiAssistant
{
    bool IsEnabled { get; }

    /// <summary>Turns an employee's short notes into a clear, professional reason.</summary>
    Task<string?> ImproveReasonAsync(string notes, string requestType);

    /// <summary>Short advisory summary of a request for the approving manager.</summary>
    Task<string?> SummarizeRequestAsync(string requestContext);
}
