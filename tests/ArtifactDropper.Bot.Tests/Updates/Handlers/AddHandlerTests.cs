using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Tests.TestHelpers;
using ArtifactDropper.Bot.Updates.Handlers;

using Telegram.Bot;
using Telegram.Bot.Requests;
using Telegram.Bot.Types.ReplyMarkups;

namespace ArtifactDropper.Bot.Tests.Updates.Handlers;

public class AddHandlerTests
{
    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

    private readonly PendingChannels _pendingChannels = new();

    /// <summary>
    /// The picker is the whole of adding a drop: it must list the channels of the admin, not their groups, and make the
    /// bot an admin of the one picked, or the bot could never ask Telegram who is subscribed.
    /// </summary>
    [Fact]
    public async Task Handle_ShouldOfferThePickerOfChannelsThatMakesTheBotAnAdmin()
    {
        await Sut().HandleAsync(TestUpdates.Text("/add"), CancellationToken.None);

        var menu = _botClient.Requests<SendMessageRequest>().Should().ContainSingle().Subject.ReplyMarkup.Should()
                             .BeOfType<ReplyKeyboardMarkup>().Subject;
        var picker = menu.Keyboard.SelectMany(row => row).Should().ContainSingle().Subject.RequestChat!;
        picker.ChatIsChannel.Should().BeTrue();
        picker.BotAdministratorRights!.CanInviteUsers.Should().BeTrue();
        picker.UserAdministratorRights!.CanInviteUsers.Should().BeTrue();
        menu.OneTimeKeyboard.Should().BeTrue();
    }

    private AddHandler Sut() => new(_botClient, _pendingChannels, TestOptions.Of(TestOptions.Texts()));
}
