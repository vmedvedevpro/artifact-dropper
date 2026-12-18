using ArtifactDropper.Bot.Drop;
using ArtifactDropper.Bot.Tests.TestHelpers;

using Microsoft.Extensions.Logging.Abstractions;

using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Tests.Drop;

/// <summary>
/// Telegram tells only an administrator of a channel who is in it, so a bot without the role would fail every check and
/// tell every person who came for the bonus that something broke. The start is where that is caught.
/// </summary>
public class ChannelAdminGuardTests
{
    private const long BotId = 777;

    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

    public ChannelAdminGuardTests() =>
        _botClient.SendRequest(Arg.Any<GetMeRequest>(), Arg.Any<CancellationToken>())
                  .Returns(new BotFullInfo { Id = BotId, FirstName = "Bot", Username = "drop_bot", IsBot = true });

    [Fact]
    public async Task StartAsync_WhenTheBotIsAnOrdinaryMember_ShouldRefuseTheStartNamingTheChannel()
    {
        _botClient.Member(TestOptions.Channel, BotId, new ChatMemberMember());

        var act = async () => await Sut().StartAsync(CancellationToken.None);

        (await act.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Contain(TestOptions.Channel);
    }

    [Fact]
    public async Task StartAsync_WhenTelegramDoesNotShowTheChannel_ShouldRefuseTheStartNamingTheChannel()
    {
        _botClient.SendRequest(Arg.Any<GetChatMemberRequest>(), Arg.Any<CancellationToken>())
                  .Returns<ChatMember>(_ => throw new ApiRequestException("Bad Request: chat not found", 400));

        var act = async () => await Sut().StartAsync(CancellationToken.None);

        (await act.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Contain(TestOptions.Channel);
    }

    [Fact]
    public async Task StartAsync_WhenTheBotIsAnAdministrator_ShouldLetTheStartGoOn()
    {
        _botClient.Member(TestOptions.Channel, BotId, new ChatMemberAdministrator());

        var act = async () => await Sut().StartAsync(CancellationToken.None);

        await act.Should().NotThrowAsync();
    }

    private ChannelAdminGuard Sut() =>
        new(_botClient, TestOptions.Of(TestOptions.Drop()), NullLogger<ChannelAdminGuard>.Instance);
}
