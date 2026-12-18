using Telegram.Bot;
using Telegram.Bot.Polling;

namespace ArtifactDropper.Bot.Updates;

/// <summary>
/// Long polling: the bot takes updates by <c>getUpdates</c>, so it needs no public address and no webhook.
/// </summary>
/// <remarks>
/// Pending updates are kept: a person who pressed <c>/start</c> while the bot was down gets the welcome once it is back.
/// </remarks>
internal sealed class UpdateReceiver(
    ITelegramBotClient botClient,
    IUpdateHandler updateHandler,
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
