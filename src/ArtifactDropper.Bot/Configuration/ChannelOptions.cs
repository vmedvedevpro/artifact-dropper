namespace ArtifactDropper.Bot.Configuration;

/// <summary>
/// A channel a person has to be subscribed to before the bonus is given: the chat the bot asks Telegram about, and the
/// button under the welcome that leads to it.
/// </summary>
public class ChannelOptions
{
    private const string UsernamePrefix = "@";

    private const string PublicLinkPrefix = "https://t.me/";

    /// <summary>The <c>@username</c> of a public channel, or the numeric id of any channel (<c>-100…</c>).</summary>
    public string ChatId { get; set; } = string.Empty;

    /// <summary>
    /// Where the button leads. A public channel may leave it empty and gets <c>https://t.me/&lt;username&gt;</c>; a private
    /// one has no such address and needs its invite link. An invite link pays off for a public channel too: Telegram
    /// counts who joined through it.
    /// </summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>The caption of the button that leads to the channel.</summary>
    public string ButtonText { get; set; } = string.Empty;

    /// <summary>Whether Telegram takes <see cref="ChatId"/> as a chat: an at sign with a name after it, or a number.</summary>
    public bool HasChatId => IsUsername ? ChatId.Length > UsernamePrefix.Length : long.TryParse(ChatId, out _);

    /// <summary>Whether the button has somewhere to lead: a link of its own, or the address of a public channel.</summary>
    public bool HasLink =>
        string.IsNullOrEmpty(Url)
            ? IsUsername
            : Uri.TryCreate(Url, UriKind.Absolute, out var url) && (url.Scheme == Uri.UriSchemeHttps || url.Scheme == Uri.UriSchemeHttp);

    /// <summary>The address the button leads to; valid once <see cref="HasLink"/> holds.</summary>
    public string Link => string.IsNullOrEmpty(Url) ? PublicLinkPrefix + ChatId[UsernamePrefix.Length..] : Url;

    private bool IsUsername => ChatId.StartsWith(UsernamePrefix, StringComparison.Ordinal);
}
