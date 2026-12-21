using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Form;
using ArtifactDropper.Bot.Persistence;
using ArtifactDropper.Bot.Tests.TestHelpers;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

using NSubstitute.ExceptionExtensions;

using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Tests.Form;

/// <summary>The page is open to the whole internet, so it is asked over HTTP, with the signature Telegram makes.</summary>
public sealed class FormEndpointsTests : IAsyncDisposable
{
    private const string BotToken = "9000:token-of-the-bot";

    private const string NewBonusUrl = "https://example.com/new";

    private static readonly DateTimeOffset Now = new(2026, 12, 21, 10, 0, 0, TimeSpan.Zero);

    private readonly ITelegramBotClient _botClient = Substitute.For<ITelegramBotClient>();

    private readonly TestDatabase _database = new();

    private readonly DropOptions _options = TestOptions.Texts();

    private readonly WebApplication _app;

    public FormEndpointsTests()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddDbContext<DatabaseContext>(_database.Configure)
               .AddSingleton(_botClient)
               .AddSingleton<TimeProvider>(new FakeTimeProvider(Now))
               .AddSingleton(TestOptions.Of(_options))
               .AddSingleton(TestOptions.Form())
               .AddSingleton(Options.Create(new TelegramOptions { BotToken = BotToken }))
               .AddDrops()
               .AddForm();

