using ArtifactDropper.Bot.Drop;
using ArtifactDropper.Bot.Tests.TestHelpers;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Tests.Drop;

public class SubscriptionCheckTests
{
    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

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
        _botClient.Member(TestOptions.Channel, TestUpdates.UserId, member);

        var result = await Sut(TestOptions.Channel).IsSubscribedAsync(TestUpdates.UserId, CancellationToken.None);

        result.Should().Be(subscribed);
    }

    [Fact]
    public async Task IsSubscribed_WhenOneOfTheChannelsIsMissing_ShouldNotCount()
    {
        _botClient.Member("@first", TestUpdates.UserId, new ChatMemberMember());
        _botClient.Member("@second", TestUpdates.UserId, new ChatMemberLeft());

        var result = await Sut("@first", "@second").IsSubscribedAsync(TestUpdates.UserId, CancellationToken.None);

        result.Should().BeFalse();
    }

    private SubscriptionCheck Sut(params string[] channels) => new(_botClient, TestOptions.Of(TestOptions.Drop(channels)));
}
