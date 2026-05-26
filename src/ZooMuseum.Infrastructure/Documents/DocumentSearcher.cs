namespace ZooMuseum.Infrastructure.Documents;

public sealed class DocumentSearcher(IReadOnlyList<DocumentChunk> chunks)
{
    public IReadOnlyList<DocumentChunk> FindRelevant(string query, int topK = 3)
    {
        var words = query.ToLowerInvariant()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return chunks
            .Select(chunk => new
            {
                Chunk = chunk,
                Score = words.Count(w =>
                    chunk.Text.Contains(w, StringComparison.OrdinalIgnoreCase))
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .Take(topK)
            .Select(x => x.Chunk)
            .ToList();
    }

    public string? LoadBehaviorInstructions() =>
        chunks
            .Where(c => c.Source == "behavior")
            .Select(c => c.Text)
            .FirstOrDefault();
}