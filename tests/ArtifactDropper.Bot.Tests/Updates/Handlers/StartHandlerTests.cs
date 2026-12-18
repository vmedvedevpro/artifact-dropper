using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drop;
using ArtifactDropper.Bot.Tests.TestHelpers;
using ArtifactDropper.Bot.Updates.Handlers;

using Microsoft.Extensions.Time.Testing;

using Telegram.Bot;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace ArtifactDropper.Bot.Tests.Updates.Handlers;

public class StartHandlerTests : IAsyncLifetime
{
    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 18, 10, 0, 0, TimeSpan.Zero));

    private TestDatabase _database = null!;

    public async Task InitializeAsync() => _database = await TestDatabase.CreateAsync();

    public async Task DisposeAsync() => await _database.DisposeAsync();

    [Fact]
    public async Task Handle_WhenNotSubscribed_ShouldSendTheWelcomeWithAButtonPerChannelAndTheCheckUnderThem()
    {
        var options = TestOptions.Drop("@first", "-1002000");
        options.Channels[1].Url = "https://t.me/+invite";
        _botClient.Member("@first", TestUpdates.UserId, new ChatMemberLeft());

        await HandleAsync(TestUpdates.Text("/start"), options);

        var welcome = _botClient.Requests<SendMessageRequest>().Should().ContainSingle().Subject;
        welcome.Text.Should().Be(options.WelcomeText);
        welcome.ParseMode.Should().Be(ParseMode.Html);
        var rows = ((InlineKeyboardMarkup)welcome.ReplyMarkup!).InlineKeyboard.Select(row => row.Single()).ToList();
        rows.Select(b => b.Url).Should().Equal("https://t.me/first", "https://t.me/+invite", null);
        rows[2].CallbackData.Should().Be(DropKeyboards.CheckData);
    }

    [Fact]
    public async Task Handle_WhenAlreadySubscribed_ShouldSendTheBonusRightAwayAndRecordIt()
    {
        var options = TestOptions.Drop();
        _botClient.Member(TestOptions.Channel, TestUpdates.UserId, new ChatMemberMember());

        await HandleAsync(TestUpdates.Text("/start"), options);

        var bonus = _botClient.Requests<SendMessageRequest>().Should().ContainSingle().Subject;
        bonus.Text.Should().Be(options.BonusText);
        ((InlineKeyboardMarkup)bonus.ReplyMarkup!).InlineKeyboard.Single().Single().Url.Should().Be(TestOptions.BonusUrl);
        await using var context = _database.NewContext();
        context.Leads.Single().BonusReceivedAt.Should().Be(_time.GetUtcNow());
    }

    [Fact]
    public async Task Handle_WhenTheLeadComesBackByAnotherLink_ShouldKeepTheFirstSourceAndRefreshTheName()
    {
        // The source tells which post or ad found the person; a later visit must not take the lead away from it.
        var options = TestOptions.Drop();
        _botClient.Member(TestOptions.Channel, TestUpdates.UserId, new ChatMemberLeft());
        var startedAt = _time.GetUtcNow();

        await HandleAsync(TestUpdates.Text("/start post_12"), options);
        _time.Advance(TimeSpan.FromDays(1));
        await HandleAsync(TestUpdates.Text("/start ads_3", "renamed"), options);

        await using var context = _database.NewContext();
        var lead = context.Leads.Should().ContainSingle().Subject;
        lead.Source.Should().Be("post_12");
        lead.StartedAt.Should().Be(startedAt);
        lead.Username.Should().Be("renamed");
        lead.BonusReceivedAt.Should().BeNull();
    }

    private async Task HandleAsync(Update update, DropOptions options)
    {
        await using var context = _database.NewContext();
        var wrapped = TestOptions.Of(options);
        var sut = new StartHandler(
            _botClient,
            context,
            new SubscriptionCheck(_botClient, wrapped),
            new BonusDelivery(_botClient, context, wrapped, _time),
            wrapped,
            _time);

        await sut.HandleAsync(update, CancellationToken.None);
    }
}
