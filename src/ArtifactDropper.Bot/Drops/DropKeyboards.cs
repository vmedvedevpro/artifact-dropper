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

    /// <summary>The page of the drop, when the bot has an address to open it at, and the button that deletes the drop.</summary>
    public static InlineKeyboardMarkup Card(DropOptions options, FormOptions formOptions, Drop drop)
    {
        var delete = InlineKeyboardButton.WithCallbackData(options.DeleteButtonText, DropCallback.DataOf(DropAction.Delete, drop.Code));

        return formOptions.UrlOf(drop.Code) is { } url
                   ? new InlineKeyboardMarkup(InlineKeyboardButton.WithWebApp(formOptions.EditButtonText, new WebAppInfo(url)), delete)
                   : new InlineKeyboardMarkup(delete);
    }

    /// <summary>The button of the channel, and the check under it.</summary>
    public static InlineKeyboardMarkup Welcome(DropOptions options, Drop drop) =>
        new(
        [
            [InlineKeyboardButton.WithUrl(drop.TextOf(DropTextKind.ChannelButton, options), drop.JoinUrl)],
            [
                InlineKeyboardButton.WithCallbackData(
                    drop.TextOf(DropTextKind.CheckButton, options),
                    DropCallback.DataOf(DropAction.Check, drop.Code))
            ]
        ]);

    public static InlineKeyboardMarkup Bonus(DropOptions options, Drop drop) =>
        new(InlineKeyboardButton.WithUrl(drop.TextOf(DropTextKind.BonusButton, options), drop.BonusUrl));
}
