using Microsoft.Extensions.Logging;

namespace ZooMuseum.Infrastructure.Documents;

public sealed record DocumentChunk(string Id, string Source, string Text);

public sealed class DocumentLoader(ILogger<DocumentLoader> logger)
{
    public IReadOnlyList<DocumentChunk> LoadFromDirectory(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
        {
            logger.LogWarning("Папка документов не найдена: {Path}", directoryPath);
            return [];
        }

        var chunks = new List<DocumentChunk>();
        var files  = Directory.GetFiles(directoryPath, "*.txt", SearchOption.AllDirectories);

        foreach (var file in files)
        {
            var text      = File.ReadAllText(file);
            var fileName  = Path.GetFileNameWithoutExtension(file);
            var fileChunks = SplitText(text, fileName);
            chunks.AddRange(fileChunks);
            logger.LogInformation("Загружен: {File} → {Count} кусков", fileName, fileChunks.Count);
        }

        return chunks;
    }

    public List<DocumentChunk> SplitText(string text, string source)
    {
        var paragraphs = text
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Where(p => p.Trim().Length > 30)
            .ToList();

        return paragraphs
            .Select((p, i) => new DocumentChunk($"{source}_{i}", source, p.Trim()))
            .ToList();
    }
}