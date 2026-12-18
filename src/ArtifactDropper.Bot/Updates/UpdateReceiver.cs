using ArtifactDropper.Bot.Configuration;

using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Polling;

namespace ArtifactDropper.Bot.Updates;

/// <summary>
/// Long polling: the bot takes updates by <c>getUpdates</c>, so it needs no public address and no webhook.
/// </summary>
/// <remarks>
/// Pending updates are kept: a person who pressed <c>/start</c> while the bot was down gets the welcome once it is back.
/// The menu of commands is set on every start, before the first update, so a changed caption reaches the clients without
/// a visit to @BotFather.
/// </remarks>
internal sealed class UpdateReceiver(
    ITelegramBotClient botClient,
    IUpdateHandler updateHandler,
    IOptions<DropOptions> options,
    ILogger<UpdateReceiver> logger) : BackgroundService
{
    private static readonly TimeSpan RestartDelay = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var receiverOptions = new ReceiverOptions { AllowedUpdates = AllowedUpdates.Types, DropPendingUpdates = false };

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var me = await botClient.GetMe(stoppingToken);

                // A bot moved here from a bot builder still has its webhook, and Telegram refuses getUpdates while one
                // is set. The updates waiting on it are kept.
                await botClient.DeleteWebhook(cancellationToken: stoppingToken);
                await botClient.SetMyCommands(Commands.Menu(options.Value), cancellationToken: stoppingToken);

                logger.LogInformation(
                    "Long polling started as @{BotUsername} for {UpdateTypes}",
                    me.Username,
                    AllowedUpdates.Types);

                await botClient.ReceiveAsync(updateHandler, receiverOptions, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Long polling stopped, restarting in {RestartDelay}", RestartDelay);

                await Task.Delay(RestartDelay, stoppingToken);
            }
        }
    }
}
