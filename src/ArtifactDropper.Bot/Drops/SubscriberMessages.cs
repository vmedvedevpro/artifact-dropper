using ArtifactDropper.Bot.Configuration;

using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace ArtifactDropper.Bot.Drops;

/// <summary>
/// The two messages of a drop to a subscriber. The admin who words them is shown the same ones, so what they see is what
/// goes out.
/// </summary>
internal sealed class SubscriberMessages(ITelegramBotClient botClient, IOptions<DropOptions> options)
{
    public Task SendWelcomeAsync(long chatId, Drop drop, CancellationToken cancellationToken) =>
        SendAsync(chatId, drop, DropTextKind.Welcome, DropKeyboards.Welcome(options.Value, drop), cancellationToken);

    public Task SendBonusAsync(long chatId, Drop drop, CancellationToken cancellationToken) =>
        SendAsync(chatId, drop, DropTextKind.Bonus, DropKeyboards.Bonus(options.Value, drop), cancellationToken);

    private Task SendAsync(
        long chatId,
        Drop drop,
        DropTextKind kind,
        InlineKeyboardMarkup keyboard,
        CancellationToken cancellationToken) =>
        botClient.SendMessage(
            chatId,
            TextTemplate.Fill(drop.TextOf(kind, options.Value), ("channel", drop.ChannelTitle)),
            ParseMode.Html,
            replyMarkup: keyboard,
            cancellationToken: cancellationToken);
}
