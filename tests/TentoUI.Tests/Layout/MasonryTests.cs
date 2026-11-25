namespace TentoUI.Tests.Layout;

public class MasonryTests : BunitContext
{
    [Fact]
    public void Masonry_Default_RendersThreeColumnsAndDefaultGutter()
    {
        var cut = Render<Masonry>(p => p
            .AddChildContent("<div>Card 1</div><div>Card 2</div>"));

        var root = cut.Find("div.tento-masonry");
        var style = root.GetAttribute("style");
        style.Should().Contain("--tento-masonry-cols: 3");
        style.Should().Contain("--tento-masonry-gap-x: 16px");
        style.Should().Contain("--tento-masonry-gap-y: 16px");
    }

    [Fact]
    public void Masonry_CustomColumnsAndNonPositiveClamping_ClampsToOne()
    {
        var customCut = Render<Masonry>(p => p.Add(x => x.Columns, 5));
        customCut.Find("div.tento-masonry").GetAttribute("style")
            .Should().Contain("--tento-masonry-cols: 5");

        var zeroCut = Render<Masonry>(p => p.Add(x => x.Columns, 0));
        zeroCut.Find("div.tento-masonry").GetAttribute("style")
            .Should().Contain("--tento-masonry-cols: 1");

        var negativeCut = Render<Masonry>(p => p.Add(x => x.Columns, -3));
        negativeCut.Find("div.tento-masonry").GetAttribute("style")
            .Should().Contain("--tento-masonry-cols: 1");
    }

    [Fact]
    public void Masonry_Gutter_SupportsIntAndTupleAndClampsNegative()
    {
        var intCut = Render<Masonry>(p => p.Add(x => x.Gutter, 24));
        var intStyle = intCut.Find("div.tento-masonry").GetAttribute("style");
        intStyle.Should().Contain("--tento-masonry-gap-x: 24px");
        intStyle.Should().Contain("--tento-masonry-gap-y: 24px");

        var tupleCut = Render<Masonry>(p => p.Add(x => x.Gutter, (12, 20)));
        var tupleStyle = tupleCut.Find("div.tento-masonry").GetAttribute("style");
        tupleStyle.Should().Contain("--tento-masonry-gap-x: 12px");
        tupleStyle.Should().Contain("--tento-masonry-gap-y: 20px");

        var negCut = Render<Masonry>(p => p.Add(x => x.Gutter, (-8, -4)));
        var negStyle = negCut.Find("div.tento-masonry").GetAttribute("style");
        negStyle.Should().Contain("--tento-masonry-gap-x: 0px");
        negStyle.Should().Contain("--tento-masonry-gap-y: 0px");
    }

    [Fact]
    public void Masonry_ResponsiveBreakpoints_EmitBreakpointCssVariables()
    {
        var cut = Render<Masonry>(p => p
            .Add(x => x.Xs, 1)
            .Add(x => x.Sm, 2)
            .Add(x => x.Md, 3)
            .Add(x => x.Lg, 4)
            .Add(x => x.Xl, 5)
            .Add(x => x.Xxl, 6));

        var style = cut.Find("div.tento-masonry").GetAttribute("style");
        style.Should().Contain("--tento-masonry-cols-xs: 1");
        style.Should().Contain("--tento-masonry-cols-sm: 2");
        style.Should().Contain("--tento-masonry-cols-md: 3");
        style.Should().Contain("--tento-masonry-cols-lg: 4");
        style.Should().Contain("--tento-masonry-cols-xl: 5");
        style.Should().Contain("--tento-masonry-cols-xxl: 6");
    }

    [Fact]
    public void Masonry_EmptyAndSingleChild_RenderCleanly()
    {
        var emptyCut = Render<Masonry>();
        emptyCut.Find("div.tento-masonry").InnerHtml.Trim().Should().BeEmpty();

        var singleCut = Render<Masonry>(p => p.AddChildContent("<p>Only child</p>"));
        singleCut.Find("div.tento-masonry p").TextContent.Should().Be("Only child");
    }
}
