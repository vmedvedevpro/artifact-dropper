using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Updates;

/// <summary>
/// The update types the bot subscribes to: the <c>/start</c> a person sends and the press of the check. A type nobody
/// handles is traffic for nothing, and once the list is set explicitly a type missing from it simply never arrives.
/// </summary>
internal static class AllowedUpdates
{
    public static readonly UpdateType[] Types = [UpdateType.Message, UpdateType.CallbackQuery];
}
