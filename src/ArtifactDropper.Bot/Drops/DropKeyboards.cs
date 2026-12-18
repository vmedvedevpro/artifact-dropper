using ArtifactDropper.Bot.Configuration;

using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace ArtifactDropper.Bot.Drops;

/// <summary>The buttons of the bot: the picker of an admin, the card of a drop, the welcome and the bonus.</summary>
internal static class DropKeyboards
{
    /// <summary>The id of the picker of channels, read back off the channel Telegram shares.</summary>
    public const int AddChannelRequestId = 1;

    /// <summary>
    /// The right the bot asks for in a channel, and the one the admin must hold to give it: inviting people. A private
    /// channel has no address, so its button leads by an invite link the bot makes, and an admin is what Telegram tells
    /// who is subscribed.
    /// </summary>
    private static readonly ChatAdministratorRights InviteRights = new() { CanInviteUsers = true };

    /// <summary>Takes away a keyboard left on the screen, such as the picker once a channel is picked.</summary>
    public static readonly ReplyKeyboardRemove Remove = new();

    /// <summary>
    /// The button that opens Telegram's own picker of channels: it lists only the channels the person administers and
    /// makes the bot an administrator of the one picked. The keyboard hides itself after the press.
    /// </summary>
    public static ReplyKeyboardMarkup ChannelPicker(DropOptions options) =>
        new(
        KeyboardButton.WithRequestChat(
            options.PickChannelButtonText,
            new KeyboardButtonRequestChat(AddChannelRequestId, true)
            {
                UserAdministratorRights = InviteRights, BotAdministratorRights = InviteRights, RequestTitle = true, RequestUsername = true
            })) { ResizeKeyboard = true, OneTimeKeyboard = true };

    public static InlineKeyboardMarkup Card(DropOptions options, Drop drop) =>
        new(InlineKeyboardButton.WithCallbackData(options.DeleteButtonText, DropCallback.DataOf(DropAction.Delete, drop.Code)));

    /// <summary>The button of the channel, and the check under it.</summary>
    public static InlineKeyboardMarkup Welcome(DropOptions options, Drop drop) =>
        new(
        [
            [InlineKeyboardButton.WithUrl(options.ChannelButtonText, drop.JoinUrl)],
            [InlineKeyboardButton.WithCallbackData(options.CheckButtonText, DropCallback.DataOf(DropAction.Check, drop.Code))]
        ]);

    public static InlineKeyboardMarkup Bonus(DropOptions options, Drop drop) =>
        new(InlineKeyboardButton.WithUrl(options.BonusButtonText, drop.BonusUrl));
}
