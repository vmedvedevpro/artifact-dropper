using System.ComponentModel.DataAnnotations;

namespace ArtifactDropper.Bot.Configuration;

/// <summary>
/// Every text the bot sends and every caption of its buttons. The drops themselves — a channel and its bonus — are
/// added by the admins of the channels in the chat with the bot; what stays here is the voice of the bot, so a fork
/// changes the configuration and not a line of C#.
/// </summary>
/// <remarks>
/// The texts of the messages are HTML, the way the Bot API reads <c>parse_mode=HTML</c>; the texts of the pop-ups are
/// plain. A placeholder in braces is filled in by the bot, its value escaped: <c>{channel}</c> is the title of the
/// channel, <c>{bonus}</c> the link of the bonus, <c>{link}</c> the link a subscriber opens the drop by. The texts a
/// subscriber sees are defaults: an admin may word them for a drop of theirs.
/// </remarks>
public class DropOptions
{
    /// <summary>The longest text Telegram shows in the pop-up that answers a press.</summary>
    public const int AlertMaxLength = 200;

    /// <summary>The longest description of a command Telegram takes for the menu.</summary>
    private const int CommandDescriptionMaxLength = 256;

    /// <summary>
    /// The answer to a plain <c>/start</c> and to any text the bot does not expect: what the bot does and how an admin
    /// adds a channel.
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string IntroText { get; set; } = string.Empty;

    /// <summary>The caption of <c>/add</c> in the menu of the chat.</summary>
    [Required(AllowEmptyStrings = false)]
    [MaxLength(CommandDescriptionMaxLength)]
    public string AddCommandDescription { get; set; } = string.Empty;

    /// <summary>The caption of <c>/list</c> in the menu of the chat.</summary>
    [Required(AllowEmptyStrings = false)]
    [MaxLength(CommandDescriptionMaxLength)]
    public string ListCommandDescription { get; set; } = string.Empty;

    /// <summary>The answer to <c>/add</c>, above the button that opens the picker of the admin's channels.</summary>
    [Required(AllowEmptyStrings = false)]
    public string PickChannelText { get; set; } = string.Empty;

    /// <summary>The caption of the button that opens the picker.</summary>
    [Required(AllowEmptyStrings = false)]
    public string PickChannelButtonText { get; set; } = string.Empty;

    /// <summary>The question after a channel is picked: the link of the bonus.</summary>
    [Required(AllowEmptyStrings = false)]
    public string AskBonusUrlText { get; set; } = string.Empty;

    /// <summary>The answer to a link of the bonus that is not an http(s) link.</summary>
    [Required(AllowEmptyStrings = false)]
    public string InvalidBonusUrlText { get; set; } = string.Empty;

    /// <summary>
    /// The refusal to somebody who is not an admin of the channel, or for a channel the bot is not an admin of. Sent as
    /// a message and shown as a pop-up, so it is plain.
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    [MaxLength(AlertMaxLength)]
    public string NotChannelAdminText { get; set; } = string.Empty;

    /// <summary>A drop as its admin sees it, with <c>{channel}</c>, <c>{bonus}</c> and <c>{link}</c>.</summary>
    [Required(AllowEmptyStrings = false)]
    public string DropCardText { get; set; } = string.Empty;

    /// <summary>The caption of the button under a drop that deletes it.</summary>
    [Required(AllowEmptyStrings = false)]
    public string DeleteButtonText { get; set; } = string.Empty;

    /// <summary>What a deleted drop turns into, with <c>{channel}</c>.</summary>
    [Required(AllowEmptyStrings = false)]
    public string DropDeletedText { get; set; } = string.Empty;

    /// <summary>The answer to <c>/list</c> from somebody who has added no drop.</summary>
    [Required(AllowEmptyStrings = false)]
    public string NoDropsText { get; set; } = string.Empty;

    /// <summary>
    /// The answer to a link of a drop that no longer exists. Sent as a message and shown as a pop-up, so it is plain.
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    [MaxLength(AlertMaxLength)]
    public string UnknownDropText { get; set; } = string.Empty;

    /// <summary>The message to a subscriber under which the channel and the check stand, with <c>{channel}</c>.</summary>
    [Required(AllowEmptyStrings = false)]
    public string WelcomeText { get; set; } = string.Empty;

    /// <summary>The caption of the button that leads to the channel.</summary>
    [Required(AllowEmptyStrings = false)]
    public string ChannelButtonText { get; set; } = string.Empty;

    /// <summary>The caption of the button that checks the subscription.</summary>
    [Required(AllowEmptyStrings = false)]
    public string CheckButtonText { get; set; } = string.Empty;

    /// <summary>The pop-up after a check that found no subscription.</summary>
    [Required(AllowEmptyStrings = false)]
    [MaxLength(AlertMaxLength)]
    public string NotSubscribedText { get; set; } = string.Empty;

    /// <summary>The message the bonus comes in, with <c>{channel}</c>.</summary>
    [Required(AllowEmptyStrings = false)]
    public string BonusText { get; set; } = string.Empty;

    /// <summary>The caption of the button that opens the bonus.</summary>
    [Required(AllowEmptyStrings = false)]
    public string BonusButtonText { get; set; } = string.Empty;

    /// <summary>
    /// What a person is told when something broke on the way: a pop-up after a press, a message after anything else.
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    [MaxLength(AlertMaxLength)]
    public string FailureText { get; set; } = string.Empty;
}
