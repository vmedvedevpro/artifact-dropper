using ArtifactDropper.Bot.Configuration;

using Microsoft.Extensions.Options;

namespace ArtifactDropper.Bot.Tests.TestHelpers;

/// <summary>A drop as a deployment sets it: one public channel by its username, and a bonus behind a link.</summary>
internal static class TestOptions
{
    public const string Channel = "@channel";

    public const string BonusUrl = "https://example.com/bonus";

    public static DropOptions Drop(params string[] channels) =>
        new()
        {
            Channels = (channels.Length == 0 ? [Channel] : channels)
                       .Select(c => new ChannelOptions { ChatId = c, ButtonText = $"Подписаться на {c}" })
                       .ToList(),
            WelcomeText = "Подпишись на канал",
            CheckButtonText = "Я подписался",
            NotSubscribedText = "Не вижу подписки",
            BonusText = "Держи бонус",
            BonusButtonText = "Забрать",
            BonusUrl = BonusUrl,
            FailureText = "Что-то пошло не так"
        };

    public static IOptions<DropOptions> Of(DropOptions options) => Options.Create(options);
}
