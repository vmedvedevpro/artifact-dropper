using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Updates.Handlers;

/// <summary>
/// An admin picked a channel. The picker of Telegram lists only the channels the person administers and makes the bot
/// an administrator of the one picked, but both are asked of Telegram again here: what reaches the bot is the word of a
/// client. The drops the channel already has are shown first, so that another admin of it can delete them. Either way
/// the picker is taken off the screen.
/// </summary>
internal sealed class ChannelSharedHandler(
    ITelegramBotClient botClient,
    DatabaseContext database,
    ChannelAdmins channelAdmins,
    PendingChannels pendingChannels,
    DropCards dropCards,
    IOptions<DropOptions> options) : IUpdateRouteHandler
{
    public async Task HandleAsync(Update update, CancellationToken cancellationToken)
    {
        var message = update.Message!;
        var shared = message.ChatShared!;
        var userId = message.From!.Id;

        if (!await channelAdmins.IsAdminAsync(shared.ChatId, botClient.BotId, cancellationToken)
            || !await channelAdmins.IsAdminAsync(shared.ChatId, userId, cancellationToken))
        {
            // A channel picked before and still waiting must not take the link meant for this one.
            pendingChannels.Forget(userId);

            await botClient.SendMessage(
                message.Chat.Id,
                options.Value.NotChannelAdminText,
                replyMarkup: DropKeyboards.Remove,
                cancellationToken: cancellationToken);

            return;
        }

        pendingChannels.Remember(
            userId,
            new PickedChannel(shared.ChatId, shared.Title ?? shared.Username ?? $"{shared.ChatId}", shared.Username));

        var drops = await database.Drops
                                  .AsNoTracking()
                                  .Where(d => d.ChannelId == shared.ChatId)
                                  .OrderBy(d => d.AddedAt)
                                  .ToListAsync(cancellationToken);

        await dropCards.SendAsync(message.Chat.Id, drops, cancellationToken);

        await botClient.SendMessage(
            message.Chat.Id,
            options.Value.AskBonusUrlText,
            replyMarkup: DropKeyboards.Remove,
            cancellationToken: cancellationToken);
    }
}
