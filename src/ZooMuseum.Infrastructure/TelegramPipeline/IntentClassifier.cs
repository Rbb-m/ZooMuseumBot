using ZooMuseum.Domain.Enums;

namespace ZooMuseum.Infrastructure.TelegramPipeline;

public static class IntentClassifier
{
    private static readonly HashSet<string> FaqTriggers =
        ["📋 faq", "faq", "вопросы", "справка", "помощь", "что умеешь", "📋 часто задаваемые вопросы"];

    private static readonly HashSet<string> StaffTriggers =
        ["📞 связаться с сотрудником", "сотрудник", "персонал", "позвоните", "помогите"];

    private static readonly HashSet<string> SearchButtonTriggers =
        ["🔍 поиск экспоната", "поиск экспоната"];

    public static (IncomingIntent intent, string? payload) Classify(
        string? text,
        string? startParameter)
    {
        if (!string.IsNullOrEmpty(startParameter) &&
            startParameter.StartsWith("qr_", StringComparison.OrdinalIgnoreCase))
            return (IncomingIntent.QrScan, startParameter[3..]);

        if (string.IsNullOrWhiteSpace(text))
            return (IncomingIntent.Unknown, null);

        var lower = text.Trim().ToLowerInvariant();

        if (lower is "/start")
            return (IncomingIntent.WelcomeGreeting, null);

        if (SearchButtonTriggers.Any(t => lower.Contains(t)))
            return (IncomingIntent.SearchPrompt, null);

        if (FaqTriggers.Any(t => lower.Contains(t)))
            return (IncomingIntent.ShowFaq, null);

        if (StaffTriggers.Any(t => lower.Contains(t)))
            return (IncomingIntent.ContactStaff, null);

        if (lower.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length <= 4
            && !lower.Contains('?'))
            return (IncomingIntent.SpecimenSearch, text.Trim());

        return (IncomingIntent.FreeQuestion, text.Trim());
    }
}