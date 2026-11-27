using ELOMS.Web.Models;

namespace ELOMS.Web.ViewModels;

/// <summary>A request plus its history (request_logs rows) for the timeline page.</summary>
public class RequestDetailsViewModel
{
    public HistoryItemViewModel Request { get; set; } = new();
    public List<RequestLog> Logs { get; set; } = new();
}
