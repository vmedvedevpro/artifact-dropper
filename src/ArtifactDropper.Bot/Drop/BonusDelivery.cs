using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Leads;
using ArtifactDropper.Bot.Persistence;

using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Drop;

/// <summary>
/// The bonus, sent to the private chat of the lead. It is sent every time it is asked for — a person who lost the
/// message gets it again — and the time of the first one is what the lead keeps.
/// </summary>
internal sealed class BonusDelivery(
    ITelegramBotClient botClient,
    DatabaseContext database,
    IOptions<DropOptions> options,
    TimeProvider timeProvider)
{
    public async Task SendAsync(Lead lead, CancellationToken cancellationToken)
    {
        await botClient.SendMessage(
            lead.Id,
            options.Value.BonusText,
            ParseMode.Html,
            replyMarkup: DropKeyboards.Bonus(options.Value),
            cancellationToken: cancellationToken);

        lead.BonusReceivedAt ??= timeProvider.GetUtcNow();

        await database.SaveChangesAsync(cancellationToken);
    }
}
