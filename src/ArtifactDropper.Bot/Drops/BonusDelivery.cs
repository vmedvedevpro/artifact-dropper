using ArtifactDropper.Bot.Leads;
using ArtifactDropper.Bot.Persistence;

namespace ArtifactDropper.Bot.Drops;

/// <summary>
/// The bonus of a drop, sent to the private chat of the lead. It is sent every time it is asked for — a person who
/// lost the message gets it again — and the time of the first one is what the lead keeps.
/// </summary>
internal sealed class BonusDelivery(
    SubscriberMessages subscriberMessages,
    DatabaseContext database,
    TimeProvider timeProvider)
{
    public async Task SendAsync(Lead lead, Drop drop, CancellationToken cancellationToken)
    {
        await subscriberMessages.SendBonusAsync(lead.UserId, drop, cancellationToken);

        lead.BonusReceivedAt ??= timeProvider.GetUtcNow();

        await database.SaveChangesAsync(cancellationToken);
    }
}
