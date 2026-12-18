namespace ArtifactDropper.Bot.Drops;

/// <summary>What a press under a message of the bot asks for.</summary>
internal enum DropAction
{
    /// <summary>A subscriber checks the subscription to the channel of the drop.</summary>
    Check,

    /// <summary>An admin deletes the drop.</summary>
    Delete
}

/// <summary>
/// The data of a button that acts on a drop: the action and the code, <c>check:&lt;code&gt;</c>. Built and read here
/// only, so the routing of a press and the keyboards cannot drift apart.
/// </summary>
internal static class DropCallback
{
    private const char Separator = ':';

    private const string CheckPrefix = "check";

    private const string DeletePrefix = "delete";

    public static string DataOf(DropAction action, string code) =>
        $"{(action == DropAction.Check ? CheckPrefix : DeletePrefix)}{Separator}{code}";

    public static bool TryParse(string? data, out DropAction action, out string code)
    {
        action = default;
        code = string.Empty;

        var parts = data?.Split(Separator);

        if (parts is not [var prefix, { Length: > 0 } parsed])
            return false;

        switch (prefix)
        {
            case CheckPrefix:
                action = DropAction.Check;
                break;
            case DeletePrefix:
                action = DropAction.Delete;
                break;
            default:
                return false;
        }

        code = parsed;

        return true;
    }
}
