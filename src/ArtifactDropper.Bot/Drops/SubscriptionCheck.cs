using Telegram.Bot;

namespace ArtifactDropper.Bot.Drops;

/// <summary>
/// Whether a person is in the channel of a drop, asked of Telegram at the moment of the check. Telegram answers it only
/// to an administrator of the channel, which the bot became when the drop was added.
/// </summary>
internal sealed class SubscriptionCheck(ITelegramBotClient botClient)
{
    public async Task<bool> IsSubscribedAsync(Drop drop, long userId, CancellationToken cancellationToken) =>
        (await botClient.GetChatMember(drop.ChannelId, userId, cancellationToken)).IsInChat;
}
