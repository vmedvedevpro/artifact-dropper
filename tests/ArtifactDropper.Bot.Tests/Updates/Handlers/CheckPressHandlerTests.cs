using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Tests.TestHelpers;
using ArtifactDropper.Bot.Updates.Handlers;

using Microsoft.Extensions.Time.Testing;

using Telegram.Bot;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Tests.Updates.Handlers;

public class CheckPressHandlerTests
{
    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

    private readonly TestDatabase _database = new();

    private readonly DropOptions _options = TestOptions.Texts();

    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 18, 10, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task Handle_WhenNotSubscribed_ShouldAnswerWithThePopUpOfTheDropAndSendNothing()
    {
        var drop = TestDrops.Of();
        drop.Reword(DropTextKind.NotSubscribed, "Сначала подпишись");
        await _database.AddAsync(drop);
        _botClient.Member(drop.ChannelId, TestUpdates.UserId, new ChatMemberLeft());

        await Sut().HandleAsync(TestUpdates.Press(DropCallback.DataOf(DropAction.Check, drop.Code)), CancellationToken.None);

        var answer = _botClient.Requests<AnswerCallbackQueryRequest>().Should().ContainSingle().Subject;
        answer.Text.Should().Be("Сначала подпишись");
        answer.ShowAlert.Should().BeTrue();
        _botClient.Requests<SendMessageRequest>().Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WhenSubscribed_ShouldSendTheBonusBeforeAnsweringThePress()
    {
        var drop = await _database.AddAsync(TestDrops.Of());
        _botClient.Member(drop.ChannelId, TestUpdates.UserId, new ChatMemberMember());

        await Sut().HandleAsync(TestUpdates.Press(DropCallback.DataOf(DropAction.Check, drop.Code)), CancellationToken.None);

        // Answered first, a bonus that failed on the way would leave the press with nothing to say it failed.
        _botClient.Sent().Should().Equal(typeof(SendMessageRequest), typeof(AnswerCallbackQueryRequest));
        _botClient.Requests<AnswerCallbackQueryRequest>().Single().Text.Should().BeNull();
    }

    private CheckPressHandler Sut()
    {
        var context = _database.NewContext();
        var options = TestOptions.Of(_options);

        return new CheckPressHandler(
            _botClient,
            context,
            new SubscriptionCheck(_botClient),
            new BonusDelivery(new SubscriberMessages(_botClient, options), context, _time),
            options,
            _time);
    }
}
