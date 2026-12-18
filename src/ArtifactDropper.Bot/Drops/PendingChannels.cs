using System.Collections.Concurrent;

namespace ArtifactDropper.Bot.Drops;

/// <summary>A channel an admin picked, waiting for the link of its bonus.</summary>
internal sealed record PickedChannel(long Id, string Title, string? Username);

/// <summary>
/// The channel each admin picked and has not yet sent the bonus for, between the two steps of adding a drop. It is
/// kept in memory: a restart in between costs the admin one more press of the button, and nothing else.
/// </summary>
internal sealed class PendingChannels
{
    private readonly ConcurrentDictionary<long, PickedChannel> _channels = new();

    public void Remember(long userId, PickedChannel channel) => _channels[userId] = channel;

    public bool TryGet(long userId, out PickedChannel channel) => _channels.TryGetValue(userId, out channel!);

    public void Forget(long userId) => _channels.TryRemove(userId, out _);
}
