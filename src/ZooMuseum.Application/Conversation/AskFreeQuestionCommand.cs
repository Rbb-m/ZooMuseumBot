using MediatR;
using ZooMuseum.Application.Common;

namespace ZooMuseum.Application.Conversation;

public sealed record AskFreeQuestionCommand(long TelegramUserId, string Question)
    : IBotCommand;

internal sealed class AskFreeQuestionHandler(
    ISessionStore sessions,
    IAiResponder ai,
    IKnowledgeBase knowledge)          // ← было DocumentRegistry docs
    : IRequestHandler<AskFreeQuestionCommand, BotReply>
{
    public async Task<BotReply> Handle(AskFreeQuestionCommand cmd, CancellationToken ct)
    {
        var session = await sessions.ResolveOrCreateAsync(cmd.TelegramUserId, ct);

        var systemPrompt = knowledge.BehaviorPrompt;

        var context = knowledge.FindContext(cmd.Question);
        if (!string.IsNullOrEmpty(context))
            systemPrompt += $"\n\nИнформация из базы музея:\n{context}";

        var history = session.RecentTurns()
            .Select(t => (t.UserText, t.BotReply))
            .ToList();

        var answer = await ai.GenerateAnswerAsync(systemPrompt, cmd.Question, history, ct);

        session.AppendTurn(cmd.Question, answer);
        await sessions.PersistAsync(session, ct);

        return new BotReply(answer, BotReplyKind.Markdown);
    }
}