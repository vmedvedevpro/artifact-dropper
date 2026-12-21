using System.Security;
using System.Text.Json;

using ArtifactDropper.Bot.Configuration;

using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Form;

/// <summary>
/// Who opened the page. There is no login: Telegram hands the page the user and signs it with the token of the bot, the
/// page sends that along as <c>Authorization: tma &lt;initData&gt;</c>, and only the signature is believed.
/// </summary>
internal sealed class FormVisitors(IOptions<TelegramOptions> options, TimeProvider timeProvider)
{
    private const string Scheme = "tma ";

    /// <summary>A signature is a key to the drops of its user, so one that leaked must not open them for ever.</summary>
    private static readonly TimeSpan Lifetime = TimeSpan.FromDays(1);

    /// <summary>The id of the user, or null when the signature is missing, wrong or too old.</summary>
    public long? IdOf(string? authorization)
    {
        if (authorization?.StartsWith(Scheme, StringComparison.Ordinal) is not true)
            return null;

        try
        {
            var fields = AuthHelpers.ParseValidateData(authorization[Scheme.Length..], options.Value.BotToken);
            var signedAt = DateTimeOffset.FromUnixTimeSeconds(long.Parse(fields["auth_date"]));

            return timeProvider.GetUtcNow() - signedAt < Lifetime
                       ? JsonSerializer.Deserialize<User>(fields["user"], JsonBotAPI.Options)!.Id
                       : null;
        }
        catch (Exception e) when (e is SecurityException or FormatException or ArgumentException)
        {
            return null;
        }
    }
}
