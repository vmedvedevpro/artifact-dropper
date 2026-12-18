using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Drops;

/// <summary>
/// Whether somebody administers a channel, asked of Telegram at the moment of the question. Telegram answers it only
/// to an administrator of the channel; a channel it does not show the bot at all is a «no» as well.
/// </summary>
internal sealed class ChannelAdmins(ITelegramBotClient botClient)
{
    private const int BadRequest = 400;

    private const int Forbidden = 403;

    public async Task<bool> IsAdminAsync(long channelId, long userId, CancellationToken cancellationToken)
    {
        try
        {
            return await botClient.GetChatMember(channelId, userId, cancellationToken) is ChatMemberOwner or ChatMemberAdministrator;
        }
        catch (ApiRequestException exception) when (exception.ErrorCode is BadRequest or Forbidden)
        {
            // «member list is inaccessible» once the bot is no longer an administrator, «chat not found» once it left. A
            // flood refusal or a failure of Telegram itself goes up: it says nothing about who administers the channel.
            return false;
        }
    }
}
