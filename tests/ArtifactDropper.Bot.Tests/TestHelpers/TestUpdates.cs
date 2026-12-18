using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ArtifactDropper.Bot.Tests.TestHelpers;

/// <summary>The updates Telegram hands the bot, built the way they arrive.</summary>
internal static class TestUpdates
{
    public const long UserId = 1001;

    public const string CallbackId = "4382742";

    /// <summary>A text from the user, in the private chat with the bot unless another chat is named.</summary>
    public static Update Text(string text, string? username = "reader", ChatType chatType = ChatType.Private) =>
        new()
        {
            Id = 1,
            Message = new Message
                      {
                          Id = 10,
                          Chat = new Chat { Id = chatType == ChatType.Private ? UserId : -1002000, Type = chatType },
                          From = User(username),
                          Text = text
                      }
        };

    /// <summary>A press under a message of the bot in the private chat.</summary>
    public static Update Press(string data, string? username = "reader") =>
        new()
        {
            Id = 2,
            CallbackQuery = new CallbackQuery
                            {
                                Id = CallbackId,
                                From = User(username),
                                ChatInstance = "chat-instance",
                                Data = data,
                                Message = new Message
                                          {
                                              Id = 20, Chat = new Chat { Id = UserId, Type = ChatType.Private }
                                          }
                            }
        };

    private static User User(string? username) => new() { Id = UserId, FirstName = "Анна", Username = username };
}
