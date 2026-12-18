namespace ArtifactDropper.Bot.Updates;

/// <summary>
/// What an update is to the bot, and so which handler takes it. Each route has exactly one handler, registered under it
/// as a keyed <see cref="IUpdateRouteHandler"/>; the route of an update is read by <see cref="UpdateRouting"/>.
/// </summary>
internal enum UpdateRoute
{
    /// <summary>A person opened the bot: <c>/start</c> in the private chat, with the source of the link if it had one.</summary>
    Start,

    /// <summary>A press on «I subscribed» under the welcome.</summary>
    CheckPress
}
