using ArtifactDropper.Bot.Configuration;

using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Drops;

/// <summary>
/// A drop as its admin sees it: the channel, the bonus, the link for the subscribers, and the buttons that edit and delete
/// it. One message per drop, so that the buttons under it act on that drop alone.
/// </summary>
internal sealed class DropCards(
    ITelegramBotClient botClient,
    BotLinks botLinks,
    IOptions<DropOptions> options,
    IOptions<FormOptions> formOptions)
{
    public async Task SendAsync(long chatId, IEnumerable<Drop> drops, CancellationToken cancellationToken)
    {
        foreach (var drop in drops)
        {
            var text = TextTemplate.Fill(
                options.Value.DropCardText,
                ("channel", drop.ChannelTitle),
                ("bonus", drop.BonusUrl),
                ("link", await botLinks.StartLinkAsync(drop.Code, cancellationToken)));

            await botClient.SendMessage(
                chatId,
                text,
                ParseMode.Html,
                replyMarkup: DropKeyboards.Card(options.Value, formOptions.Value, drop),
                linkPreviewOptions: LinkPreviewOptions.Disabled,
                cancellationToken: cancellationToken);
        }
    }
}
