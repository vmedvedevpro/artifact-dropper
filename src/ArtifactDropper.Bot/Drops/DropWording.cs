using ArtifactDropper.Bot.Configuration;

namespace ArtifactDropper.Bot.Drops;

/// <summary>Which words a drop speaks to its subscribers with: its admin's, or those of the settings.</summary>
internal static class DropWording
{
    extension(Drop drop)
    {
        public string TextOf(DropTextKind kind, DropOptions options) =>
            drop.Texts.Find(t => t.Kind == kind)?.Value ?? options.DefaultOf(kind);

        /// <summary>Gives the drop a text of its own, or takes it away when there is none, back to the settings.</summary>
        public void Reword(DropTextKind kind, string? value)
        {
            var text = drop.Texts.Find(t => t.Kind == kind);

            if (value is null)
                drop.Texts.RemoveAll(t => t.Kind == kind);
            else if (text is null)
                drop.Texts.Add(new DropText { Kind = kind, Value = value });
            else
                text.Value = value;
        }
    }

    extension(DropOptions options)
    {
        public string DefaultOf(DropTextKind kind) =>
            kind switch
            {
                DropTextKind.Welcome => options.WelcomeText,
                DropTextKind.ChannelButton => options.ChannelButtonText,
                DropTextKind.CheckButton => options.CheckButtonText,
                DropTextKind.NotSubscribed => options.NotSubscribedText,
                DropTextKind.Bonus => options.BonusText,
                DropTextKind.BonusButton => options.BonusButtonText,
                _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
            };
    }
}
