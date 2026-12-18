using ArtifactDropper.Bot.Drops;

using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Updates;

internal static class UpdateRouting
{
    extension(Update update)
    {
        /// <summary>
        /// The route of the update, or null when no handler takes it: anything sent in a group or a channel the bot is
        /// in, a message without text, a press whose data names no drop.
        /// </summary>
        public UpdateRoute? Route =>
            update switch
            {
                { Message: { Chat.Type: ChatType.Private, From: not null } message } => RouteOf(message),
                { CallbackQuery.Data: var data } when DropCallback.TryParse(data, out var action, out _) =>
                    action == DropAction.Check ? UpdateRoute.CheckPress : UpdateRoute.DeletePress,
                _ => null
            };
    }

    private static UpdateRoute? RouteOf(Message message) =>
        message switch
        {
            { ChatShared.RequestId: DropKeyboards.AddChannelRequestId } => UpdateRoute.ChannelShared,
            { Text: var text } when StartCommand.TryParse(text, out var code) => code is null ? UpdateRoute.Intro : UpdateRoute.Start,
            { Text: Commands.Add } => UpdateRoute.Add,
            { Text: Commands.List } => UpdateRoute.List,
            { Text: not null } => UpdateRoute.Text,
            _ => null
        };
}
