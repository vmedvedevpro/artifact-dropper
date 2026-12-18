using ArtifactDropper.Bot.Drop;

using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Updates;

internal static class UpdateRouting
{
    extension(Update update)
    {
        /// <summary>
        /// The route of the update, or null when no handler takes it: any other text, a <c>/start</c> sent in a group the
        /// bot was added to, a press whose data is not the check.
        /// </summary>
        public UpdateRoute? Route =>
            update switch
            {
                { Message: { Chat.Type: ChatType.Private, From: not null, Text: var text } } when StartCommand.TryParse(text, out _) =>
                    UpdateRoute.Start,
                { CallbackQuery.Data: DropKeyboards.CheckData } => UpdateRoute.CheckPress,
                _ => null
            };
    }
}
