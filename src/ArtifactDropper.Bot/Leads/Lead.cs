namespace ArtifactDropper.Bot.Leads;

/// <summary>
/// A person who opened a drop, and whether they got its bonus. One person who takes the bonuses of two channels is two
/// leads, one for each admin's drop; who the person is lives in the profile of the user.
/// </summary>
internal sealed class Lead
{
    /// <summary>The Telegram user id, the id of the profile.</summary>
    public long UserId { get; init; }

    /// <summary>The code of the drop.</summary>
    public string DropCode { get; init; } = string.Empty;

    /// <summary>When the person opened the drop for the first time.</summary>
    public DateTimeOffset StartedAt { get; init; }

    /// <summary>When the bonus was sent for the first time, or null while it has not been.</summary>
    public DateTimeOffset? BonusReceivedAt { get; set; }
}
