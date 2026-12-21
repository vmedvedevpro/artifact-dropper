using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Persistence;

using Microsoft.Extensions.Options;

using Telegram.Bot.Exceptions;

namespace ArtifactDropper.Bot.Form;

/// <summary>The page of a drop, for those who may change it (<see cref="ManagedDrops"/>).</summary>
internal sealed class DropForm(
    FormVisitors visitors,
    ManagedDrops managedDrops,
    SubscriberMessages subscriberMessages,
    DatabaseContext database,
    IOptions<DropOptions> dropOptions,
    IOptions<FormOptions> formOptions)
{
    public async Task<IResult> ReadAsync(string? authorization, string code, CancellationToken cancellationToken)
    {
        if (visitors.IdOf(authorization) is not { } userId)
            return Refuse(StatusCodes.Status401Unauthorized, formOptions.Value.NotSignedText);

        var (drop, refusal) = await managedDrops.FindToEditAsync(code, userId, cancellationToken);

        return drop is null ? Refuse(StatusCodes.Status403Forbidden, refusal) : TypedResults.Ok(ViewOf(drop));
    }

    /// <summary>
    /// The admin is sent both messages the way a subscriber gets them, and the drop is saved only after that: a text
    /// Telegram refuses fails in front of the admin and never reaches a subscriber.
    /// </summary>
    public async Task<IResult> SaveAsync(string? authorization, string code, DropFormInput input, CancellationToken cancellationToken)
    {
        if (visitors.IdOf(authorization) is not { } userId)
            return Refuse(StatusCodes.Status401Unauthorized, formOptions.Value.NotSignedText);

        var (drop, refusal) = await managedDrops.FindToEditAsync(code, userId, cancellationToken);

        if (drop is null)
            return Refuse(StatusCodes.Status403Forbidden, refusal);

        var bonusUrl = input.BonusUrl?.Trim();

        if (!WebLink.IsValid(bonusUrl))
            return Refuse(StatusCodes.Status400BadRequest, dropOptions.Value.InvalidBonusUrlText);

        // The field of the page takes no more than this, and no message shows the pop-up to Telegram beforehand.
        if (input.Texts?.GetValueOrDefault(DropTextKind.NotSubscribed)?.Length > DropOptions.AlertMaxLength)
            return TypedResults.BadRequest();

        drop.BonusUrl = bonusUrl!;

        foreach (var kind in Enum.GetValues<DropTextKind>())
        {
            var text = input.Texts?.GetValueOrDefault(kind)?.Trim();

            drop.Reword(kind, string.IsNullOrEmpty(text) || text == dropOptions.Value.DefaultOf(kind) ? null : text);
        }

        try
        {
            await subscriberMessages.SendWelcomeAsync(userId, drop, cancellationToken);
            await subscriberMessages.SendBonusAsync(userId, drop, cancellationToken);
        }
        catch (ApiRequestException e)
        {
            return Refuse(StatusCodes.Status400BadRequest, formOptions.Value.RefusedText.Replace("{reason}", e.Message));
        }

        await database.SaveChangesAsync(cancellationToken);

        return TypedResults.NoContent();
    }

    private DropFormView ViewOf(Drop drop) =>
        new(
            drop.ChannelTitle,
            drop.ChannelUsername,
            drop.BonusUrl,
            Enum.GetValues<DropTextKind>()
                .ToDictionary(
                    kind => kind,
                    kind => new DropFormText(drop.TextOf(kind, dropOptions.Value), dropOptions.Value.DefaultOf(kind))),
            DropOptions.AlertMaxLength,
            formOptions.Value,
            dropOptions.Value.FailureText);

    private static IResult Refuse(int status, string message) => TypedResults.Json(new DropFormRefusal(message), statusCode: status);
}
