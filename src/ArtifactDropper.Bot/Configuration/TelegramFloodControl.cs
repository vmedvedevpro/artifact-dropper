namespace ArtifactDropper.Bot.Configuration;

/// <summary>
/// How the Telegram client waits out «Too Many Requests: retry after N» (429). Telegram.Bot does it itself: it reads N
/// off the refusal, waits it out and sends the same request again. The values are the library's own defaults, written
/// out so that the retry is seen where the client is made and does not change unnoticed with the library.
/// </summary>
/// <remarks>
/// Updates are handled one at a time, so a wait inside a handler holds up every update behind it — the ceiling on a
/// single wait is what bounds that. A refusal asking for longer is not waited out at all and fails at once.
/// </remarks>
internal static class TelegramFloodControl
{
    /// <summary>The longest «retry after» that is waited out, in seconds.</summary>
    public const int LongestWaitSeconds = 60;

    /// <summary>How many times one request is sent at most, the first time included.</summary>
    public const int Attempts = 3;
}
