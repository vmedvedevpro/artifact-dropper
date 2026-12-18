using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Updates.Handlers;

/// <summary>
/// <c>/list</c>: the drops the admin added, each with its delete button. The drops another admin of the same channel
/// added are shown when the channel is picked; finding them here would mean asking Telegram about every channel in
/// the base.
/// </summary>
internal sealed class ListHandler(
    ITelegramBotClient botClient,
    DatabaseContext database,
    DropCards dropCards,
    IOptions<DropOptions> options) : IUpdateRouteHandler
{
    public async Task HandleAsync(Update update, CancellationToken cancellationToken)
    {
        var message = update.Message!;

        var drops = await database.Drops
                                  .AsNoTracking()
                                  .Where(d => d.AddedBy == message.From!.Id)
                                  .OrderBy(d => d.AddedAt)
                                  .ToListAsync(cancellationToken);

        if (drops.Count == 0)
            await botClient.SendMessage(message.Chat.Id, options.Value.NoDropsText, cancellationToken: cancellationToken);
        else
            await dropCards.SendAsync(message.Chat.Id, drops, cancellationToken);
    }
}
