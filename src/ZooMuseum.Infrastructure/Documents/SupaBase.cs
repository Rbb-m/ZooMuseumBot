using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace ZooMuseum.Infrastructure.Documents;

public sealed class SupabaseSettings
{
    public string Url { get; set; } = string.Empty;
    public string AnonKey { get; set; } = string.Empty;
    public string Bucket { get; set; } = "museum-docs";
}

public sealed class SupabaseDocumentLoader(
    HttpClient http,
    SupabaseSettings settings,
    ILogger<SupabaseDocumentLoader> logger)
{
    public async Task<IReadOnlyList<DocumentChunk>> LoadAllAsync(CancellationToken ct = default)
    {
        var chunks = new List<DocumentChunk>();
        var folders = new[] { "behavior", "specimens", "general" };

        foreach (var folder in folders)
        {
            var files = await ListFilesAsync(folder, ct);
            foreach (var file in files)
            {
                var text = await DownloadFileAsync(folder, file, ct);
                if (string.IsNullOrWhiteSpace(text)) continue;

                var source = Path.GetFileNameWithoutExtension(file);

                // Используем фабричный метод вместо new DocumentLoader(ILogger<DocumentLoader>)
                var fileChunks = SplitText(text, source);
                chunks.AddRange(fileChunks);

                logger.LogInformation("Загружен: {Folder}/{File} → {Count} кусков",
                    folder, file, fileChunks.Count);
            }
        }

        logger.LogInformation("Всего загружено кусков: {Total}", chunks.Count);
        return chunks;
    }

    // Дублируем логику split прямо здесь — убираем зависимость от DocumentLoader
    private static List<DocumentChunk> SplitText(string text, string source) =>
        text.Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Where(p => p.Trim().Length > 30)
            .Select((p, i) => new DocumentChunk($"{source}_{i}", source, p.Trim()))
            .ToList();

    private async Task<IReadOnlyList<string>> ListFilesAsync(string folder, CancellationToken ct)
    {
        var url = $"{settings.Url}/storage/v1/object/list/{settings.Bucket}";
        var body = new { prefix = folder + "/", limit = 100 };

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Content = JsonContent.Create(body);
        request.Headers.Add("apikey", settings.AnonKey);
        request.Headers.Add("Authorization", $"Bearer {settings.AnonKey}");

        using var response = await http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode) return [];

        var items = await response.Content
            .ReadFromJsonAsync<SupabaseStorageItem[]>(ct) ?? [];

        return items
            .Where(i => i.Name.EndsWith(".txt"))
            .Select(i => i.Name)
            .ToList();
    }

    private async Task<string> DownloadFileAsync(string folder, string fileName, CancellationToken ct)
    {
        var url = $"{settings.Url}/storage/v1/object/public/{settings.Bucket}/{folder}/{fileName}";
        try
        {
            return await http.GetStringAsync(url, ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка загрузки {Folder}/{File}", folder, fileName);
            return string.Empty;
        }
    }

    private sealed record SupabaseStorageItem(string Name);
}