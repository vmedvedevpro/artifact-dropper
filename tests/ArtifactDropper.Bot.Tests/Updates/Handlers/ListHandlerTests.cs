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

    [Fact]
    public async Task Handle_WhenTheBotHasAnAddress_ShouldOpenThePageOfTheDropFromItsCard()
    {
        var drop = await _database.AddAsync(TestDrops.Of(addedBy: TestUpdates.UserId));

        await Sut("https://bot.example.com/").HandleAsync(TestUpdates.Text("/list"), CancellationToken.None);

        _botClient.Requests<SendMessageRequest>().Single().ReplyMarkup.Should().BeOfType<InlineKeyboardMarkup>()
                  .Which.InlineKeyboard.Single().First().WebApp!.Url.Should().Be($"https://bot.example.com/form.html?drop={drop.Code}");
    }

    private ListHandler Sut(string? publicUrl = null)
    {
        var options = TestOptions.Of(_options);
        var dropCards = new DropCards(_botClient, new BotLinks(_botClient), options, TestOptions.Form(publicUrl));

        return new ListHandler(_botClient, _database.NewContext(), dropCards, options);
    }
}
