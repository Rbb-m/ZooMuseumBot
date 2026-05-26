using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ZooMuseum.Application.Common;
using ZooMuseum.Application.Conversation;
using ZooMuseum.Application.Exhibits;
using ZooMuseum.Domain.Entities;
using ZooMuseum.Domain.Enums;
using ZooMuseum.Infrastructure.TelegramPipeline;

namespace ZooMuseum.Tests;

[TestClass]
public class BotTests
{
    // ── Вспомогательный метод ─────────────────────────────────────────────────

    private static Specimen MakeSpecimen(string name = "Снежный барс",
        string qr = "snow-leopard-001") =>
        Specimen.Create(qr, name, "Panthera uncia", "Млекопитающие",
            "Описание", "Тянь-Шань", "Зал 1", true, new DateOnly(1987, 1, 1));

    // ═════════════════════════════════════════════════════════════════════════
    // IntentClassifier
    // ═════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public void Classify_StartCommand_ReturnsWelcomeGreeting()
    {
        var (intent, payload) = IntentClassifier.Classify("/start", null);
        Assert.AreEqual(IncomingIntent.WelcomeGreeting, intent);
        Assert.IsNull(payload);
    }

    [TestMethod]
    public void Classify_QrDeepLink_ReturnsQrScanWithToken()
    {
        var (intent, payload) = IntentClassifier.Classify(null, "qr_snow-leopard-001");
        Assert.AreEqual(IncomingIntent.QrScan, intent);
        Assert.AreEqual("snow-leopard-001", payload);
    }

    [TestMethod]
    public void Classify_FaqButton_ReturnsShowFaq()
    {
        var (intent, _) = IntentClassifier.Classify("📋 FAQ", null);
        Assert.AreEqual(IncomingIntent.ShowFaq, intent);
    }

    [TestMethod]
    public void Classify_SearchButton_ReturnsSearchPrompt()
    {
        var (intent, _) = IntentClassifier.Classify("🔍 Поиск экспоната", null);
        Assert.AreEqual(IncomingIntent.SearchPrompt, intent);
    }

    [TestMethod]
    public void Classify_StaffButton_ReturnsContactStaff()
    {
        var (intent, _) = IntentClassifier.Classify("📞 Связаться с сотрудником", null);
        Assert.AreEqual(IncomingIntent.ContactStaff, intent);
    }

    [TestMethod]
    public void Classify_ShortAnimalName_ReturnsSpecimenSearch()
    {
        var (intent, payload) = IntentClassifier.Classify("снежный барс", null);
        Assert.AreEqual(IncomingIntent.SpecimenSearch, intent);
        Assert.AreEqual("снежный барс", payload);
    }

    [TestMethod]
    public void Classify_QuestionWithMark_ReturnsFreeQuestion()
    {
        var (intent, _) = IntentClassifier.Classify("Какие животные есть в музее?", null);
        Assert.AreEqual(IncomingIntent.FreeQuestion, intent);
    }

    [TestMethod]
    public void Classify_EmptyText_ReturnsUnknown()
    {
        var (intent, _) = IntentClassifier.Classify("", null);
        Assert.AreEqual(IncomingIntent.Unknown, intent);
    }

    [TestMethod]
    public void Classify_NullText_ReturnsUnknown()
    {
        var (intent, _) = IntentClassifier.Classify(null, null);
        Assert.AreEqual(IncomingIntent.Unknown, intent);
    }

