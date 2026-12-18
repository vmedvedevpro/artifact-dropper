using Telegram.Bot;

namespace ArtifactDropper.Bot.Drops;

/// <summary>
/// The link a subscriber opens a drop by, <c>https://t.me/&lt;bot&gt;?start=&lt;code&gt;</c>. The username of the bot
/// is asked of Telegram once, on the first card: it belongs to the token, and a fork's bot has its own.
/// </summary>
internal sealed class BotLinks(ITelegramBotClient botClient)
{
    private string? _username;

    public async Task<string> StartLinkAsync(string code, CancellationToken cancellationToken)
    {
        _username ??= (await botClient.GetMe(cancellationToken)).Username;

        return $"https://t.me/{_username}?start={code}";
    }
}
