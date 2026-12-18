using System.ComponentModel.DataAnnotations;

namespace ArtifactDropper.Bot.Configuration;

public class TelegramOptions
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "TelegramOptions:BotToken is not set")]
    public string BotToken { get; set; } = string.Empty;
}
