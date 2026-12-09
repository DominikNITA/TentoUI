namespace TentoUI.Tests.General;

public class ButtonTests : BunitContext
{
    [Theory]
    [InlineData(ButtonType.Primary, "tento-btn-primary", "bg-primary-600")]
    [InlineData(ButtonType.Default, "tento-btn-default", "border")]
    [InlineData(ButtonType.Dashed, "tento-btn-dashed", "border-dashed")]
    [InlineData(ButtonType.Text, "tento-btn-text", "bg-transparent")]
    [InlineData(ButtonType.Link, "tento-btn-link", "underline")]
    public void Button_SemanticVariants_ApplyCorrectCssClasses(ButtonType type, string expectedClass1, string expectedClass2)
    {
        var cut = Render<Button>(parameters => parameters
            .Add(p => p.Type, type)
            .AddChildContent("Click Me"));

        var btn = cut.Find("button");
        btn.ClassList.Should().Contain(expectedClass1);
        btn.ClassList.Should().Contain(expectedClass2);
    }

    [Theory]
    [InlineData(ComponentSize.Small, "px-[var(--tento-button-padding-x-sm,var(--tento-control-padding-x-sm,0.625rem))]", "py-1.5", "text-xs")]
    [InlineData(ComponentSize.Middle, "px-[var(--tento-button-padding-x-md,var(--tento-control-padding-x-md,0.875rem))]", "py-2", "text-sm")]
    [InlineData(ComponentSize.Large, "px-[var(--tento-button-padding-x-lg,var(--tento-control-padding-x-lg,1.125rem))]", "py-3", "text-base")]
    public void Button_Sizes_ApplyCorrectPaddingAndTypography(ComponentSize size, string px, string py, string text)
    {
        var cut = Render<Button>(parameters => parameters
            .Add(p => p.Size, size)
            .AddChildContent("Size Test"));

        var btn = cut.Find("button");
        btn.ClassList.Should().Contain(px);
        btn.ClassList.Should().Contain(py);
        btn.ClassList.Should().Contain(text);
    }

    [Fact]
    public void Button_WhenLoadingIsTrue_IncludesSpinnerAndAriaBusy()
    {
        var cut = Render<Button>(parameters => parameters
            .Add(p => p.Loading, true)
            .AddChildContent("Submit"));

        var btn = cut.Find("button");
        btn.HasAttribute("disabled").Should().BeTrue();
        btn.GetAttribute("aria-busy").Should().Be("true");
        cut.Find(".animate-spin").Should().NotBeNull();
    }

    [Fact]
    public void Button_WhenDisabled_SuppressesClickAndHasDisabledAttribute()
    {
        var clicked = false;
        var cut = Render<Button>(parameters => parameters
            .Add(p => p.Disabled, true)
            .Add(p => p.OnClick, () => clicked = true)
            .AddChildContent("Disabled"));

        var btn = cut.Find("button");
        btn.HasAttribute("disabled").Should().BeTrue();
        btn.ClassList.Should().Contain("opacity-50");
        btn.ClassList.Should().Contain("cursor-not-allowed");

        btn.Click();
        clicked.Should().BeFalse();
    }

    [Fact]
    public void Button_WhenClicked_InvokesOnClickCallback()
    {
        var clicked = false;
        var cut = Render<Button>(parameters => parameters
            .Add(p => p.OnClick, () => clicked = true)
            .AddChildContent("Active"));

        cut.Find("button").Click();
        clicked.Should().BeTrue();
    }

    [Fact]
    public void Button_WhenDangerFlagIsTrue_AppliesDestructiveColors()
    {
        var cut = Render<Button>(parameters => parameters
            .Add(p => p.Type, ButtonType.Primary)
            .Add(p => p.Danger, true)
            .AddChildContent("Delete"));

        var btn = cut.Find("button");
        btn.ClassList.Should().Contain("bg-red-600");
    }

    [Fact]
    public void Button_WithHref_RendersAnchorTag()
    {
        var cut = Render<Button>(parameters => parameters
            .Add(p => p.Href, "https://example.com")
            .AddChildContent("Link Button"));

        var link = cut.Find("a");
        link.GetAttribute("href").Should().Be("https://example.com");
        link.GetAttribute("role").Should().Be("button");
    }

    [Fact]
    public void Button_WithIconName_RendersIconComponent()
    {
        var cut = Render<Button>(parameters => parameters
            .Add(p => p.IconName, "plus")
            .AddChildContent("Add Item"));

        var icon = cut.Find("svg.tento-icon");
        icon.Should().NotBeNull();
        cut.Markup.Should().Contain("Add Item");
    }

    [Fact]
    public void Button_WithDirectChildIconComponent_RendersWithoutClash()
    {
        var cut = Render<Button>(parameters => parameters
            .AddChildContent(builder =>
            {
                builder.OpenComponent<Icon>(0);
                builder.AddAttribute(1, nameof(Icon.Name), "trash");
                builder.CloseComponent();
                builder.AddContent(2, "Delete");
            }));

        var icon = cut.Find("svg.tento-icon");
        icon.Should().NotBeNull();
        cut.Markup.Should().Contain("Delete");
    }

    [Fact]
    public void Button_WhenEnabled_AppliesCursorPointer()
    {
        var cut = Render<Button>(parameters => parameters
            .AddChildContent("Clickable"));

        var btn = cut.Find("button");
        btn.ClassList.Should().Contain("cursor-pointer");
        btn.ClassList.Should().NotContain("cursor-not-allowed");
    }
}
