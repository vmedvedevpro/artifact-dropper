using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ArtifactDropper.Bot.Configuration;

/// <summary>
/// The page an admin edits a drop on: a Telegram Mini App, opened by the button under the card. The page has no words
/// of its own: it is handed this section as it is, all but the address.
/// </summary>
public class FormOptions
{
    /// <summary>
    /// The address the bot is reached at from outside, over https: Telegram opens no other page. Without one there is
    /// no page to open, and the cards come without the button.
    /// </summary>
    [JsonIgnore]
    [RegularExpression("https://.+", ErrorMessage = "FormOptions:PublicUrl is not an https address")]
    public string? PublicUrl { get; set; }

    /// <summary>The caption of the button under a card that opens the page.</summary>
    [Required(AllowEmptyStrings = false)]
    public string EditButtonText { get; set; } = string.Empty;

    /// <summary>The heading of the link of the bonus.</summary>
    [Required(AllowEmptyStrings = false)]
    public string BonusUrlCaption { get; set; } = string.Empty;

    /// <summary>The heading of the welcome and its buttons.</summary>
    [Required(AllowEmptyStrings = false)]
    public string WelcomeCaption { get; set; } = string.Empty;

    /// <summary>What stands under the welcome. The page shows <c>{channel}</c> as it is written: the admin types it.</summary>
    [Required(AllowEmptyStrings = false)]
    public string WelcomeHint { get; set; } = string.Empty;

    /// <summary>The name of the button that leads to the channel.</summary>
    [Required(AllowEmptyStrings = false)]
    public string ChannelButtonCaption { get; set; } = string.Empty;

    /// <summary>The name of the button that checks the subscription.</summary>
    [Required(AllowEmptyStrings = false)]
    public string CheckButtonCaption { get; set; } = string.Empty;

    /// <summary>The heading of the pop-up after a check that found no subscription.</summary>
    [Required(AllowEmptyStrings = false)]
    public string NotSubscribedCaption { get; set; } = string.Empty;

    /// <summary>What stands under the pop-up.</summary>
    [Required(AllowEmptyStrings = false)]
    public string NotSubscribedHint { get; set; } = string.Empty;

    /// <summary>The heading of the message the bonus comes in.</summary>
    [Required(AllowEmptyStrings = false)]
    public string BonusCaption { get; set; } = string.Empty;

    /// <summary>What stands under the message of the bonus.</summary>
    [Required(AllowEmptyStrings = false)]
    public string BonusHint { get; set; } = string.Empty;

    /// <summary>The name of the button that opens the bonus.</summary>
    [Required(AllowEmptyStrings = false)]
    public string BonusButtonCaption { get; set; } = string.Empty;

    /// <summary>What a screen reader calls the button that makes a text bold.</summary>
    [Required(AllowEmptyStrings = false)]
    public string BoldCaption { get; set; } = string.Empty;

    /// <summary>What a screen reader calls the button that makes a text italic.</summary>
    [Required(AllowEmptyStrings = false)]
    public string ItalicCaption { get; set; } = string.Empty;

    /// <summary>What a screen reader calls the button that makes a text a link.</summary>
    [Required(AllowEmptyStrings = false)]
    public string LinkCaption { get; set; } = string.Empty;

    /// <summary>The empty field for the address of a link in a text.</summary>
    [Required(AllowEmptyStrings = false)]
    public string LinkUrlCaption { get; set; } = string.Empty;

    /// <summary>The caption of the button that puts the address on the text.</summary>
    [Required(AllowEmptyStrings = false)]
    public string ApplyLinkCaption { get; set; } = string.Empty;

    /// <summary>The caption of Telegram's own button at the bottom.</summary>
    [Required(AllowEmptyStrings = false)]
    public string SaveCaption { get; set; } = string.Empty;

    /// <summary>What the page says when Telegram did not sign who opened it, or did so too long ago.</summary>
    [Required(AllowEmptyStrings = false)]
    public string NotSignedText { get; set; } = string.Empty;

    /// <summary>What the page says when Telegram refused a message, with <c>{reason}</c> in Telegram's own words.</summary>
    [Required(AllowEmptyStrings = false)]
    public string RefusedText { get; set; } = string.Empty;

    /// <summary>Where the page of the drop is, or null when the bot has no address of its own.</summary>
    public string? UrlOf(string code) =>
        string.IsNullOrEmpty(PublicUrl) ? null : $"{PublicUrl.TrimEnd('/')}/form.html?drop={code}";
}
