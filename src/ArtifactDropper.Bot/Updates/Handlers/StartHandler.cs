using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Leads;
using ArtifactDropper.Bot.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Updates.Handlers;

/// <summary>
/// A subscriber opened the link of a drop. Somebody already in the channel gets the bonus straight away, without a
/// button to press; anybody else gets the welcome with the channel and the check.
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

        StartCommand.TryParse(message.Text, out var code);

        if (await database.Drops.FirstOrDefaultAsync(d => d.Code == code, cancellationToken) is not { } drop)
        {
            await botClient.SendMessage(message.Chat.Id, options.Value.UnknownDropText, cancellationToken: cancellationToken);

            return;
        }

        var lead = await database.RememberLeadAsync(message.From!.Id, drop.Code, timeProvider.GetUtcNow(), cancellationToken);

        if (await subscriptionCheck.IsSubscribedAsync(drop, lead.UserId, cancellationToken))
            await bonusDelivery.SendAsync(lead, drop, cancellationToken);
        else
            await botClient.SendMessage(
                message.Chat.Id,
                TextTemplate.Fill(options.Value.WelcomeText, ("channel", drop.ChannelTitle)),
                ParseMode.Html,
                replyMarkup: DropKeyboards.Welcome(options.Value, drop),
                cancellationToken: cancellationToken);
    }
}
