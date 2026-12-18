using ArtifactDropper.Bot.Configuration;

namespace ArtifactDropper.Bot.Tests.Configuration;

/// <summary>
/// What a deployment may write for a channel. A chat id Telegram.Bot cannot parse would throw on the first check, and a
/// button without an address would not be sent at all — both are refused at the start instead.
/// </summary>
public class ChannelOptionsTests
{
    [Theory]
    [InlineData("@channel", true)]
    [InlineData("-1002250385376", true)]
    [InlineData("@", false)]
    [InlineData("channel", false)]
    [InlineData("", false)]
    public void HasChatId_ShouldTakeOnlyAUsernameOrANumber(string chatId, bool valid) =>
        new ChannelOptions { ChatId = chatId }.HasChatId.Should().Be(valid);

    [Theory]
    [InlineData("@channel", "", true)]
    [InlineData("-1002250385376", "", false)]
    [InlineData("-1002250385376", "https://t.me/+RncVyKM8hiphMTIy", true)]
    [InlineData("@channel", "t.me/channel", false)]
    [InlineData("@channel", "tg://resolve?domain=channel", false)]
    public void HasLink_ShouldNeedAnAbsoluteWebLinkUnlessTheChannelIsPublic(string chatId, string url, bool valid) =>
        new ChannelOptions { ChatId = chatId, Url = url }.HasLink.Should().Be(valid);

    [Theory]
    [InlineData("@channel", "", "https://t.me/channel")]
    [InlineData("@channel", "https://t.me/+RncVyKM8hiphMTIy", "https://t.me/+RncVyKM8hiphMTIy")]
    public void Link_ShouldPreferTheUrlAndFallBackToTheAddressOfThePublicChannel(string chatId, string url, string link) =>
        new ChannelOptions { ChatId = chatId, Url = url }.Link.Should().Be(link);
}
