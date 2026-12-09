namespace TentoUI.Tests.General;

public class IconAndDividerTests : BunitContext
{
    [Fact]
    public void Icon_KnownIconName_RendersSvgPath()
    {
        var cut = Render<Icon>(parameters => parameters
            .Add(p => p.Name, IconNames.Check)
            .Add(p => p.Size, 20)
            .Add(p => p.AriaLabel, "Completed successfully"));

        var svg = cut.Find("svg");
        svg.GetAttribute("width").Should().Be("20");
        svg.GetAttribute("height").Should().Be("20");
        svg.GetAttribute("aria-label").Should().Be("Completed successfully");
        svg.GetAttribute("data-icon").Should().Be(IconNames.Check);
        svg.InnerHtml.Should().Contain("polyline");
    }

    [Theory]
    [InlineData("chevron-down")]
    [InlineData("ChevronDown")]
    [InlineData("chevrondown")]
    [InlineData("IconNames.ChevronDown")]
    [InlineData("@IconNames.ChevronDown")]
    [InlineData("refresh-cw")]
    [InlineData("RefreshCw")]
    [InlineData("refreshcw")]
    [InlineData("IconNames.RefreshCw")]
    [InlineData("loader-2")]
    [InlineData("Loader2")]
    [InlineData("loader2")]
    [InlineData("IconNames.Loader2")]
    [InlineData("x")]
    [InlineData("X")]
    [InlineData("IconNames.X")]
    [InlineData("@IconNames.X")]
    public void Icon_ResolvesVariationsWithoutFallbackCircle(string iconName)
    {
        var cut = Render<Icon>(parameters => parameters
            .Add(p => p.Name, iconName));

        var svg = cut.Find("svg");
        // Must NOT render fallback circle
        svg.InnerHtml.Should().NotContain("r=\"10\"");
    }

    [Fact]
    public void Icon_WithSpin_AddsAnimateSpinClass()
    {
        var cut = Render<Icon>(parameters => parameters
            .Add(p => p.Name, IconNames.Loader)
            .Add(p => p.Spin, true));

        var svg = cut.Find("svg");
        svg.ClassList.Should().Contain("animate-spin");
    }

    [Fact]
    public void Divider_Horizontal_RendersDefaultDivider()
    {
        var cut = Render<Divider>();
        var el = cut.Find("div");
        el.ClassList.Should().Contain("tento-divider");
        el.ClassList.Should().Contain("w-full");
    }

    [Fact]
    public void Divider_Vertical_RendersVerticalDivider()
    {
        var cut = Render<Divider>(parameters => parameters
            .Add(p => p.Type, DividerType.Vertical));

        var el = cut.Find("div");
        el.ClassList.Should().Contain("inline-block");
        el.ClassList.Should().Contain("h-4");
    }

    [Fact]
    public void Divider_WithText_RendersChildContent()
    {
        var cut = Render<Divider>(parameters => parameters
            .Add(p => p.Orientation, DividerOrientation.Center)
            .AddChildContent("OR"));

        cut.Find(".tento-divider-inner-text").TextContent.Should().Be("OR");
    }

    [Fact]
    public void LucideIcons_RegisterPack_LoadsLazilyOnlyOnMiss()
    {
        var factoryCalls = 0;
        LucideIcons.RegisterPack(() =>
        {
            factoryCalls++;
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["lazy-custom-rocket"] = "<path d=\"M12 2L19 21l-7-4-7 4 7-19z\"></path>"
            };
        });

        // Built-in icon lookup should not materialize the lazy external pack
        var builtIn = LucideIcons.GetPath(IconNames.Check);
        builtIn.Should().Contain("polyline");
        factoryCalls.Should().Be(0);

        // Requesting an icon from the lazy pack materializes it once
        var custom = LucideIcons.GetPath("lazy-custom-rocket");
        custom.Should().Contain("M12 2L19 21");
        factoryCalls.Should().Be(1);

        // Subsequent lookups hit the cache without re-invoking the factory
        var cached = LucideIcons.GetPath("lazy-custom-rocket");
        cached.Should().Be(custom);
        factoryCalls.Should().Be(1);
    }

    [Fact]
    public void LucideIcons_RegisterIcon_ResolvesInIconComponent()
    {
        LucideIcons.RegisterIcon("brand-spark", "<circle cx=\"12\" cy=\"12\" r=\"6\"></circle>");

        var cut = Render<Icon>(parameters => parameters
            .Add(p => p.Name, "brand-spark"));

        cut.Markup.Should().Contain("r=\"6\"");
    }
}
