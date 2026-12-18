namespace ArtifactDropper.Bot.Leads;

/// <summary>
/// A person who opened the bot: who they are, which link brought them and whether they got the bonus. This is the base a
/// lead magnet is run for, and it stays with whoever runs the bot rather than with a bot builder.
/// </summary>
internal sealed class Lead
{
    /// <summary>The Telegram user id, which is also the id of the private chat with the bot.</summary>
    public long Id { get; init; }

    /// <summary>The username at the last visit, or null for an account without one.</summary>
    public string? Username { get; set; }

    /// <summary>The first name at the last visit.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// The parameter of the link that brought the person the first time, <c>t.me/&lt;bot&gt;?start=&lt;source&gt;</c>, or
    /// null for a plain start. The first link wins: a later visit by another link does not take the lead away from
    /// the post that found the person.
    /// </summary>
    public string? Source { get; init; }

    /// <summary>When the person opened the bot for the first time.</summary>
    public DateTimeOffset StartedAt { get; init; }

    /// <summary>When the bonus was sent for the first time, or null while it has not been.</summary>
    public DateTimeOffset? BonusReceivedAt { get; set; }
}
