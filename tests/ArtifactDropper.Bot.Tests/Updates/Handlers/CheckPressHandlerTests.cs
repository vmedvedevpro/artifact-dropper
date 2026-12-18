using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drop;
using ArtifactDropper.Bot.Tests.TestHelpers;
using ArtifactDropper.Bot.Updates.Handlers;

using Microsoft.Extensions.Time.Testing;

using Telegram.Bot;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Tests.Updates.Handlers;

public class CheckPressHandlerTests : IAsyncLifetime
{
    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 18, 10, 0, 0, TimeSpan.Zero));

    private readonly DropOptions _options = TestOptions.Drop();

    private TestDatabase _database = null!;

    public async Task InitializeAsync() => _database = await TestDatabase.CreateAsync();

    public async Task DisposeAsync() => await _database.DisposeAsync();

    [Fact]
    public async Task Handle_WhenNotSubscribed_ShouldAnswerWithAPopUpAndPutNothingInTheChat()
    {
        _botClient.Member(TestOptions.Channel, TestUpdates.UserId, new ChatMemberLeft());

        await HandleAsync();

        _botClient.Requests<SendMessageRequest>().Should().BeEmpty();
        var answer = _botClient.Requests<AnswerCallbackQueryRequest>().Should().ContainSingle().Subject;
        answer.Text.Should().Be(_options.NotSubscribedText);
        answer.ShowAlert.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WhenSubscribed_ShouldSendTheBonusBeforeAnsweringThePress()
    {
        // The press is answered last: a bonus that failed on the way leaves it to the failure pop-up of the router.
        _botClient.Member(TestOptions.Channel, TestUpdates.UserId, new ChatMemberMember());

        await HandleAsync();

        _botClient.Sent().Should().Equal(typeof(SendMessageRequest), typeof(AnswerCallbackQueryRequest));
        _botClient.Requests<SendMessageRequest>().Single().Text.Should().Be(_options.BonusText);
        _botClient.Requests<AnswerCallbackQueryRequest>().Single().Text.Should().BeNull();
    }

    [Fact]
    public async Task Handle_WhenTheBonusIsAskedForAgain_ShouldSendItAndKeepTheTimeOfTheFirst()
    {
        _botClient.Member(TestOptions.Channel, TestUpdates.UserId, new ChatMemberMember());
        var firstAt = _time.GetUtcNow();

        await HandleAsync();
        _time.Advance(TimeSpan.FromHours(3));
        await HandleAsync();

        _botClient.Requests<SendMessageRequest>().Should().HaveCount(2);
        await using var context = _database.NewContext();
        context.Leads.Single().BonusReceivedAt.Should().Be(firstAt);
    }

    private async Task HandleAsync()
    {
        await using var context = _database.NewContext();
        var options = TestOptions.Of(_options);
        var sut = new CheckPressHandler(
            _botClient,
            context,
            new SubscriptionCheck(_botClient, options),
            new BonusDelivery(_botClient, context, options, _time),
            options,
            _time);

        await sut.HandleAsync(TestUpdates.Press(DropKeyboards.CheckData), CancellationToken.None);
    }
}
