namespace ArtifactDropper.Bot.Drops;

/// <summary>What a subscriber reads on the way to the bonus, each of which an admin may word for a drop.</summary>
internal enum DropTextKind
{
    /// <summary>The message with the channel and the check.</summary>
    Welcome,

    /// <summary>The button that leads to the channel.</summary>
    ChannelButton,

    /// <summary>The button that checks the subscription.</summary>
    CheckButton,

    /// <summary>The pop-up after a check that found no subscription.</summary>
    NotSubscribed,

    /// <summary>The message the bonus comes in.</summary>
    Bonus,

    /// <summary>The button that opens the bonus.</summary>
    BonusButton
}

/// <summary>A text an admin worded for a drop. One that was never worded has no row, and the settings speak for it.</summary>
internal sealed class DropText
{
    public DropTextKind Kind { get; init; }

    /// <summary>HTML for a message, plain for a button or the pop-up.</summary>
    public string Value { get; set; } = string.Empty;
}
