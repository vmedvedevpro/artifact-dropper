using ArtifactDropper.Bot.Configuration;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ArtifactDropper.Bot.Tests.Configuration;

/// <summary>
/// The <c>appsettings.json</c> the bot ships with, read the way the host reads it. A deployment sets the token, the
/// channel and the link of the bonus and keeps the rest; a key of the file that drifted from its property would leave
/// that text empty and stop the start of every fork.
/// </summary>
public class AppSettingsTests
{
    private static readonly Dictionary<string, string?> DeploymentValues = new()
                                                                           {
                                                                               ["DropOptions:Channels:0:ChatId"] = "@channel",
                                                                               ["DropOptions:BonusUrl"] = "https://example.com/bonus"
                                                                           };

    [Fact]
    public void DropOptions_WhenTheDeploymentSetsTheChannelAndTheBonus_ShouldTakeEveryOtherTextFromTheFile()
    {
        var options = Resolve(DeploymentValues);

        options.Channels.Should().ContainSingle().Which.ButtonText.Should().NotBeEmpty();
        options.WelcomeText.Should().NotBeEmpty();
    }

    [Fact]
    public void DropOptions_WhenTheBonusIsNotSet_ShouldStopTheStartNamingIt()
    {
        var act = () => Resolve(new Dictionary<string, string?>(DeploymentValues) { ["DropOptions:BonusUrl"] = "" });

        act.Should().Throw<OptionsValidationException>().WithMessage("*BonusUrl*");
    }

    private static DropOptions Resolve(Dictionary<string, string?> deployment)
    {
        var configuration = new ConfigurationBuilder()
                            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"))
                            .AddInMemoryCollection(deployment)
                            .Build();

        using var provider = new ServiceCollection().AddDropOptions(configuration).BuildServiceProvider();

        return provider.GetRequiredService<IOptions<DropOptions>>().Value;
    }
}
