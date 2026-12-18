using Telegram.Bot;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Tests.TestHelpers;

/// <summary>What Telegram answers a substitute client with, and what the client was asked, in the order it was asked.</summary>
internal static class TelegramStubs
{
    public const long BotId = 9000;

    public const string BotUsername = "drop_bot";

    extension(ITelegramBotClient botClient)
    {
        /// <summary>The bot behind the token: its id, and the username its links are built from.</summary>
        public void Bot()
        {
            botClient.BotId.Returns(BotId);
            botClient.SendRequest(Arg.Any<GetMeRequest>(), Arg.Any<CancellationToken>())
                     .Returns(new BotFullInfo { Id = BotId, IsBot = true, FirstName = "Drop", Username = BotUsername });
        }

        /// <summary>Telegram answers the question about the user in the channel with this member.</summary>
        public void Member(long channelId, long userId, ChatMember member) =>
            botClient.SendRequest(
                         Arg.Is<GetChatMemberRequest>(r => r.ChatId.Identifier == channelId && r.UserId == userId),
                         Arg.Any<CancellationToken>())
                     .Returns(member);

        /// <summary>Telegram makes this invite link for the channel.</summary>
        public void InviteLink(long channelId, string link) =>
            botClient.SendRequest(Arg.Is<CreateChatInviteLinkRequest>(r => r.ChatId.Identifier == channelId), Arg.Any<CancellationToken>())
                     .Returns(
                         new ChatInviteLink { InviteLink = link, Creator = new User { Id = BotId, IsBot = true, FirstName = "Drop" } });

        /// <summary>The requests of the type the client was asked to send, in order.</summary>
        public IReadOnlyList<TRequest> Requests<TRequest>() =>
            botClient.Requests().OfType<TRequest>().ToList();

        /// <summary>The types of every request but the questions, in the order they were sent.</summary>
        public IReadOnlyList<Type> Sent() =>
            botClient.Requests()
                     .Select(request => request.GetType())
                     .Where(type => type != typeof(GetChatMemberRequest) && type != typeof(GetMeRequest))
                     .ToList();

        /// <summary>Every request sent, leaving out the reads of the client's own properties such as its bot id.</summary>
        private IEnumerable<object> Requests() =>
            botClient.ReceivedCalls().Select(call => call.GetArguments()).Where(arguments => arguments.Length > 0)
                     .Select(arguments => arguments[0]!);
    }
}
