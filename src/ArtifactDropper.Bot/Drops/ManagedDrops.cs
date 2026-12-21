using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ArtifactDropper.Bot.Drops;

/// <summary>The drop somebody wants to change, given only to those who may, or the text of the refusal.</summary>
internal sealed class ManagedDrops(DatabaseContext database, ChannelAdmins channelAdmins, IOptions<DropOptions> options)
{
    /// <summary>
    /// For an admin of the channel as Telegram sees it now. Having added the drop is not enough: what is edited goes out
    /// to the subscribers of a channel its author may no longer run.
    /// </summary>
    public Task<(Drop? Drop, string Refusal)> FindToEditAsync(string code, long userId, CancellationToken cancellationToken) =>
        FindAsync(code, userId, false, cancellationToken);

    /// <summary>
    /// For an admin of the channel, and for the one who added the drop without a question to Telegram: they may take it
    /// down even after the bot was removed from the channel.
    /// </summary>
    public Task<(Drop? Drop, string Refusal)> FindToDeleteAsync(string code, long userId, CancellationToken cancellationToken) =>
        FindAsync(code, userId, true, cancellationToken);

    private async Task<(Drop? Drop, string Refusal)> FindAsync(
        string code,
        long userId,
        bool authorMay,
        CancellationToken cancellationToken)
    {
        if (await database.Drops.FirstOrDefaultAsync(d => d.Code == code, cancellationToken) is not { } drop)
            return (null, options.Value.UnknownDropText);

        return (authorMay && drop.AddedBy == userId) || await channelAdmins.IsAdminAsync(drop.ChannelId, userId, cancellationToken)
                   ? (drop, string.Empty)
                   : (null, options.Value.NotChannelAdminText);
    }
}
