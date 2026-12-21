using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Tests.TestHelpers;
using ArtifactDropper.Bot.Updates.Handlers;

using Microsoft.Extensions.Time.Testing;

using Telegram.Bot;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Tests.Updates.Handlers;

public class DeletePressHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 18, 10, 0, 0, TimeSpan.Zero);

    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

    private readonly TestDatabase _database = new();

    private readonly DropOptions _options = TestOptions.Texts();

    [Fact]
    public async Task Handle_WhenAnAdminOfTheChannelPresses_ShouldKeepTheDropInTheBaseAsDeletedAndSaySoOnTheCard()
    {
        var drop = await _database.AddAsync(TestDrops.Of());
        _botClient.Member(drop.ChannelId, TestUpdates.UserId, new ChatMemberAdministrator());

        await Sut().HandleAsync(TestUpdates.Press(DropCallback.DataOf(DropAction.Delete, drop.Code)), CancellationToken.None);

        (await _database.DropsAsync()).Should().ContainSingle().Which.DeletedAt.Should().Be(Now);
        var card = _botClient.Requests<EditMessageTextRequest>().Should().ContainSingle().Subject;
        card.MessageId.Should().Be(TestUpdates.CardMessageId);
        card.Text.Should().Be($"Удалено: {drop.ChannelTitle}");
    }

    [Fact]
    public async Task Handle_WhenSomebodyElsePresses_ShouldRefuseAndKeepTheDrop()
    {
        var drop = await _database.AddAsync(TestDrops.Of());
        _botClient.Member(drop.ChannelId, TestUpdates.UserId, new ChatMemberMember());

        await Sut().HandleAsync(TestUpdates.Press(DropCallback.DataOf(DropAction.Delete, drop.Code)), CancellationToken.None);

        _botClient.Requests<AnswerCallbackQueryRequest>().Should().ContainSingle().Which.Text.Should().Be(_options.NotChannelAdminText);
        _botClient.Requests<EditMessageTextRequest>().Should().BeEmpty();
        (await _database.DropsAsync()).Single().DeletedAt.Should().BeNull();
    }

    private DeletePressHandler Sut()
    {
        var context = _database.NewContext();
        var options = TestOptions.Of(_options);

        return new DeletePressHandler(
            _botClient,
            context,
            new ManagedDrops(context, new ChannelAdmins(_botClient), options),
            options,
            new FakeTimeProvider(Now));
    }
}
