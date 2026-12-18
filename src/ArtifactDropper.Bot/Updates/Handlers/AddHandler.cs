using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;

using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Updates.Handlers;

/// <summary>
/// <c>/add</c>: the button that opens Telegram's picker of channels. A command cannot open the picker itself, only a
/// button of the keyboard can, so the keyboard stands for this one step. It starts over: a channel picked before and
/// left without a bonus is forgotten.
/// </summary>
internal sealed class AddHandler(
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
            options.Value.PickChannelText,
            ParseMode.Html,
            replyMarkup: DropKeyboards.ChannelPicker(options.Value),
            cancellationToken: cancellationToken);
    }
}
