namespace ArtifactDropper.Bot.Updates;

/// <summary>
/// What an update is to the bot, and so which handler takes it. Each route has exactly one handler, registered under it
/// as a keyed <see cref="IUpdateRouteHandler"/>; the route of an update is read by <see cref="UpdateRouting"/>.
/// </summary>
internal enum UpdateRoute
{
    /// <summary>A subscriber opened the link of a drop: <c>/start &lt;code&gt;</c>.</summary>
    Start,

    /// <summary>A plain <c>/start</c>: what the bot does, and the commands of an admin.</summary>
    Intro,

    /// <summary><c>/add</c>: the button that opens the picker of channels.</summary>
    Add,

    /// <summary>An admin picked a channel in the picker of the button.</summary>
    ChannelShared,

    /// <summary><c>/list</c>: the drops the admin added.</summary>
    List,

    /// <summary>Any other text: the link of the bonus after a picked channel, or a message the intro answers.</summary>
    Text,

    /// <summary>A press on «I subscribed» under the welcome of a drop.</summary>
    CheckPress,

    /// <summary>A press on «Delete» under the card of a drop.</summary>
    DeletePress
}
