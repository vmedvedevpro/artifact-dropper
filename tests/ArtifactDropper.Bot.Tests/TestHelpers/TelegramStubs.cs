using Telegram.Bot;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Tests.TestHelpers;

/// <summary>What Telegram answers a substitute client with, and what the client was asked, in the order it was asked.</summary>
internal static class TelegramStubs
{
    extension(ITelegramBotClient botClient)
    {
        /// <summary>Telegram answers the question about the user in the channel with this member.</summary>
        public void Member(string channel, long userId, ChatMember member) =>
            botClient.SendRequest(
                         Arg.Is<GetChatMemberRequest>(r => r.ChatId.ToString() == channel && r.UserId == userId),
                         Arg.Any<CancellationToken>())
                     .Returns(member);

        /// <summary>The requests of the type the client was asked to send, in order.</summary>
        public IReadOnlyList<TRequest> Requests<TRequest>() =>
            botClient.ReceivedCalls().Select(call => call.GetArguments()[0]).OfType<TRequest>().ToList();

        /// <summary>The types of every request but the questions about members, in the order they were sent.</summary>
        public IReadOnlyList<Type> Sent() =>
            botClient.ReceivedCalls()
                     .Select(call => call.GetArguments()[0]!.GetType())
                     .Where(type => type != typeof(GetChatMemberRequest))
                     .ToList();
    }
}
