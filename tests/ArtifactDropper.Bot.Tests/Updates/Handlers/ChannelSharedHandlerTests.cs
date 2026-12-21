using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Tests.TestHelpers;
using ArtifactDropper.Bot.Updates.Handlers;

using Telegram.Bot;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Tests.Updates.Handlers;

public class ChannelSharedHandlerTests
{
    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

    private readonly TestDatabase _database = new();

    private readonly DropOptions _options = TestOptions.Texts();

    private readonly PendingChannels _pendingChannels = new();

    public ChannelSharedHandlerTests() => _botClient.Bot();

    /// <summary>
    /// Who of the two is not an admin: the bot, which could then never check a subscription, or the person, who could
    /// then hang a bonus on somebody else's channel.
    /// </summary>
    public static TheoryData<ChatMember, ChatMember> NotBothAdmins =>
        new() { { new ChatMemberMember(), new ChatMemberOwner() }, { new ChatMemberAdministrator(), new ChatMemberMember() } };

    [Theory]
    [MemberData(nameof(NotBothAdmins))]
    public async Task Handle_WhenNotBothAreAdmins_ShouldRefuseAndForgetTheChannel(ChatMember bot, ChatMember person)
    {
        _botClient.Member(TestDrops.ChannelId, TelegramStubs.BotId, bot);
        _botClient.Member(TestDrops.ChannelId, TestUpdates.UserId, person);
        _pendingChannels.Remember(TestUpdates.UserId, new PickedChannel(-1009999, "Канал, выбранный раньше", null));

        await Sut().HandleAsync(TestUpdates.ChannelShared(TestDrops.ChannelId, "Канал", "channel"), CancellationToken.None);

        _botClient.Requests<SendMessageRequest>().Should().ContainSingle().Which.Text.Should().Be(_options.NotChannelAdminText);
        _pendingChannels.TryGet(TestUpdates.UserId, out _).Should().BeFalse();
    }

    [Fact]
    public async Task Handle_WhenBothAreAdmins_ShouldShowTheLiveDropsOfTheChannelAndAskForTheBonus()
    {
        _botClient.Member(TestDrops.ChannelId, TelegramStubs.BotId, new ChatMemberAdministrator());
        _botClient.Member(TestDrops.ChannelId, TestUpdates.UserId, new ChatMemberOwner());
        var live = await _database.AddAsync(TestDrops.Of("live2345"));
        await _database.AddAsync(TestDrops.Of("gone2345", deletedAt: TestDrops.AddedAt));
        await _database.AddAsync(TestDrops.Of("else2345", -1009999));

        await Sut().HandleAsync(TestUpdates.ChannelShared(TestDrops.ChannelId, "Канал", "channel"), CancellationToken.None);

        var messages = _botClient.Requests<SendMessageRequest>();
        messages.Select(m => m.Text).Should().HaveCount(2).And.EndWith(_options.AskBonusUrlText);
        messages[0].Text.Should().Contain($"start={live.Code}");
        _pendingChannels.TryGet(TestUpdates.UserId, out var picked).Should().BeTrue();
        picked.Should().Be(new PickedChannel(TestDrops.ChannelId, "Канал", "channel"));
    }

    private ChannelSharedHandler Sut()
    {
        var options = TestOptions.Of(_options);

        return new ChannelSharedHandler(
            _botClient,
            _database.NewContext(),
            new ChannelAdmins(_botClient),
            _pendingChannels,
            new DropCards(_botClient, new BotLinks(_botClient), options, TestOptions.Form()),
            options);
    }
}
