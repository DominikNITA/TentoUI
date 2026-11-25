using FluentAssertions;
using TentoUI.Docs.Components;
using Xunit;

namespace TentoUI.Tests.Components;

public class MarkupParserTests
{
    [Fact]
    public void ParseNodes_ParsesNestedIdenticalTags_AndSkipsCommentsAndMalformedInput()
    {
        const string markup = """
            <!-- HTML comment should be ignored -->
            @* Razor comment should be ignored *@
            <Card Title="Outer">
                <div class="box">
                    <div class="inner">Nested Text</div>
                </div>
            </Card>
            """;

        var nodes = MarkupParser.ParseNodes(markup);

        nodes.Should().HaveCount(1);
        var card = nodes[0];
        card.TagName.Should().Be("Card");
        card.Attributes["Title"].Should().Be("Outer");
        card.Children.Should().HaveCount(1);

        var outerDiv = card.Children[0];
        outerDiv.TagName.Should().Be("div");
        outerDiv.Attributes["class"].Should().Be("box");
        outerDiv.Children.Should().HaveCount(1);

        var innerDiv = outerDiv.Children[0];
        innerDiv.TagName.Should().Be("div");
        innerDiv.Attributes["class"].Should().Be("inner");
        innerDiv.Children.Should().HaveCount(1);
        innerDiv.Children[0].TextContent.Should().Be("Nested Text");
    }

    [Fact]
    public void ParseNodes_HandlesEmptyAndUnclosedTags_WithoutThrowing()
    {
        MarkupParser.ParseNodes(string.Empty).Should().BeEmpty();
        MarkupParser.ParseNodes("   ").Should().BeEmpty();

        var unclosed = MarkupParser.ParseNodes("<Button Type=\"Primary\"");
        unclosed.Should().BeEmpty();

        var unclosedComment = MarkupParser.ParseNodes("<!-- never closed");
        unclosedComment.Should().BeEmpty();

        var unclosedRazorComment = MarkupParser.ParseNodes("@* never closed");
        unclosedRazorComment.Should().BeEmpty();
    }

    [Fact]
    public void ParseTagHeader_PreservesLambdaAttributes_NormalizesPrefixes_AndResolvesIcons()
    {
        const string markup = """
            <TentoUI.Button @bind-Open="_open" @OnClick="@(() => MessageService.Success("Hi"))" Icon="@IconNames.CheckCircle" Disabled />
            """;

        var nodes = MarkupParser.ParseNodes(markup);

        nodes.Should().HaveCount(1);
        var btn = nodes[0];
        btn.TagName.Should().Be("Button");
        btn.Attributes["Open"].Should().Be("_open");
        btn.Attributes["OnClick"].Should().Be("""@(() => MessageService.Success("Hi"))""");
        btn.Attributes["Icon"].Should().Be(LucideIcons.ResolveIconName("CheckCircle"));
        btn.Attributes["Disabled"].Should().Be("true");
    }

    [Fact]
    public void ParseTagHeader_NormalizesQuotedRazorStringAndBareIconNames()
    {
        var (tag, attrs) = MarkupParser.ParseTagHeader("""Icon Title="@("Hello")" Name="IconNames.Search" """);

        tag.Should().Be("Icon");
        attrs["Title"].Should().Be("Hello");
        attrs["Name"].Should().Be(LucideIcons.ResolveIconName("Search"));
    }

    [Theory]
    [InlineData("ButtonType.Primary", "Primary")]
    [InlineData("@ButtonType.Dashed", "Dashed")]
    [InlineData("  Primary  ", "Primary")]
    [InlineData("", "")]
    public void NormalizeEnumString_StripsAtAndTypePrefix(string input, string expected)
    {
        MarkupParser.NormalizeEnumString(input).Should().Be(expected);
    }

    [Theory]
    [InlineData("br", true)]
    [InlineData("hr", true)]
    [InlineData("img", true)]
    [InlineData("input", true)]
    [InlineData("Input", false)]
    [InlineData("div", false)]
    [InlineData("", false)]
    public void IsVoidElement_ClassifiesHtmlVoidTagsOnly(string tag, bool expected)
    {
        MarkupParser.IsVoidElement(tag).Should().Be(expected);
    }

    [Theory]
    [InlineData("Button", true)]
    [InlineData("tag", true)]
    [InlineData("Badge", true)]
    [InlineData("Kbd", true)]
    [InlineData("Card", false)]
    [InlineData("Table", false)]
    public void IsInlineTag_ClassifiesInlineComponents(string tag, bool expected)
    {
        MarkupParser.IsInlineTag(tag).Should().Be(expected);
    }
}
