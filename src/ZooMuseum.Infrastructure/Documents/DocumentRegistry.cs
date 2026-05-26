using Microsoft.Extensions.Logging;
using ZooMuseum.Application.Common;

namespace ZooMuseum.Infrastructure.Documents;

public sealed class DocumentRegistry : IKnowledgeBase
{
    private readonly DocumentSearcher _searcher;
    private readonly string _behaviorPrompt;

    public DocumentRegistry(string docsPath, ILogger<DocumentLoader> logger)
    {
        var loader = new DocumentLoader(logger);
        var chunks = loader.LoadFromDirectory(docsPath);
        _searcher       = new DocumentSearcher(chunks);
        _behaviorPrompt = _searcher.LoadBehaviorInstructions() ?? DefaultBehavior;
    }

    public DocumentRegistry(IReadOnlyList<DocumentChunk> chunks)
    {
        _searcher       = new DocumentSearcher(chunks);
        _behaviorPrompt = _searcher.LoadBehaviorInstructions() ?? DefaultBehavior;
    }

    public string FindContext(string query)
    {
        var relevant = _searcher.FindRelevant(query);
        if (relevant.Count == 0) return string.Empty;
        return string.Join("\n\n---\n\n", relevant.Select(c => c.Text));
    }

    public string BehaviorPrompt => _behaviorPrompt;

    private const string DefaultBehavior =
        "Ты помощник Зоологического музея КРСУ. " +
        "Отвечай только на вопросы о музее и животных Кыргызстана. " +
        "Говори по-русски, дружелюбно и кратко.";
}