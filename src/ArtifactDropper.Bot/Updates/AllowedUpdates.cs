using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Updates;

/// <summary>
/// The update types the bot subscribes to: the messages of its private chat and the presses of its buttons. A type nobody
/// handles is traffic for nothing, and once the list is set explicitly a type missing from it simply never arrives.
/// </summary>
internal static class AllowedUpdates
{
    public static readonly UpdateType[] Types = [UpdateType.Message, UpdateType.CallbackQuery];
}
