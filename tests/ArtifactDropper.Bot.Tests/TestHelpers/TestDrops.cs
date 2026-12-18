using ArtifactDropper.Bot.Drops;

namespace ArtifactDropper.Bot.Tests.TestHelpers;

/// <summary>A drop of a public channel, added by another admin unless the test says who.</summary>
internal static class TestDrops
{
    public const long ChannelId = -1001234567890;

    public const long OtherAdminId = 2002;

    public static readonly DateTimeOffset AddedAt = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    public static Drop Of(
        string code = "abc23def",
        long channelId = ChannelId,
        long addedBy = OtherAdminId,
        DateTimeOffset? addedAt = null,
        DateTimeOffset? deletedAt = null) =>
        new()
        {
            Code = code,
            ChannelId = channelId,
            ChannelTitle = "Менеджерский нерв",
            ChannelUsername = "nerve",
            JoinUrl = "https://t.me/nerve",
            BonusUrl = "https://example.com/bonus",
            AddedBy = addedBy,
            AddedAt = addedAt ?? AddedAt,
            DeletedAt = deletedAt
        };
}
