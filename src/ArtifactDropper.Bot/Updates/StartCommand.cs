namespace ArtifactDropper.Bot.Updates;

/// <summary>
/// The <c>/start</c> a Telegram client sends when a person opens the bot. A link <c>t.me/&lt;bot&gt;?start=&lt;code&gt;</c>
/// arrives as <c>/start &lt;code&gt;</c>: that is how a subscriber reaches the drop of a channel.
/// </summary>
internal static class StartCommand
{
    private const string Command = "/start";

    /// <summary>Whether the text is <c>/start</c>, and the code after it, or null when there is none.</summary>
    public static bool TryParse(string? text, out string? code)
    {
        code = null;

        if (text is null || !text.StartsWith(Command, StringComparison.Ordinal))
            return false;

        var rest = text[Command.Length..];

        // "/started" is another word, and "/start@bot" is the form of a group, which the bot does not serve.
        if (rest.Length > 0 && !char.IsWhiteSpace(rest[0]))
            return false;

        code = rest.Trim() is { Length: > 0 } parameter ? parameter : null;

        return true;
    }
}
