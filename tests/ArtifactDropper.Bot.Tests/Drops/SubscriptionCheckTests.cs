using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Tests.TestHelpers;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Tests.Drops;

public class SubscriptionCheckTests
{
    /// <summary>
    /// Every status Telegram gives a member, and whether it counts. A restricted member is still in the channel unless
    /// Telegram says otherwise; a member who left or was banned is not.
    /// </summary>
    public static TheoryData<ChatMember, bool> Statuses =>
        new()
        {
            { new ChatMemberOwner(), true },
            { new ChatMemberAdministrator(), true },
            { new ChatMemberMember(), true },
            { new ChatMemberRestricted { IsMember = true }, true },
            { new ChatMemberRestricted { IsMember = false }, false },
            { new ChatMemberLeft(), false },
            { new ChatMemberBanned(), false }
        };

    [Theory]
    [MemberData(nameof(Statuses))]
    public async Task IsSubscribed_ShouldCountOnlyAPersonWhoIsInTheChannel(ChatMember member, bool subscribed)
    {
        var botClient = Substitute.For<ITelegramBotClient>();
        botClient.Member(TestDrops.ChannelId, TestUpdates.UserId, member);

        var result = await new SubscriptionCheck(botClient).IsSubscribedAsync(TestDrops.Of(), TestUpdates.UserId, CancellationToken.None);

        result.Should().Be(subscribed);
    }
}
