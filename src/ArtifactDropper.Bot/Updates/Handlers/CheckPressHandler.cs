using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drop;
using ArtifactDropper.Bot.Leads;
using ArtifactDropper.Bot.Persistence;

using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Updates.Handlers;

/// <summary>
/// A press on «I subscribed». Not subscribed yet: a pop-up, and nothing new in the chat. Subscribed: the bonus, and only
/// then the answer to the press, so a bonus that failed on the way leaves the press for the failure pop-up of the router.
/// </summary>
internal sealed class CheckPressHandler(
    ITelegramBotClient botClient,
    DatabaseContext database,
    SubscriptionCheck subscriptionCheck,
    BonusDelivery bonusDelivery,
    IOptions<DropOptions> options,
    TimeProvider timeProvider) : IUpdateRouteHandler
{
    public async Task HandleAsync(Update update, CancellationToken cancellationToken)
    {
        var callback = update.CallbackQuery!;

        // A press reaches the bot without a /start of its own when the welcome predates the base: the lead has no source.
        var lead = await database.RememberAsync(callback.From, null, timeProvider.GetUtcNow(), cancellationToken);

        if (!await subscriptionCheck.IsSubscribedAsync(lead.Id, cancellationToken))
        {
            await botClient.AnswerCallbackQuery(callback.Id, options.Value.NotSubscribedText, true, cancellationToken: cancellationToken);

            return;
        }

        await bonusDelivery.SendAsync(lead, cancellationToken);

        await botClient.AnswerCallbackQuery(callback.Id, cancellationToken: cancellationToken);
    }
}
