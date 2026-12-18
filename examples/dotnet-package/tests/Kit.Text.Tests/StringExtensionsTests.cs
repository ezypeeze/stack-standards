namespace Kit.Text.Tests;

public class StringExtensionsTests
{
    [Theory]
    [InlineData("Hello, World!", "hello-world")]
    [InlineData("  Two   spaces  ", "two-spaces")]
    public void ToSlug_AnyText_ReturnsLowercaseHyphenatedText(string text, string expected)
    {
        var slug = text.ToSlug();

        Assert.Equal(expected, slug);
    }
}
