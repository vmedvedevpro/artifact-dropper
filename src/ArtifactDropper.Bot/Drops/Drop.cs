namespace ArtifactDropper.Bot.Drops;

/// <summary>
/// A channel and the bonus for subscribing to it, added by an admin of the channel. Subscribers open it by its own
/// link, <c>t.me/&lt;bot&gt;?start=&lt;code&gt;</c>; a channel may have several, one per bonus.
/// </summary>
/// <remarks>
/// A deleted drop stays in the base with the time it was deleted, so the channels and the leads they brought can be
/// counted after the admin took the bonus down. Every query of the bot leaves it out (the query filter of
/// <c>DropConfiguration</c>).
/// </remarks>
internal sealed class Drop
{
    /// <summary>The key, and the parameter of the link a subscriber opens the drop by.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>The id of the channel, the one the subscription is checked in.</summary>
    public long ChannelId { get; init; }

    /// <summary>The title of the channel when the drop was added, as the texts name it.</summary>
    public string ChannelTitle { get; init; } = string.Empty;

    /// <summary>The username of a public channel, or null for a private one.</summary>
    public string? ChannelUsername { get; init; }

    /// <summary>
    /// Where the button of the channel leads: the address of a public channel, or an invite link the bot made for a
    /// private one.
    /// </summary>
    public string JoinUrl { get; init; } = string.Empty;

    public string BonusUrl { get; set; } = string.Empty;

    /// <summary>The user id of the admin who added the drop: the drops <c>/list</c> shows them.</summary>
    public long AddedBy { get; init; }

    public DateTimeOffset AddedAt { get; init; }

    /// <summary>The texts an admin worded for the subscribers of this drop; the rest are those of the settings.</summary>
    public List<DropText> Texts { get; init; } = [];

    /// <summary>When an admin deleted the drop, or null while it is live.</summary>
    public DateTimeOffset? DeletedAt { get; set; }
}
