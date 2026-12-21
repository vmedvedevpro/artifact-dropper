using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Leads;
using ArtifactDropper.Bot.Persistence;

using Microsoft.EntityFrameworkCore;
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

        DropCallback.TryParse(callback.Data, out _, out var code);

        if (await database.Drops.FirstOrDefaultAsync(d => d.Code == code, cancellationToken) is not { } drop)
        {
            await botClient.AnswerCallbackQuery(callback.Id, options.Value.UnknownDropText, true, cancellationToken: cancellationToken);

            return;
        }

        var lead = await database.RememberLeadAsync(callback.From.Id, drop.Code, timeProvider.GetUtcNow(), cancellationToken);

        if (!await subscriptionCheck.IsSubscribedAsync(drop, lead.UserId, cancellationToken))
        {
            await botClient.AnswerCallbackQuery(
                callback.Id,
                drop.TextOf(DropTextKind.NotSubscribed, options.Value),
                true,
                cancellationToken: cancellationToken);

            return;
        }

        await bonusDelivery.SendAsync(lead, drop, cancellationToken);

        await botClient.AnswerCallbackQuery(callback.Id, cancellationToken: cancellationToken);
    }
}
