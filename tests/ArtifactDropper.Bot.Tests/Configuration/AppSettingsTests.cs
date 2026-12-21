using ArtifactDropper.Bot.Configuration;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ArtifactDropper.Bot.Tests.Configuration;

public class AppSettingsTests
{
    /// <summary>
    /// The texts of <c>appsettings.json</c>, read the way the host reads them. A key that drifted from its property, or
    /// a pop-up grown past what Telegram shows, would stop the start of every deployment that keeps the defaults.
    /// </summary>
    [Fact]
    public void Texts_FromTheFileAlone_ShouldPassTheChecksOfTheStart()
    {
        var configuration = new ConfigurationBuilder().AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json")).Build();
        using var provider = new ServiceCollection().AddDropOptions(configuration).BuildServiceProvider();

        provider.Invoking(p => p.GetRequiredService<IOptions<DropOptions>>().Value).Should().NotThrow();
        provider.Invoking(p => p.GetRequiredService<IOptions<FormOptions>>().Value).Should().NotThrow();
    }
}
