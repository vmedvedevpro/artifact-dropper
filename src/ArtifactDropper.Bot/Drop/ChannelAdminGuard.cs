using ArtifactDropper.Bot.Configuration;

using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Drop;

/// <summary>
/// Refuses the start while the bot is not an administrator of every channel. Telegram tells only an administrator who
/// is in a channel, so without the role every check would fail, and every person who came for the bonus would be told
/// something broke. Stopping here names the channel and the fix in the log instead.
/// </summary>
internal sealed class ChannelAdminGuard(
    ITelegramBotClient botClient,
    IOptions<DropOptions> options,
    ILogger<ChannelAdminGuard> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var me = await botClient.GetMe(cancellationToken);

        foreach (var channel in options.Value.Channels)
            if (await RoleInAsync(channel, me, cancellationToken) is not ChatMemberAdministrator)
                throw new InvalidOperationException(
                    $"@{me.Username} is not an administrator of {channel.ChatId}, and Telegram tells only an administrator "
                    + "who is subscribed: add the bot to the channel as an administrator");

        logger.LogInformation(
            "@{BotUsername} checks the subscription to {Channels}",
            me.Username,
            options.Value.Channels.Select(c => c.ChatId));
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>The role of the bot in the channel; a channel Telegram does not show the bot at all is refused here.</summary>
    private async Task<ChatMember> RoleInAsync(ChannelOptions channel, User me, CancellationToken cancellationToken)
    {
        try
        {
            return await botClient.GetChatMember(channel.ChatId, me.Id, cancellationToken);
        }
        catch (ApiRequestException exception)
        {
            throw new InvalidOperationException(
                $"Telegram does not show {channel.ChatId} to @{me.Username} ({exception.Message}): check the id of the channel "
                + "and add the bot to it as an administrator",
                exception);
        }
    }
}
