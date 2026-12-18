using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Updates;

/// <summary>
/// The handler of one <see cref="UpdateRoute"/>, registered under it as a keyed service and resolved in the scope
/// <see cref="DropUpdateHandler"/> opens for the update. It is handed only updates of its own route, so the part of the
/// update the route is about is there to take. Whatever it throws goes to the boundary of the router.
/// </summary>
internal interface IUpdateRouteHandler
{
    Task HandleAsync(Update update, CancellationToken cancellationToken);
}
