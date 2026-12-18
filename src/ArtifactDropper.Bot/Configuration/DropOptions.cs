using System.ComponentModel.DataAnnotations;

namespace ArtifactDropper.Bot.Configuration;

/// <summary>
/// What the bot asks for and what it gives: the channels, every text a person reads and the bonus. Nothing of it is in
/// the code, so a fork changes the configuration and not a line of C#. The texts of the messages are HTML, the way the
/// Bot API reads <c>parse_mode=HTML</c>; the texts of the pop-ups are plain.
/// </summary>
public class DropOptions
{
    /// <summary>The longest text Telegram shows in the pop-up that answers a press.</summary>
    private const int AlertMaxLength = 200;

    /// <summary>The channels a person has to be subscribed to, every one of them.</summary>
    [MinLength(1, ErrorMessage = "DropOptions:Channels names no channel")]
    public List<ChannelOptions> Channels { get; set; } = [];

    /// <summary>The message under which the buttons of the channels and the check stand.</summary>
    [Required(AllowEmptyStrings = false)]
    public string WelcomeText { get; set; } = string.Empty;

    /// <summary>The caption of the button that checks the subscription.</summary>
    [Required(AllowEmptyStrings = false)]
    public string CheckButtonText { get; set; } = string.Empty;

    /// <summary>The pop-up after a check that found no subscription.</summary>
    [Required(AllowEmptyStrings = false)]
    [MaxLength(AlertMaxLength)]
    public string NotSubscribedText { get; set; } = string.Empty;

    /// <summary>The message the bonus comes in.</summary>
    [Required(AllowEmptyStrings = false)]
    public string BonusText { get; set; } = string.Empty;

    /// <summary>The caption of the button that opens the bonus.</summary>
    [Required(AllowEmptyStrings = false)]
    public string BonusButtonText { get; set; } = string.Empty;

    /// <summary>The bonus itself: a page in Notion, a document, any link.</summary>
    [Required(AllowEmptyStrings = false)]
    [Url]
    public string BonusUrl { get; set; } = string.Empty;

    /// <summary>
    /// What a person is told when something broke on the way: a pop-up after a press, a message after <c>/start</c>.
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    [MaxLength(AlertMaxLength)]
    public string FailureText { get; set; } = string.Empty;
}
