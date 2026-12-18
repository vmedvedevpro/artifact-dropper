namespace ArtifactDropper.Bot.Users;

/// <summary>
/// Everybody who wrote to the bot or pressed its buttons: the subscribers who came for a bonus and the admins who added
/// a channel alike. This is the base the bot is run for, and it stays with whoever runs it rather than with a bot
/// builder.
/// </summary>
internal sealed class UserProfile
{
    /// <summary>The Telegram user id, which is also the id of the private chat with the bot.</summary>
    public long Id { get; init; }

    /// <summary>The username at the last visit, or null for an account without one.</summary>
    public string? Username { get; set; }

    /// <summary>The first name at the last visit.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>The last name at the last visit, or null when there is none.</summary>
    public string? LastName { get; set; }

    public DateTimeOffset FirstSeenAt { get; init; }

    public DateTimeOffset LastSeenAt { get; set; }
}
