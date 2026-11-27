using System.Net;
using ELOMS.Web.Services.Ai;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace ELOMS.UnitTests.Services;

/// <summary>
/// The real AI service is never called: HTTP goes to a fake handler that returns canned answers.
/// </summary>
[TestFixture]
[Category("unit")]
public class AiAssistantTests
{
    private sealed class FakeHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _status;
        private readonly string _body;
        public int Calls { get; private set; }

        public FakeHandler(HttpStatusCode status, string body)
        {
            _status = status;
            _body = body;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(new HttpResponseMessage(_status) { Content = new StringContent(_body) });
        }
    }

    private static AiAssistant Create(FakeHandler handler, string? apiKey)
    {
        var settings = new Dictionary<string, string?> { ["Ai:ApiKey"] = apiKey, ["Ai:Endpoint"] = "https://fake.local/v1/messages" };
        var config = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        return new AiAssistant(new HttpClient(handler), config, NullLogger<AiAssistant>.Instance);
    }

    [Test]
    [Description("TC-UNIT-AI-001 Without an API key the assistant is disabled and makes no call")]
    public async Task NoApiKey_IsDisabled_AndReturnsNull()
    {
        var handler = new FakeHandler(HttpStatusCode.OK, "{}");
        var ai = Create(handler, apiKey: null);

        var result = await ai.ImproveReasonAsync("sick", "leave");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(ai.IsEnabled, Is.False);
            Assert.That(result, Is.Null);
            Assert.That(handler.Calls, Is.EqualTo(0));
        }
    }

    [Test]
    [Description("TC-UNIT-AI-002 A successful answer returns the text")]
    public async Task SuccessfulResponse_ReturnsText()
    {
        var handler = new FakeHandler(HttpStatusCode.OK, "{\"content\":[{\"type\":\"text\",\"text\":\" I need to attend my sister's wedding. \"}]}");
        var ai = Create(handler, "test-key");

        var result = await ai.ImproveReasonAsync("sister wedding", "leave");

        Assert.That(result, Is.EqualTo("I need to attend my sister's wedding."));
    }

    [Test]
    [Description("TC-UNIT-AI-003 A failed call returns null instead of throwing")]
    public async Task FailedResponse_ReturnsNull()
    {
        var ai = Create(new FakeHandler(HttpStatusCode.InternalServerError, "oops"), "test-key");

        Assert.That(await ai.SummarizeRequestAsync("context"), Is.Null);
    }
}
