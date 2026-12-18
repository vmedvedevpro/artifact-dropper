using ArtifactDropper.Bot.Configuration;

using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Updates;

/// <summary>The commands an admin works with, and the menu of the chat that lists them.</summary>
internal static class Commands
{
    public const string Add = "/add";

    public const string List = "/list";

    /// <summary>The menu Telegram shows next to the field of a message, with the captions of the settings.</summary>
    public static BotCommand[] Menu(DropOptions options) =>
    [
        new() { Command = Add[1..], Description = options.AddCommandDescription },
        new() { Command = List[1..], Description = options.ListCommandDescription }
    ];
}
