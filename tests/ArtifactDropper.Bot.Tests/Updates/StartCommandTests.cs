using ArtifactDropper.Bot.Updates;

namespace ArtifactDropper.Bot.Tests.Updates;

/// <summary>The code after <c>/start</c> is what tells the link of a drop from a plain visit.</summary>
public class StartCommandTests
{
    [Theory]
    [InlineData("/start", true, null)]
    [InlineData("/start abc23def", true, "abc23def")]
    [InlineData("/start  abc23def ", true, "abc23def")]
    [InlineData("/started", false, null)]
    [InlineData("/start@drop_bot abc23def", false, null)]
    [InlineData("привет", false, null)]
    [InlineData(null, false, null)]
    public void TryParse_ShouldTakeOnlyStartAndTheCodeAfterIt(string? text, bool isStart, string? code)
    {
        var result = StartCommand.TryParse(text, out var parsed);

        result.Should().Be(isStart);
        parsed.Should().Be(code);
    }
}
