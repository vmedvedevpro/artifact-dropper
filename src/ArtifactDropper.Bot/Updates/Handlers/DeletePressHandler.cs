using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Persistence;

using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Updates.Handlers;

/// <summary>
/// A press on «Delete» under a card. The card turns into a line that says the drop is gone; the drop itself stays in the
/// base, out of the bot's sight.
/// </summary>
internal sealed class DeletePressHandler(
    ITelegramBotClient botClient,
    DatabaseContext database,
    ManagedDrops managedDrops,
    IOptions<DropOptions> options,
    TimeProvider timeProvider) : IUpdateRouteHandler
{
    public async Task HandleAsync(Update update, CancellationToken cancellationToken)
    {
        var callback = update.CallbackQuery!;

        DropCallback.TryParse(callback.Data, out _, out var code);

        var (drop, refusal) = await managedDrops.FindToDeleteAsync(code, callback.From.Id, cancellationToken);

        if (drop is null)
        {
            await botClient.AnswerCallbackQuery(callback.Id, refusal, true, cancellationToken: cancellationToken);

            return;
        }

        drop.DeletedAt = timeProvider.GetUtcNow();
        await database.SaveChangesAsync(cancellationToken);

        if (callback.Message is { } card)
            await botClient.EditMessageText(
                card.Chat.Id,
                card.Id,
                TextTemplate.Fill(options.Value.DropDeletedText, ("channel", drop.ChannelTitle)),
                ParseMode.Html,
                cancellationToken: cancellationToken);

        await botClient.AnswerCallbackQuery(callback.Id, cancellationToken: cancellationToken);
    }
}
