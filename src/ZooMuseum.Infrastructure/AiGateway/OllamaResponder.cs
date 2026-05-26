using System.Net.Http.Json;
using System.Text.Json;
using ZooMuseum.Application.Common;

namespace ZooMuseum.Infrastructure.AiGateway;

public sealed class OllamaSettings
{
    public string BaseUrl { get; set; } = "http://localhost:11434";
    public string Model { get; set; } = "qwen2.5:7b";
    public float Temperature { get; set; } = 0.7f;
}

internal sealed class OllamaResponder(
    HttpClient http,
    OllamaSettings settings)
    : IAiResponder
{
    public async Task<string> GenerateAnswerAsync(
        string systemContext,
        string userQuestion,
        IEnumerable<(string user, string bot)> conversationHistory,
        CancellationToken ct = default)
    {
        var messages = BuildMessages(systemContext, userQuestion, conversationHistory);

        var payload = new
        {
            model = settings.Model,
            messages,
            stream = false,
            options = new { temperature = settings.Temperature }
        };

        using var response = await http.PostAsJsonAsync(
            "/api/chat", payload, ct);

        if (!response.IsSuccessStatusCode)
            return "⚠️ AI временно недоступен. Попробуйте позже.";

        using var doc = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);

        return doc.RootElement
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "Не удалось получить ответ.";
    }

    private static object[] BuildMessages(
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
            list.Add(new { role = "user",      content = u });
            list.Add(new { role = "assistant", content = b });
        }

        list.Add(new { role = "user", content = question });

        return [.. list];
    }
}