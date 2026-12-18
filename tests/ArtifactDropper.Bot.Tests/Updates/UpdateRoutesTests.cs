using ArtifactDropper.Bot.Drop;
using ArtifactDropper.Bot.Tests.TestHelpers;
using ArtifactDropper.Bot.Updates;
using ArtifactDropper.Bot.Updates.Handlers;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Tests.Updates;

/// <summary>
/// Every kind of update the bot takes, walked from the update itself through its route to the handler the registration
/// of the host gives for it. A route that reads wrong, or a handler that is missing or registered under another key,
/// would drop a whole kind of update without a word in any other test.
/// </summary>
public class UpdateRoutesTests
{
    /// <summary>The route goes by its name: the enum is internal to the host, and a theory is public.</summary>
    public static TheoryData<Update, string, Type> Samples =>
        new()
        {
            { TestUpdates.Text("/start post_12"), nameof(UpdateRoute.Start), typeof(StartHandler) },
            { TestUpdates.Press(DropKeyboards.CheckData), nameof(UpdateRoute.CheckPress), typeof(CheckPressHandler) }
        };

    /// <summary>What the bot leaves alone: it serves its private chat and its own button only.</summary>
    public static TheoryData<Update> Strangers =>
    [
        TestUpdates.Text("привет"),
        TestUpdates.Text("/start", chatType: ChatType.Supergroup),
        TestUpdates.Press("something-else")
    ];

    [Theory]
    [MemberData(nameof(Samples))]
    public void Route_ShouldLeadTheUpdateToItsOwnHandlerInTheRegistrationOfTheHost(Update update, string routeName, Type handler)
    {
        var route = Enum.Parse<UpdateRoute>(routeName);
        using var provider = Registration().BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var scope = provider.CreateScope();

        update.Route.Should().Be(route);
        scope.ServiceProvider.GetRequiredKeyedService<IUpdateRouteHandler>(route).Should().BeOfType(handler);
    }

    [Theory]
    [MemberData(nameof(Strangers))]
    public void Route_WhenTheUpdateIsNotTheBotsBusiness_ShouldBeNone(Update update) =>
        update.Route.Should().BeNull();

    [Fact]
    public void Samples_ShouldCoverEveryRoute()
    {
        // A route added without a sample here would go unchecked.
        Samples.Select(row => Enum.Parse<UpdateRoute>((string)row[1])).Should().BeEquivalentTo(Enum.GetValues<UpdateRoute>());
    }

    /// <summary>The registration of the host for the updates, with Telegram stood in for.</summary>
    private static IServiceCollection Registration()
    {
        var configuration = new ConfigurationBuilder()
                            .AddInMemoryCollection(
                                new Dictionary<string, string?> { ["ConnectionStrings:Database"] = "Data Source=:memory:" })
                            .Build();

        return new ServiceCollection().AddLogging()
                                      .AddDropOptions(configuration)
                                      .AddDatabase(configuration)
                                      .AddTelegram()
                                      .AddDrop()
                                      .AddSingleton(Substitute.For<ITelegramBotClient>());
    }
}
