using ArtifactDropper.Bot.Updates;

namespace ArtifactDropper.Bot.Tests.Updates;

/// <summary>The source after <c>/start</c> is what tells one post or ad from another in the base.</summary>
public class StartCommandTests
{
    [Theory]
    [InlineData("/start", true, null)]
    [InlineData("/start post_12", true, "post_12")]
    [InlineData("/start  post_12 ", true, "post_12")]
    [InlineData("/started", false, null)]
    [InlineData("/start@drop_bot post_12", false, null)]
    [InlineData("привет", false, null)]
    [InlineData(null, false, null)]
    public void TryParse_ShouldTakeOnlyStartAndTheSourceAfterIt(string? text, bool isStart, string? source)
    {
        var result = StartCommand.TryParse(text, out var parsed);

        result.Should().Be(isStart);
        parsed.Should().Be(source);
    }
}
