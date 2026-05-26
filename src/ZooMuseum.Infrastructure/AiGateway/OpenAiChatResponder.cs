using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using ZooMuseum.Application.Common;

namespace ZooMuseum.Infrastructure.AiGateway;

public sealed class OpenAiSettings
{
    public string ApiKey { get; init; } = default!;
    public string Model { get; init; } = "gpt-4o-mini";
    public int MaxTokens { get; init; } = 600;
    public float Temperature { get; init; } = 0.7f;
}

/// <summary>
/// Реализует IAiResponder через OpenAI Chat Completions API (stateless).
/// Принципиально отличается от исходника: нет Assistants API, нет threads —
/// только Chat Completions с ручным управлением историей через VisitorSession.
/// </summary>
internal sealed class OpenAiChatResponder(
    HttpClient http,
    IOptions<OpenAiSettings> settings)
    : IAiResponder
{
    private readonly OpenAiSettings _cfg = settings.Value;

    public async Task<string> GenerateAnswerAsync(
        string systemContext,
        string userQuestion,
        IEnumerable<(string user, string bot)> conversationHistory,
        CancellationToken ct = default)
    {
        var messages = BuildMessageChain(systemContext, userQuestion, conversationHistory);

        var payload = new
        {
            model = _cfg.Model,
            max_tokens = _cfg.MaxTokens,
            temperature = _cfg.Temperature,
            messages
        };

        using var response = await http.PostAsJsonAsync(
            "v1/chat/completions", payload, ct);

        response.EnsureSuccessStatusCode();

        using var doc = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);

        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "Не удалось получить ответ от AI.";
    }

    private static object[] BuildMessageChain(
        string system,
        string question,
        IEnumerable<(string user, string bot)> history)
    {
        var list = new List<object>
        {
            new { role = "system", content = system }
        };

        foreach (var (u, b) in history)
        {
            list.Add(new { role = "user", content = u });
            list.Add(new { role = "assistant", content = b });
        }

        list.Add(new { role = "user", content = question });

        return [.. list];
    }
}
