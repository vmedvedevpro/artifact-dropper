using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Persistence;
using ArtifactDropper.Bot.Tests.TestHelpers;
using ArtifactDropper.Bot.Updates;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

using Telegram.Bot;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Tests.Updates;

/// <summary>
/// The entry of every update: the sender goes into the base, and whatever broke after that, the person is told so in
/// the words of the settings. A press Telegram is not answered keeps its button spinning, and a message nobody answers
/// looks like a dead bot.
/// </summary>
public class DropUpdateHandlerTests
{
    private static readonly DateTimeOffset FirstVisit = new(2026, 12, 18, 10, 0, 0, TimeSpan.Zero);

    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

    private readonly TestDatabase _database = new();

    private readonly DropOptions _options = TestOptions.Texts();

    private readonly FakeTimeProvider _time = new(FirstVisit);

    [Fact]
    public async Task HandleUpdate_WhenThePressFails_ShouldAnswerItWithTheFailurePopUp()
    {
        await Sut(UpdateRoute.CheckPress).HandleUpdateAsync(_botClient, TestUpdates.Press(Check), CancellationToken.None);

        var answer = _botClient.Requests<AnswerCallbackQueryRequest>().Should().ContainSingle().Subject;
        answer.Text.Should().Be(_options.FailureText);
        answer.ShowAlert.Should().BeTrue();
    }

    [Fact]
    public async Task HandleUpdate_WhenTheMessageFails_ShouldSendTheFailureText()
    {
        await Sut(UpdateRoute.Intro).HandleUpdateAsync(_botClient, TestUpdates.Text("/start"), CancellationToken.None);

        _botClient.Requests<SendMessageRequest>().Should().ContainSingle().Which.Text.Should().Be(_options.FailureText);
    }

    [Fact]
    public async Task HandleUpdate_WhenThePressNamesNoDrop_ShouldAnswerItWithNothing()
    {
        await Sut(UpdateRoute.CheckPress).HandleUpdateAsync(_botClient, TestUpdates.Press("something-else"), CancellationToken.None);

        _botClient.Requests<AnswerCallbackQueryRequest>().Should().ContainSingle().Which.Text.Should().BeNull();
    }

    [Fact]
    public async Task HandleUpdate_ShouldStoreTheSenderBeforeTheHandlerRefreshingTheNamesAndKeepingTheFirstVisit()
    {
        // The handler fails every time: the profile is in the base all the same.
        var sut = Sut(UpdateRoute.Intro);

        await sut.HandleUpdateAsync(_botClient, TestUpdates.Text("/start"), CancellationToken.None);
        _time.Advance(TimeSpan.FromDays(3));
        await sut.HandleUpdateAsync(_botClient, TestUpdates.Text("/start", "renamed"), CancellationToken.None);

        await using var context = _database.NewContext();
        (await context.Users.SingleAsync()).Should().BeEquivalentTo(
            new { Username = "renamed", FirstSeenAt = FirstVisit, LastSeenAt = FirstVisit.AddDays(3) });
    }

    private static string Check => DropCallback.DataOf(DropAction.Check, "abc23def");

    /// <summary>The router with a handler under the route that fails, whatever it is given.</summary>
    private DropUpdateHandler Sut(UpdateRoute route)
    {
        var handler = Substitute.For<IUpdateRouteHandler>();
        handler.HandleAsync(Arg.Any<Update>(), Arg.Any<CancellationToken>()).Returns(_ => throw new InvalidOperationException("boom"));

        var provider = new ServiceCollection()
                       .AddDbContext<DatabaseContext>(_database.Configure)
                       .AddKeyedScoped<IUpdateRouteHandler>(route, (_, _) => handler)
                       .BuildServiceProvider();

        return new DropUpdateHandler(
            provider.GetRequiredService<IServiceScopeFactory>(),
            TestOptions.Of(_options),
            _time,
            NullLogger<DropUpdateHandler>.Instance);
    }
}
