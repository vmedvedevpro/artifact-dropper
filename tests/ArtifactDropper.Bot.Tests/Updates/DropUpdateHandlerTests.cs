using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drop;
using ArtifactDropper.Bot.Tests.TestHelpers;
using ArtifactDropper.Bot.Updates;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using Telegram.Bot;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Tests.Updates;

/// <summary>
/// The boundary of the errors. A press Telegram is not answered keeps its button spinning, and a <c>/start</c> nobody
/// answers looks like a dead bot; whatever broke, the person is told so in the words of the settings.
/// </summary>
public class DropUpdateHandlerTests
{
    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

    private readonly DropOptions _options = TestOptions.Drop();

    [Fact]
    public async Task HandleUpdate_WhenThePressFails_ShouldAnswerItWithTheFailurePopUp()
    {
        await Sut(Failing(UpdateRoute.CheckPress)).HandleUpdateAsync(
            _botClient,
            TestUpdates.Press(DropKeyboards.CheckData),
            CancellationToken.None);

        var answer = _botClient.Requests<AnswerCallbackQueryRequest>().Should().ContainSingle().Subject;
        answer.Text.Should().Be(_options.FailureText);
        answer.ShowAlert.Should().BeTrue();
    }

    [Fact]
    public async Task HandleUpdate_WhenTheStartFails_ShouldSendTheFailureText()
    {
        await Sut(Failing(UpdateRoute.Start)).HandleUpdateAsync(_botClient, TestUpdates.Text("/start"), CancellationToken.None);

        _botClient.Requests<SendMessageRequest>().Should().ContainSingle().Which.Text.Should().Be(_options.FailureText);
    }

    [Fact]
    public async Task HandleUpdate_WhenThePressIsNotTheCheck_ShouldAnswerItWithNothing()
    {
        await Sut(new ServiceCollection()).HandleUpdateAsync(_botClient, TestUpdates.Press("something-else"), CancellationToken.None);

        _botClient.Requests<AnswerCallbackQueryRequest>().Should().ContainSingle().Which.Text.Should().BeNull();
    }

    private static IServiceCollection Failing(UpdateRoute route)
    {
        var handler = Substitute.For<IUpdateRouteHandler>();
        handler.HandleAsync(Arg.Any<Update>(), Arg.Any<CancellationToken>()).Returns(_ => throw new InvalidOperationException("boom"));

        return new ServiceCollection().AddKeyedScoped<IUpdateRouteHandler>(route, (_, _) => handler);
    }

    private DropUpdateHandler Sut(IServiceCollection services) =>
        new(
            services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>(),
            TestOptions.Of(_options),
            NullLogger<DropUpdateHandler>.Instance);
}
