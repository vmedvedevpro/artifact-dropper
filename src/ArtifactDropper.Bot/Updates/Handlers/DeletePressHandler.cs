using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Updates.Handlers;

/// <summary>
/// A press on «Delete» under a card. The admin who added the drop deletes it without a question to Telegram — even
/// after the bot was removed from the channel; any other admin of the channel deletes it once Telegram confirms the role.
/// The card turns into a line that says the drop is gone; the drop itself stays in the base, out of the bot's sight.
/// </summary>
internal sealed class DeletePressHandler(
    ITelegramBotClient botClient,
    DatabaseContext database,
    ChannelAdmins channelAdmins,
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

        if (drop.AddedBy != callback.From.Id && !await channelAdmins.IsAdminAsync(drop.ChannelId, callback.From.Id, cancellationToken))
        {
            await botClient.AnswerCallbackQuery(callback.Id, options.Value.NotChannelAdminText, true, cancellationToken: cancellationToken);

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
