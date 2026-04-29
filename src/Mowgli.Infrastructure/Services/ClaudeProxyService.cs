using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;
using Mowgli.Core.Interfaces;

namespace Mowgli.Infrastructure.Services;

public class ClaudeProxyService : IClaudeProxyService
{
    private readonly HttpClient _http;
    private readonly string _model;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public ClaudeProxyService(IHttpClientFactory httpFactory, IConfiguration config)
    {
        _http = httpFactory.CreateClient("Claude");
        _model = config["Claude:Model"] ?? "claude-opus-4-5";
    }

    public async Task<object> SendMessagesAsync(List<ClaudeMessage> messages, int? maxTokens)
    {
        var body = new
        {
            model = _model,
            max_tokens = (maxTokens is null or <= 0) ? 1024 : maxTokens.Value,
            messages = messages.Select(m => new { role = m.Role, content = m.Content }).ToList()
        };

        var response = await _http.PostAsJsonAsync("https://api.anthropic.com/v1/messages", body);
        response.EnsureSuccessStatusCode();

        var stream = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        return doc.RootElement.Clone();
    }
}
