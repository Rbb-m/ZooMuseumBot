using Microsoft.AspNetCore.Mvc;
using Telegram.Bot.Types;
using ZooMuseum.Infrastructure.TelegramPipeline;

namespace ZooMuseum.Bot.Controllers;

[ApiController]
[Route("webhook")]
public sealed class WebhookEntrypoint(
    UpdateDispatcher dispatcher,
    TelegramOutbox outbox) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Receive([FromBody] Update update, CancellationToken ct)
    {
        var reply  = await dispatcher.DispatchAsync(update, ct);
        var chatId = update.Message?.Chat.Id ?? update.CallbackQuery?.Message?.Chat.Id;
        if (chatId.HasValue)
            await outbox.DeliverAsync(chatId.Value, reply, ct);
        return Ok();
    }
}