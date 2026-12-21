using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Tests.TestHelpers;
using ArtifactDropper.Bot.Updates.Handlers;

using Microsoft.Extensions.Time.Testing;

using Telegram.Bot;
using Telegram.Bot.Requests;

namespace ArtifactDropper.Bot.Tests.Updates.Handlers;

public class TextHandlerTests
{
    private const string BonusUrl = "https://notion.so/guide";

    private static readonly DateTimeOffset Now = new(2026, 12, 18, 10, 0, 0, TimeSpan.Zero);

    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

    private readonly TestDatabase _database = new();

    private readonly DropOptions _options = TestOptions.Texts();

    private readonly PendingChannels _pendingChannels = new();

    public TextHandlerTests() => _botClient.Bot();

    [Fact]
    public async Task Handle_WhenTheTextIsNoLink_ShouldAskAgainAndKeepTheChannel()
    {
        Pick("nerve");

        await Sut().HandleAsync(TestUpdates.Text("гайд в ноушене"), CancellationToken.None);
        await Sut().HandleAsync(TestUpdates.Text(BonusUrl), CancellationToken.None);

        _botClient.Requests<SendMessageRequest>()[0].Text.Should().Be(_options.InvalidBonusUrlText);
        (await _database.DropsAsync()).Should().ContainSingle().Which.BonusUrl.Should().Be(BonusUrl);
    }

    [Fact]
    public async Task Handle_WhenTheLinkComesForAPublicChannel_ShouldAddTheDropAndSendItsLinkForSubscribers()
    {
        Pick("nerve");

        await Sut().HandleAsync(TestUpdates.Text($"  {BonusUrl} "), CancellationToken.None);

        var drop = (await _database.DropsAsync()).Should().ContainSingle().Subject;
        drop.Should().BeEquivalentTo(
            new
            {
                TestDrops.ChannelId,
                ChannelTitle = "Нерв",
                ChannelUsername = "nerve",
                JoinUrl = "https://t.me/nerve",
                BonusUrl,
                AddedBy = TestUpdates.UserId,
                AddedAt = Now,
                DeletedAt = (DateTimeOffset?)null
            });
        _botClient.Requests<SendMessageRequest>().Should().ContainSingle()
                  .Which.Text.Should().Contain($"https://t.me/{TelegramStubs.BotUsername}?start={drop.Code}");
        _pendingChannels.TryGet(TestUpdates.UserId, out _).Should().BeFalse();
    }

    [Fact]
    public async Task Handle_WhenTheChannelIsPrivate_ShouldLeadSubscribersByAnInviteLinkOfItsOwn()
    {
        const string invite = "https://t.me/+AbCdEf";
        _botClient.InviteLink(TestDrops.ChannelId, invite);
        Pick(null);

        await Sut().HandleAsync(TestUpdates.Text(BonusUrl), CancellationToken.None);

        (await _database.DropsAsync()).Should().ContainSingle().Which.JoinUrl.Should().Be(invite);
    }

    private void Pick(string? username) =>
        _pendingChannels.Remember(TestUpdates.UserId, new PickedChannel(TestDrops.ChannelId, "Нерв", username));

    private TextHandler Sut()
    {
        var options = TestOptions.Of(_options);

        return new TextHandler(
            _botClient,
            _database.NewContext(),
            _pendingChannels,
            new DropCards(_botClient, new BotLinks(_botClient), options, TestOptions.Form()),
            options,
            new FakeTimeProvider(Now));
    }
}
