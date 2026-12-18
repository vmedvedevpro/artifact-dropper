namespace ArtifactDropper.Bot.Updates;

/// <summary>
/// The <c>/start</c> a Telegram client sends when a person opens the bot. A link <c>t.me/&lt;bot&gt;?start=&lt;source&gt;</c>
/// arrives as <c>/start &lt;source&gt;</c>, which is how a post or an ad that brought the person is told apart.
/// </summary>
internal static class StartCommand
{
    private const string Command = "/start";

    /// <summary>Whether the text is <c>/start</c>, and the source after it, or null when there is none.</summary>
    public static bool TryParse(string? text, out string? source)
    {
        source = null;

        if (text is null || !text.StartsWith(Command, StringComparison.Ordinal))
            return false;

        var rest = text[Command.Length..];

        // "/started" is another word, and "/start@bot" is the form of a group, which the bot does not serve.
        if (rest.Length > 0 && !char.IsWhiteSpace(rest[0]))
            return false;

        source = rest.Trim() is { Length: > 0 } parameter ? parameter : null;

        return true;
    }
}
