using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Persistence;
using ArtifactDropper.Bot.Users;

using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Updates;

/// <summary>
/// The single entry point for updates, and the boundary of their errors. It reads the route of an update and hands the
/// update to the handler registered under that route (<see cref="IUpdateRouteHandler"/>), in a scope of its own.
/// Whoever sent a routed update is stored first, the same way for every route, so that the base holds the admins and
/// the subscribers alike and no handler can forget it.
/// </summary>
internal sealed class DropUpdateHandler(
    IServiceScopeFactory scopeFactory,
    IOptions<DropOptions> options,
    TimeProvider timeProvider,
    ILogger<DropUpdateHandler> logger) : IUpdateHandler
{
    public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
    {
        try
        {
            if (update.Route is { } route)
                await HandleAsync(route, update, cancellationToken);
            else if (update.CallbackQuery is { } callback)
                await botClient.AnswerCallbackQuery(callback.Id, cancellationToken: cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            // The person sees the neutral text of the settings, the details stay in the log.
            logger.LogError(exception, "Update {UpdateId} failed", update.Id);

            await ApologiseAsync(botClient, update, cancellationToken);
        }
    }

    public Task HandleErrorAsync(
        ITelegramBotClient botClient,
        Exception exception,
        HandleErrorSource source,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Polling error from {ErrorSource}", source);

        return Task.CompletedTask;
    }

    private async Task HandleAsync(UpdateRoute route, Update update, CancellationToken cancellationToken)
    {
        logger.LogInformation("Update {UpdateId} routed to {UpdateRoute}", update.Id, route);

        await using var scope = scopeFactory.CreateAsyncScope();

        if ((update.Message?.From ?? update.CallbackQuery?.From) is { } user)
            await scope.ServiceProvider
                       .GetRequiredService<DatabaseContext>()
                       .RememberUserAsync(user, timeProvider.GetUtcNow(), cancellationToken);

        await scope.ServiceProvider
                   .GetRequiredKeyedService<IUpdateRouteHandler>(route)
                   .HandleAsync(update, cancellationToken);
    }

    /// <summary>
    /// The failure text, as a pop-up after a press — a press left unanswered keeps the button spinning — and as a message
    /// after anything else. Failing to say it is logged and goes no further: the next update must not wait on it.
    /// </summary>
    private async Task ApologiseAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
    {
        try
        {
            if (update.CallbackQuery is { } callback)
                await botClient.AnswerCallbackQuery(
                    callback.Id,
                    options.Value.FailureText,
                    true,
                    cancellationToken: cancellationToken);
            else if (update.Message is { } message)
                await botClient.SendMessage(message.Chat.Id, options.Value.FailureText, cancellationToken: cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "The failure of update {UpdateId} could not be reported to the user", update.Id);
        }
    }
}
