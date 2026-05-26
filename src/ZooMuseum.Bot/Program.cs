using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using ZooMuseum.Application.Conversation;
using ZooMuseum.Infrastructure;
using ZooMuseum.Infrastructure.TelegramPipeline;

var builder = WebApplication.CreateBuilder(args);

var botToken = builder.Configuration["Telegram:BotToken"]
    ?? throw new InvalidOperationException("Укажите Telegram:BotToken в appsettings.json");

var usePolling = builder.Configuration.GetValue<bool>("Telegram:UsePolling");

builder.Services.AddControllers().AddNewtonsoftJson();

builder.Services.AddSingleton<ITelegramBotClient>(
    _ => new TelegramBotClient(botToken));

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblyContaining<WelcomeVisitorCommand>());

builder.Services.AddInfrastructure(builder.Configuration);

// Polling запускается только если UsePolling = true
if (usePolling)
    builder.Services.AddHostedService<PollingHostedService>();

var app = builder.Build();

app.MapControllers();
app.MapGet("/", () => "ZooMuseum Bot is running");

// Webhook регистрируется только если UsePolling = false
if (!usePolling)
{
    var webhookUrl = builder.Configuration["Telegram:WebhookUrl"]
        ?? throw new InvalidOperationException("Укажите Telegram:WebhookUrl в appsettings.json");

    var tgClient = app.Services.GetRequiredService<ITelegramBotClient>();
    await tgClient.SetWebhook(webhookUrl.TrimEnd('/') + "/webhook");
    app.Logger.LogInformation("Webhook установлен: {Url}/webhook", webhookUrl);
}

app.Run();


// ── Polling Hosted Service ────────────────────────────────────────────────────

public sealed class PollingHostedService(
    ITelegramBotClient bot,
    IServiceScopeFactory scopeFactory,
    ILogger<PollingHostedService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Бот запущен в режиме polling...");

        await bot.DeleteWebhook(cancellationToken: stoppingToken);

        var options = new ReceiverOptions
        {
            AllowedUpdates = [UpdateType.Message],
            DropPendingUpdates = true
        };

        bot.StartReceiving(
            updateHandler: HandleUpdateAsync,
            errorHandler:  HandleErrorAsync,
            receiverOptions: options,
            cancellationToken: stoppingToken);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task HandleUpdateAsync(
        ITelegramBotClient botClient,
        Update update,
        CancellationToken ct)
    {
        var chatId = update.Message?.Chat.Id;
        if (chatId is null) return;

        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<UpdateDispatcher>();
            var outbox     = scope.ServiceProvider.GetRequiredService<TelegramOutbox>();

            var reply = await dispatcher.DispatchAsync(update, ct);
            await outbox.DeliverAsync(chatId.Value, reply, ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка обработки update {UpdateId}", update.Id);
        }
    }

    private Task HandleErrorAsync(
        ITelegramBotClient botClient,
        Exception exception,
        HandleErrorSource source,
        CancellationToken ct)
    {
        logger.LogError(exception, "Telegram polling ошибка: {Source}", source);
        return Task.CompletedTask;
    }
}