    [TestMethod]
    public void Classify_LongSentence_ReturnsFreeQuestion()
    {
        var (intent, _) = IntentClassifier.Classify(
            "Расскажи мне подробнее о животных которые живут в горах Кыргызстана", null);
        Assert.AreEqual(IncomingIntent.FreeQuestion, intent);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WelcomeVisitorCommand
    // ═════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public async Task WelcomeVisitor_WithFirstName_ReturnsGreetingWithName()
    {
        var sessions = new Mock<ISessionStore>();
        sessions.Setup(s => s.ResolveOrCreateAsync(It.IsAny<long>(), default))
            .ReturnsAsync(VisitorSession.Begin(123));

        var handler = new WelcomeVisitorHandler(sessions.Object);
        var reply = await handler.Handle(new WelcomeVisitorCommand(123, "Малик"), default);

        StringAssert.Contains(reply.Text, "Малик");
        Assert.AreEqual(BotReplyKind.WithKeyboard, reply.Kind);
    }

    [TestMethod]
    public async Task WelcomeVisitor_WithoutFirstName_ReturnsGenericGreeting()
    {
        var sessions = new Mock<ISessionStore>();
        sessions.Setup(s => s.ResolveOrCreateAsync(It.IsAny<long>(), default))
            .ReturnsAsync(VisitorSession.Begin(456));

        var handler = new WelcomeVisitorHandler(sessions.Object);
        var reply = await handler.Handle(new WelcomeVisitorCommand(456, null), default);

        StringAssert.Contains(reply.Text, "Добро пожаловать");
        Assert.IsNotNull(reply.KeyboardRows);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // SearchSpecimenQuery
    // ═════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public async Task SearchSpecimen_FoundOne_ReturnsSpecimenCard()
    {
        var store = new Mock<ISpecimenStore>();
        store.Setup(s => s.SearchByKeywordAsync("барс", default))
            .ReturnsAsync(new List<Specimen> { MakeSpecimen() });

        var handler = new SearchSpecimenHandler(store.Object);
        var reply = await handler.Handle(new SearchSpecimenQuery("барс"), default);

        StringAssert.Contains(reply.Text, "Снежный барс");
        Assert.AreEqual(BotReplyKind.Markdown, reply.Kind);
    }

    [TestMethod]
    public async Task SearchSpecimen_NotFound_ReturnsNotFoundMessage()
    {
        var store = new Mock<ISpecimenStore>();
        store.Setup(s => s.SearchByKeywordAsync("динозавр", default))
            .ReturnsAsync(new List<Specimen>());

        var handler = new SearchSpecimenHandler(store.Object);
        var reply = await handler.Handle(new SearchSpecimenQuery("динозавр"), default);

        StringAssert.Contains(reply.Text, "ничего не найдено");
    }

    [TestMethod]
    public async Task SearchSpecimen_FoundMany_ReturnsList()
    {
        var store = new Mock<ISpecimenStore>();
        store.Setup(s => s.SearchByKeywordAsync("птицы", default))
            .ReturnsAsync(new List<Specimen>
            {
                MakeSpecimen("Беркут", "eagle-001"),
                MakeSpecimen("Степной орёл", "eagle-002"),
                MakeSpecimen("Сапсан", "falcon-001"),
            });

        var handler = new SearchSpecimenHandler(store.Object);
        var reply = await handler.Handle(new SearchSpecimenQuery("птицы"), default);

        StringAssert.Contains(reply.Text, "найдено");
    }

    // ═════════════════════════════════════════════════════════════════════════
    // ResolveQrCodeCommand
    // ═════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public async Task ResolveQr_ValidToken_ReturnsSpecimenWithAiStory()
    {
        var store = new Mock<ISpecimenStore>();
        store.Setup(s => s.FindByQrTokenAsync("snow-leopard-001", default))
            .ReturnsAsync(MakeSpecimen());

        var ai = new Mock<IAiResponder>();
        ai.Setup(a => a.GenerateAnswerAsync(
                It.IsAny<string>(), It.IsAny<string>(),
                It.IsAny<IEnumerable<(string, string)>>(), default))
            .ReturnsAsync("Снежный барс — символ Кыргызстана!");

        var handler = new ResolveQrCodeHandler(store.Object, ai.Object);
        var reply = await handler.Handle(
            new ResolveQrCodeCommand(123, "snow-leopard-001"), default);

        StringAssert.Contains(reply.Text, "Снежный барс");
        Assert.AreEqual(BotReplyKind.Markdown, reply.Kind);
    }

    [TestMethod]
    public async Task ResolveQr_InvalidToken_ReturnsNotFoundMessage()
    {
        var store = new Mock<ISpecimenStore>();
        store.Setup(s => s.FindByQrTokenAsync("invalid-token", default))
            .ReturnsAsync((Specimen?)null);

        var ai = new Mock<IAiResponder>();
        var handler = new ResolveQrCodeHandler(store.Object, ai.Object);
        var reply = await handler.Handle(
            new ResolveQrCodeCommand(123, "invalid-token"), default);

        StringAssert.Contains(reply.Text, "не найден");
    }

    // ═════════════════════════════════════════════════════════════════════════
    // ShowFaqCommand
    // ═════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public async Task ShowFaq_ReturnsTextWithWorkingHours()
    {
        var handler = new ShowFaqHandler();
        var reply = await handler.Handle(new ShowFaqCommand(), default);

        StringAssert.Contains(reply.Text, "Часы работы");
        Assert.AreEqual(BotReplyKind.Markdown, reply.Kind);
    }

    [TestMethod]
    public async Task ShowFaq_ReturnsTextWithAddress()
    {
        var handler = new ShowFaqHandler();
        var reply = await handler.Handle(new ShowFaqCommand(), default);

        StringAssert.Contains(reply.Text, "Бишкек");
    }

    // ═════════════════════════════════════════════════════════════════════════
    // VisitorSession
    // ═════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public void VisitorSession_AppendTurn_StoresHistory()
    {
        var session = VisitorSession.Begin(789);
        session.AppendTurn("Вопрос о барсе", "Снежный барс — хищник");

        Assert.AreEqual(1, session.RecentTurns().Count);
        Assert.AreEqual("Вопрос о барсе", session.RecentTurns()[0].UserText);
    }

    [TestMethod]
    public void VisitorSession_MoreThan10Turns_KeepsLast10()
    {
        var session = VisitorSession.Begin(789);
        for (int i = 0; i < 15; i++)
            session.AppendTurn($"Вопрос {i}", $"Ответ {i}");

        Assert.AreEqual(10, session.RecentTurns(10).Count);
    }

    [TestMethod]
    public void VisitorSession_Begin_HasEmptyHistory()
    {
        var session = VisitorSession.Begin(100);
        Assert.AreEqual(0, session.RecentTurns().Count);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // Specimen
    // ═════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public void Specimen_BuildSummaryForAi_ContainsName()
    {
        var s = MakeSpecimen();
        var summary = s.BuildSummaryForAi();
        StringAssert.Contains(summary, "Снежный барс");
    }

    [TestMethod]
    public void Specimen_Create_SetsAllProperties()
    {
        var s = MakeSpecimen("Беркут", "eagle-001");
        Assert.AreEqual("Беркут", s.Name);
        Assert.AreEqual("eagle-001", s.QrToken);
        Assert.IsTrue(s.IsOnDisplay);
    }
}