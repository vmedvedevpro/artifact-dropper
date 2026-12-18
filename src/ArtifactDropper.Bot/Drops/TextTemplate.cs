using System.Net;

namespace ArtifactDropper.Bot.Drops;

/// <summary>
/// Fills the placeholders of a text of the settings. The values are titles and links other people wrote, and the text
/// goes out as HTML: an unescaped «&lt;» in the title of a channel would make Telegram refuse the whole message.
/// </summary>
internal static class TextTemplate
{
    public static string Fill(string template, params (string Name, string Value)[] values) =>
        values.Aggregate(template, (text, value) => text.Replace($"{{{value.Name}}}", WebUtility.HtmlEncode(value.Value)));
}
