using ArtifactDropper.Bot.Configuration;

using Telegram.Bot.Types.ReplyMarkups;

namespace ArtifactDropper.Bot.Drop;

/// <summary>The buttons under the welcome and under the bonus.</summary>
internal static class DropKeyboards
{
    /// <summary>The data of the button that checks the subscription, read back by the routing of a press.</summary>
    public const string CheckData = "check";

    /// <summary>A button per channel, one under another, and the check under them all.</summary>
    public static InlineKeyboardMarkup Welcome(DropOptions options) =>
        new(
            options.Channels
                   .Select(channel => new[] { InlineKeyboardButton.WithUrl(channel.ButtonText, channel.Link) })
                   .Append([InlineKeyboardButton.WithCallbackData(options.CheckButtonText, CheckData)]));

    public static InlineKeyboardMarkup Bonus(DropOptions options) =>
        new(InlineKeyboardButton.WithUrl(options.BonusButtonText, options.BonusUrl));
}
