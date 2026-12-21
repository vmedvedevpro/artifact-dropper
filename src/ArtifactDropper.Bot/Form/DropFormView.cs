using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;

namespace ArtifactDropper.Bot.Form;

// Read by the page alone, out of the JSON.
// ReSharper disable NotAccessedPositionalProperty.Global
/// <summary>What the page is filled with: the drop, and every word the page itself says.</summary>
internal sealed record DropFormView(
    string ChannelTitle,
    string? ChannelUsername,
    string BonusUrl,
    IReadOnlyDictionary<DropTextKind, DropFormText> Texts,
    int AlertMaxLength,
    FormOptions Captions,
    string FailureText);

/// <summary>A text of the drop as it stands, and the one of the settings it falls back to.</summary>
internal sealed record DropFormText(string Value, string Default);

// ReSharper restore NotAccessedPositionalProperty.Global

/// <summary>What the page sends back. A text left empty is the one of the settings.</summary>
internal sealed record DropFormInput(string? BonusUrl, Dictionary<DropTextKind, string?>? Texts);

/// <summary>Why the page got nothing, in words to show the admin.</summary>
internal sealed record DropFormRefusal(string Message);
