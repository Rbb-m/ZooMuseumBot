namespace ZooMuseum.Application.Common;

public interface IKnowledgeBase
{
    string FindContext(string query);
    string BehaviorPrompt { get; }
}