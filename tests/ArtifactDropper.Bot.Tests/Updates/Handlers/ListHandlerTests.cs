using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Tests.TestHelpers;
using ArtifactDropper.Bot.Updates.Handlers;

using Telegram.Bot;
using Telegram.Bot.Requests;
using Telegram.Bot.Types.ReplyMarkups;

namespace ArtifactDropper.Bot.Tests.Updates.Handlers;

public class ListHandlerTests
{
    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

    private readonly TestDatabase _database = new();

    private readonly DropOptions _options = TestOptions.Texts();

    public ListHandlerTests() => _botClient.Bot();

    [Fact]
    public async Task Handle_ShouldShowTheLiveDropsTheAdminAddedInTheOrderTheyWereAdded()
    {
        await _database.AddAsync(TestDrops.Of("later234", addedBy: TestUpdates.UserId, addedAt: TestDrops.AddedAt.AddDays(1)));
        await _database.AddAsync(TestDrops.Of("first234", addedBy: TestUpdates.UserId));
        await _database.AddAsync(TestDrops.Of("gone2345", addedBy: TestUpdates.UserId, deletedAt: TestDrops.AddedAt));
        await _database.AddAsync(TestDrops.Of("other234"));

        await Sut().HandleAsync(TestUpdates.Text("/list"), CancellationToken.None);

        _botClient.Requests<SendMessageRequest>()
                  .Select(m => m.ReplyMarkup.Should().BeOfType<InlineKeyboardMarkup>().Subject.InlineKeyboard.Single().Single()
                                .CallbackData)
                  .Should().Equal(DropCallback.DataOf(DropAction.Delete, "first234"), DropCallback.DataOf(DropAction.Delete, "later234"));
    }

    private ListHandler Sut()
    {
        var options = TestOptions.Of(_options);

        return new ListHandler(_botClient, _database.NewContext(), new DropCards(_botClient, new BotLinks(_botClient), options), options);
    }
}
