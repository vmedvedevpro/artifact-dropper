using ArtifactDropper.Bot.Drops;

namespace ArtifactDropper.Bot.Tests.Drops;

public class TextTemplateTests
{
    /// <summary>A «&lt;» or a «&amp;» in a title or a link would make Telegram refuse the whole HTML message.</summary>
    [Fact]
    public void Fill_ShouldEscapeTheValuesAndKeepTheMarkupOfTheTemplate()
    {
        var text = TextTemplate.Fill("<b>{channel}</b> {bonus}", ("channel", "A <&> B"), ("bonus", "https://x.io/?a=1&b=2"));

        text.Should().Be("<b>A &lt;&amp;&gt; B</b> https://x.io/?a=1&amp;b=2");
    }
}
