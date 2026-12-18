using ArtifactDropper.Bot.Configuration;

using Microsoft.Extensions.Options;

using Telegram.Bot;

namespace ArtifactDropper.Bot.Drop;

/// <summary>
/// Whether a person is in every channel of the drop, asked of Telegram at the moment of the check. Telegram answers it
/// only to an administrator of the channel, which <see cref="ChannelAdminGuard"/> makes sure of at the start.
/// </summary>
internal sealed class SubscriptionCheck(ITelegramBotClient botClient, IOptions<DropOptions> options)
{
    public async Task<bool> IsSubscribedAsync(long userId, CancellationToken cancellationToken)
    {
        foreach (var channel in options.Value.Channels)
        {
            var member = await botClient.GetChatMember(channel.ChatId, userId, cancellationToken);

            if (!member.IsInChat)
                return false;
        }

        return true;
    }
}