        _app = builder.Build();
        _app.MapForm();
    }

    public static TheoryData<string?> Unsigned =>
    [
        null,
        "tma nonsense&hash=nonsense",
        Signature(TestUpdates.UserId, Now, "9000:token-of-another-bot"),
        Signature(TestUpdates.UserId, Now.AddDays(-1))
    ];

    /// <summary>Anybody may claim to be the admin: only the signature of Telegram, and a fresh one, tells who it is.</summary>
    [Theory]
    [MemberData(nameof(Unsigned))]
    public async Task Read_WithoutAFreshSignatureOfTelegram_ShouldBeRefused(string? authorization)
    {
        var drop = await _database.AddAsync(TestDrops.Of(addedBy: TestUpdates.UserId));

        var response = await SendAsync(HttpMethod.Get, drop.Code, authorization);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    /// <summary>
    /// The words go out to the subscribers of a channel: nobody but its admins may see and put them there, and that is
    /// asked of Telegram even about the one who added the drop, who may have been an admin once.
    /// </summary>
    [Fact]
    public async Task ReadAndSave_WhenTheAuthorIsNoLongerAnAdminOfTheChannel_ShouldBeRefused()
    {
        var drop = await _database.AddAsync(TestDrops.Of(addedBy: TestUpdates.UserId));
        _botClient.Member(drop.ChannelId, TestUpdates.UserId, new ChatMemberMember());

        var read = await SendAsync(HttpMethod.Get, drop.Code, Signature(TestUpdates.UserId, Now));
        var saved = await SaveAsync(drop, NewBonusUrl);

        read.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        saved.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await _database.DropsAsync()).Single().BonusUrl.Should().Be(drop.BonusUrl);
    }

    /// <summary>The script of the page reads these names, and no compiler would notice one renamed.</summary>
    [Fact]
    public async Task Read_ShouldHandThePageItsFieldsUnderTheNamesItReads()
    {
        var drop = TestDrops.Of();
        drop.Reword(DropTextKind.Welcome, "Заходи");
        await AddAsAdminAsync(drop);

        var response = await SendAsync(HttpMethod.Get, drop.Code, Signature(TestUpdates.UserId, Now));

        var view = await response.Content.ReadFromJsonAsync<JsonElement>();
        view.GetProperty("channelTitle").GetString().Should().Be(drop.ChannelTitle);
        view.GetProperty("channelUsername").GetString().Should().Be(drop.ChannelUsername);
        view.GetProperty("bonusUrl").GetString().Should().Be(drop.BonusUrl);
        view.GetProperty("texts").GetProperty("Welcome").GetProperty("value").GetString().Should().Be("Заходи");
        view.GetProperty("texts").GetProperty("Welcome").GetProperty("default").GetString().Should().Be(_options.WelcomeText);
        view.GetProperty("alertMaxLength").GetInt32().Should().Be(DropOptions.AlertMaxLength);
        view.GetProperty("failureText").GetString().Should().Be(_options.FailureText);
        view.GetProperty("captions").TryGetProperty("saveCaption", out _).Should().BeTrue();
    }

    [Fact]
    public async Task Save_ShouldShowBothMessagesAndKeepOnlyTheTextsThatDifferFromTheSettings()
    {
        var drop = TestDrops.Of();
        drop.Reword(DropTextKind.Bonus, "Лови гайд");
        await AddAsAdminAsync(drop);

        var response = await SaveAsync(
                           drop,
                           NewBonusUrl,
                           (DropTextKind.Welcome, "<b>Заходи</b> в {channel}\n"),
                           (DropTextKind.CheckButton, _options.CheckButtonText),
                           (DropTextKind.Bonus, " "));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        _botClient.Requests<SendMessageRequest>().Select(m => m.Text).Should()
                  .Equal("<b>Заходи</b> в Менеджерский нерв", _options.BonusText);
        var saved = (await _database.DropsAsync()).Single();
        saved.BonusUrl.Should().Be(NewBonusUrl);
        saved.Texts.Should().ContainSingle()
             .Which.Should().BeEquivalentTo(new { Kind = DropTextKind.Welcome, Value = "<b>Заходи</b> в {channel}" });
    }

    /// <summary>A text Telegram refuses would otherwise take the bonus away from every subscriber of the drop.</summary>
    [Fact]
    public async Task Save_WhenTelegramRefusesTheMessage_ShouldSayWhyAndKeepTheDropAsItWas()
    {
        var drop = await AddAsAdminAsync(TestDrops.Of());
        _botClient.SendRequest(Arg.Any<SendMessageRequest>(), Arg.Any<CancellationToken>())
                  .ThrowsAsync(new ApiRequestException("Bad Request: can't parse entities", 400));

        var response = await SaveAsync(drop, NewBonusUrl, (DropTextKind.Welcome, "<b>Заходи"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadFromJsonAsync<DropFormRefusal>())!.Message.Should().Be("Отказ: Bad Request: can't parse entities");
        (await _database.DropsAsync()).Single().Should().BeEquivalentTo(drop);
    }

    /// <summary>What Telegram would refuse only in front of a subscriber, so the bot refuses it by itself.</summary>
    [Theory]
    [InlineData("не ссылка", 1)]
    [InlineData(NewBonusUrl, DropOptions.AlertMaxLength + 1)]
    public async Task Save_WhenTheLinkOrThePopUpIsWrong_ShouldSendAndSaveNothing(string bonusUrl, int popUpLength)
    {
        var drop = await AddAsAdminAsync(TestDrops.Of());

        var response = await SaveAsync(drop, bonusUrl, (DropTextKind.NotSubscribed, new string('а', popUpLength)));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        _botClient.Sent().Should().BeEmpty();
        (await _database.DropsAsync()).Single().Should().BeEquivalentTo(drop);
    }

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    /// <summary>A drop of a channel the user is an admin of, added by another one.</summary>
    private Task<Drop> AddAsAdminAsync(Drop drop)
    {
        _botClient.Member(drop.ChannelId, TestUpdates.UserId, new ChatMemberAdministrator());

        return _database.AddAsync(drop);
    }

    private Task<HttpResponseMessage> SaveAsync(Drop drop, string bonusUrl, params (DropTextKind Kind, string Text)[] texts) =>
        SendAsync(
            HttpMethod.Put,
            drop.Code,
            Signature(TestUpdates.UserId, Now),
            new DropFormInput(bonusUrl, texts.ToDictionary(t => t.Kind, string? (t) => t.Text)));

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string code, string? authorization, DropFormInput? input = null)
    {
        await _app.StartAsync();

        using var request = new HttpRequestMessage(method, $"/api/drops/{code}");
        request.Content = input is null ? null : JsonContent.Create(input);
        request.Headers.TryAddWithoutValidation("Authorization", authorization);

        return await _app.GetTestClient().SendAsync(request);
    }

    /// <summary>
    /// The header of the page, signed the way
    /// <see href="https://core.telegram.org/bots/webapps#validating-data-received-via-the-mini-app">Telegram</see> does it.
    /// </summary>
    private static string Signature(long userId, DateTimeOffset signedAt, string botToken = BotToken)
    {
        var user = $$"""{"id":{{userId}},"first_name":"Анна"}""";
        var time = signedAt.ToUnixTimeSeconds();
        var key = HMACSHA256.HashData("WebAppData"u8, Encoding.UTF8.GetBytes(botToken));
        var hash = HMACSHA256.HashData(key, Encoding.UTF8.GetBytes($"auth_date={time}\nuser={user}"));

        return $"tma auth_date={time}&user={Uri.EscapeDataString(user)}&hash={Convert.ToHexStringLower(hash)}";
    }
}
