using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Persistence;

using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Updates.Handlers;

/// <summary>
/// A text that is no command. After a picked channel it is the link of the bonus, and the drop is added; from anybody
/// else it is answered with the intro, so no text goes unanswered.
/// </summary>
internal sealed class TextHandler(
    ITelegramBotClient botClient,
    DatabaseContext database,
    PendingChannels pendingChannels,
    DropCards dropCards,
    IOptions<DropOptions> options,
    TimeProvider timeProvider) : IUpdateRouteHandler
{
    private const string PublicLinkPrefix = "https://t.me/";

    public async Task HandleAsync(Update update, CancellationToken cancellationToken)
    {
        var message = update.Message!;
        var userId = message.From!.Id;

        if (!pendingChannels.TryGet(userId, out var channel))
        {
            await botClient.SendMessage(
                message.Chat.Id,
                options.Value.IntroText,
                ParseMode.Html,
                cancellationToken: cancellationToken);

            return;
        }

        var bonusUrl = message.Text!.Trim();

        if (!WebLink.IsValid(bonusUrl))
        {
            await botClient.SendMessage(message.Chat.Id, options.Value.InvalidBonusUrlText, cancellationToken: cancellationToken);

            return;
        }

        var drop = new Drop
                   {
                       Code = DropCode.New(),
                       ChannelId = channel.Id,
                       ChannelTitle = channel.Title,
                       ChannelUsername = channel.Username,
                       JoinUrl = await JoinUrlAsync(channel, cancellationToken),
                       BonusUrl = bonusUrl,
                       AddedBy = userId,
                       AddedAt = timeProvider.GetUtcNow()
                   };

        database.Drops.Add(drop);
        await database.SaveChangesAsync(cancellationToken);

        pendingChannels.Forget(userId);

        await dropCards.SendAsync(message.Chat.Id, [drop], cancellationToken);
    }

    /// <summary>
    /// The address of a public channel, or an invite link of its own for a private one. A link of its own and not the
    /// primary one: exporting the primary link would revoke the one the admin already handed out.
    /// </summary>
    private async Task<string> JoinUrlAsync(PickedChannel channel, CancellationToken cancellationToken) =>
        channel.Username is { } username
            ? PublicLinkPrefix + username
            : (await botClient.CreateChatInviteLink(channel.Id, cancellationToken: cancellationToken)).InviteLink;
}
