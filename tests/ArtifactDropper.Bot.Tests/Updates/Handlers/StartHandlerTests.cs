using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Tests.TestHelpers;
using ArtifactDropper.Bot.Updates.Handlers;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

using Telegram.Bot;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace ArtifactDropper.Bot.Tests.Updates.Handlers;

public class StartHandlerTests
{
    private static readonly DateTimeOffset FirstVisit = new(2026, 12, 18, 10, 0, 0, TimeSpan.Zero);

    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

    private readonly TestDatabase _database = new();

    private readonly DropOptions _options = TestOptions.Texts();

    private readonly FakeTimeProvider _time = new(FirstVisit);

    [Fact]
    public async Task Handle_WhenNotSubscribed_ShouldStoreTheLeadAndSendTheChannelAndTheCheckOfTheDrop()
    {
        var drop = await _database.AddAsync(TestDrops.Of());
        _botClient.Member(drop.ChannelId, TestUpdates.UserId, new ChatMemberLeft());

        await Sut().HandleAsync(TestUpdates.Text($"/start {drop.Code}"), CancellationToken.None);

        var welcome = _botClient.Requests<SendMessageRequest>().Should().ContainSingle().Subject;
        var buttons = welcome.ReplyMarkup.Should().BeOfType<InlineKeyboardMarkup>().Subject.InlineKeyboard.SelectMany(row => row).ToList();
        buttons.Select(b => b.Url).Should().Contain(drop.JoinUrl);
        buttons.Select(b => b.CallbackData).Should().Contain(DropCallback.DataOf(DropAction.Check, drop.Code));

        await using var context = _database.NewContext();
        var lead = await context.Leads.SingleAsync();
        lead.Should().BeEquivalentTo(
            new { TestUpdates.UserId, DropCode = drop.Code, StartedAt = FirstVisit, BonusReceivedAt = (DateTimeOffset?)null });
    }

    [Fact]
    public async Task Handle_WhenSubscribed_ShouldSendTheBonusEveryTimeAndKeepTheFirstVisitAndTheFirstBonus()
    {
        var drop = await _database.AddAsync(TestDrops.Of());
        _botClient.Member(drop.ChannelId, TestUpdates.UserId, new ChatMemberMember());

        await Sut().HandleAsync(TestUpdates.Text($"/start {drop.Code}"), CancellationToken.None);
        _time.Advance(TimeSpan.FromDays(1));
        await Sut().HandleAsync(TestUpdates.Text($"/start {drop.Code}"), CancellationToken.None);

        _botClient.Requests<SendMessageRequest>().Should().HaveCount(2).And.OnlyContain(m => m.Text == _options.BonusText
                                                                                            && ((InlineKeyboardMarkup)m.ReplyMarkup!)
                                                                                            .InlineKeyboard.Single().Single().Url
                                                                                            == drop.BonusUrl);

        await using var context = _database.NewContext();
        (await context.Leads.SingleAsync()).Should().BeEquivalentTo(new { StartedAt = FirstVisit, BonusReceivedAt = FirstVisit });
    }

    [Fact]
    public async Task Handle_WhenTheDropWasDeleted_ShouldSayTheLinkNoLongerWorks()
    {
        var drop = await _database.AddAsync(TestDrops.Of(deletedAt: FirstVisit.AddDays(-1)));

        await Sut().HandleAsync(TestUpdates.Text($"/start {drop.Code}"), CancellationToken.None);

        _botClient.Requests<SendMessageRequest>().Should().ContainSingle().Which.Text.Should().Be(_options.UnknownDropText);
        _botClient.Requests<GetChatMemberRequest>().Should().BeEmpty();
        await using var context = _database.NewContext();
        (await context.Leads.AnyAsync()).Should().BeFalse();
    }

    private StartHandler Sut()
    {
        var context = _database.NewContext();
        var options = TestOptions.Of(_options);
        var subscriberMessages = new SubscriberMessages(_botClient, options);

        return new StartHandler(
            _botClient,
            context,
            new SubscriptionCheck(_botClient),
            new BonusDelivery(subscriberMessages, context, _time),
            subscriberMessages,
            options,
            _time);
    }
}
