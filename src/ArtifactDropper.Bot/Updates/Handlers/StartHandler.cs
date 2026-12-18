using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drop;
using ArtifactDropper.Bot.Leads;
using ArtifactDropper.Bot.Persistence;

using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Updates.Handlers;

/// <summary>
/// A person opened the bot. Somebody already subscribed gets the bonus straight away, without a button to press; anybody
/// else gets the welcome with the channels and the check.
/// </summary>
internal sealed class StartHandler(
    ITelegramBotClient botClient,
    DatabaseContext database,
    SubscriptionCheck subscriptionCheck,
    BonusDelivery bonusDelivery,
    IOptions<DropOptions> options,
    TimeProvider timeProvider) : IUpdateRouteHandler
{
    public async Task HandleAsync(Update update, CancellationToken cancellationToken)
    {
        var message = update.Message!;

        StartCommand.TryParse(message.Text, out var source);

        var lead = await database.RememberAsync(message.From!, source, timeProvider.GetUtcNow(), cancellationToken);

        if (await subscriptionCheck.IsSubscribedAsync(lead.Id, cancellationToken))
            await bonusDelivery.SendAsync(lead, cancellationToken);
        else
            await botClient.SendMessage(
                message.Chat.Id,
                options.Value.WelcomeText,
                ParseMode.Html,
                replyMarkup: DropKeyboards.Welcome(options.Value),
                cancellationToken: cancellationToken);
    }
}
