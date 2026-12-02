using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ELOMS.Data.Services.Ai;

/// <summary>
/// Calls the Anthropic Claude Messages API with HttpClient.
/// The API key is read from configuration key "Ai:ApiKey", which must come from
/// user-secrets or the environment variable Ai__ApiKey (never appsettings.json).
/// </summary>
public class AiAssistant : IAiAssistant
{
    private readonly HttpClient _http;
    private readonly ILogger<AiAssistant> _logger;
    private readonly string? _apiKey;
    private readonly string _model;
    private readonly string _endpoint;

    public AiAssistant(HttpClient http, IConfiguration config, ILogger<AiAssistant> logger)
    {
        _http = http;
        _logger = logger;
        _apiKey = config["Ai:ApiKey"];
        _model = config["Ai:Model"] ?? "claude-haiku-5-5";
        _endpoint = config["Ai:Endpoint"] ?? "https://api.anthropic.com/v1/messages";
        _http.Timeout = TimeSpan.FromSeconds(30);
    }

    public bool IsEnabled => !string.IsNullOrWhiteSpace(_apiKey);

    public Task<string?> ImproveReasonAsync(string notes, string requestType)
    {
        const string system =
            "You help employees write the reason for a workplace request (leave, overtime or undertime). " +
            "Rewrite the employee's notes as one or two clear, polite, professional sentences in first person. " +
            "Do not invent facts that are not in the notes. Reply with the reason text only, no greeting or quotes.";
        var prompt = $"Request type: {requestType}\nEmployee notes: {notes}";
        return SendAsync(system, prompt, 200);
    }

    public Task<string?> SummarizeRequestAsync(string requestContext)
    {
        const string system =
            "You assist a manager reviewing an employee request. Using only the facts given, write a short summary " +
            "(at most 4 bullet points starting with '- '): what is requested, the remaining balance if given, how many " +
            "requests were filed this month, and any overlap with teammates. You only advise: do not approve or reject.";
        return SendAsync(system, requestContext, 300);
    }

    private async Task<string?> SendAsync(string system, string userMessage, int maxTokens)
    {
        if (!IsEnabled)
        {
            return null;
        }

        try
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, _endpoint);
            message.Headers.Add("x-api-key", _apiKey);
            message.Headers.Add("anthropic-version", "2023-06-01");
            var payload = JsonSerializer.Serialize(new
            {
                model = _model,
                max_tokens = maxTokens,
                system,
                messages = new[] { new { role = "user", content = userMessage } }
            });
            message.Content = new StringContent(payload, Encoding.UTF8, "application/json");

            using var response = await _http.SendAsync(message);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("AI request failed with status {Status}", (int)response.StatusCode);
                return null;
            }

            var body = await response.Content.ReadFromJsonAsync<MessagesResponse>();
            var text = body?.Content?.FirstOrDefault(c => c.Type == "text")?.Text;
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            // Never break the page because of the AI: log it and let the caller show a friendly message.
            _logger.LogWarning(ex, "AI request failed");
            return null;
        }
    }

    private sealed class MessagesResponse
    {
        [JsonPropertyName("content")]
        public List<ContentBlock>? Content { get; set; }
    }

    private sealed class ContentBlock
    {
        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }
}
