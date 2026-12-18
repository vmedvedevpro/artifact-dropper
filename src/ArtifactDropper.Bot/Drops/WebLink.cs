namespace ArtifactDropper.Bot.Drops;

/// <summary>A link a button can lead to: absolute, over http or https.</summary>
internal static class WebLink
{
    public static bool IsValid(string? text) =>
        Uri.TryCreate(text, UriKind.Absolute, out var url) && (url.Scheme == Uri.UriSchemeHttps || url.Scheme == Uri.UriSchemeHttp);
}
