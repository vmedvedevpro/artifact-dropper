using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;

using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Updates.Handlers;

/// <summary>
/// A plain <c>/start</c>: what the bot does, and the commands an admin adds a channel and lists them with. It starts
/// over: a channel picked before and left without a bonus is forgotten, and a picker left on the screen is taken away.
/// </summary>
internal sealed class IntroHandler(
    ITelegramBotClient botClient,
    PendingChannels pendingChannels,
    IOptions<DropOptions> options) : IUpdateRouteHandler
{
    public async Task HandleAsync(Update update, CancellationToken cancellationToken)
    {
        var message = update.Message!;

        pendingChannels.Forget(message.From!.Id);

        await botClient.SendMessage(
            message.Chat.Id,
            options.Value.IntroText,
            ParseMode.Html,
            replyMarkup: DropKeyboards.Remove,
            cancellationToken: cancellationToken);
    }
}
