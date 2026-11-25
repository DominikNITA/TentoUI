namespace TentoUI.Tests.DataDisplay;

public class ParityComponentsTests : BunitContext
{
    [Fact]
    public void CardMeta_RendersAvatarTitleAndDescription()
    {
        var cut = Render<CardMeta>(parameters => parameters
            .Add(p => p.Avatar, builder => builder.AddMarkupContent(0, "<img alt=\"avatar\" />"))
            .Add(p => p.Title, "Card Title")
            .Add(p => p.Description, "Card Description"));

        cut.Find(".tento-card-meta-avatar img").Should().NotBeNull();
        cut.Find(".tento-card-meta-title").TextContent.Trim().Should().Be("Card Title");
        cut.Find(".tento-card-meta-description").TextContent.Trim().Should().Be("Card Description");
    }

    [Fact]
    public void CardMeta_PrefersTemplatesOverStringParameters()
    {
        var cut = Render<CardMeta>(parameters => parameters
            .Add(p => p.Title, "Fallback Title")
            .Add(p => p.TitleTemplate, builder => builder.AddMarkupContent(0, "<strong>Custom Title</strong>"))
            .Add(p => p.Description, "Fallback Desc")
            .Add(p => p.DescriptionTemplate, builder => builder.AddMarkupContent(0, "<em>Custom Desc</em>")));

        cut.Find(".tento-card-meta-title strong").TextContent.Should().Be("Custom Title");
        cut.Find(".tento-card-meta-description em").TextContent.Should().Be("Custom Desc");
    }

    [Fact]
    public void BadgeRibbon_RendersTextAndEndPlacementByDefault()
    {
        var cut = Render<BadgeRibbon>(parameters => parameters
            .Add(p => p.Text, "New")
            .AddChildContent("<div>Card body</div>"));

        cut.Find(".tento-badge-ribbon").TextContent.Trim().Should().Be("New");
        cut.Find(".tento-badge-ribbon").ClassList.Should().Contain("tento-badge-ribbon-placement-end");
        cut.Find(".tento-badge-ribbon").ClassList.Should().Contain("bg-primary-500");
    }

    [Fact]
    public void BadgeRibbon_SupportsStartPlacementAndSemanticColor()
    {
        var cut = Render<BadgeRibbon>(parameters => parameters
            .Add(p => p.Text, "Pro")
            .Add(p => p.Color, "success")
            .Add(p => p.Placement, RibbonPlacement.Start)
            .AddChildContent("<div>Content</div>"));

        var ribbon = cut.Find(".tento-badge-ribbon");
        ribbon.ClassList.Should().Contain("tento-badge-ribbon-placement-start");
        ribbon.ClassList.Should().Contain("bg-emerald-500");
    }

    [Fact]
    public void CheckableTag_TogglesOnClick_AndEmitsCallbacks()
    {
        bool? changedValue = null;
        bool? onChangeValue = null;

        var cut = Render<CheckableTag>(parameters => parameters
            .Add(p => p.Checked, false)
            .Add(p => p.Text, "Blazor")
            .Add(p => p.CheckedChanged, v => changedValue = v)
            .Add(p => p.OnChange, v => onChangeValue = v));

        var tag = cut.Find("[role='checkbox']");
        tag.GetAttribute("aria-checked").Should().Be("false");

        tag.Click();

        changedValue.Should().BeTrue();
        onChangeValue.Should().BeTrue();
        cut.Find("[role='checkbox']").GetAttribute("aria-checked").Should().Be("true");
        cut.Find("[role='checkbox']").ClassList.Should().Contain("tento-tag-checkable-checked");
    }

    [Fact]
    public void CheckableTag_TogglesOnEnterAndSpaceKeys()
    {
        var toggleCount = 0;

        var cut = Render<CheckableTag>(parameters => parameters
            .Add(p => p.Checked, false)
            .AddChildContent("Tag")
            .Add(p => p.OnChange, _ => toggleCount++));

        var tag = cut.Find("[role='checkbox']");
        tag.KeyDown(Key.Enter);
        cut.Find("[role='checkbox']").GetAttribute("aria-checked").Should().Be("true");

        cut.Find("[role='checkbox']").KeyDown(new KeyboardEventArgs { Key = " " });
        cut.Find("[role='checkbox']").GetAttribute("aria-checked").Should().Be("false");
        toggleCount.Should().Be(2);
    }

    [Fact]
    public void CheckableTag_DoesNotToggleWhenDisabled()
    {
        var changed = false;

        var cut = Render<CheckableTag>(parameters => parameters
            .Add(p => p.Checked, false)
            .Add(p => p.Disabled, true)
            .Add(p => p.Text, "Locked")
            .Add(p => p.OnChange, _ => changed = true));

        var tag = cut.Find("[role='checkbox']");
        tag.GetAttribute("aria-disabled").Should().Be("true");
        tag.Click();
        tag.KeyDown(Key.Enter);

        changed.Should().BeFalse();
        cut.Find("[role='checkbox']").GetAttribute("aria-checked").Should().Be("false");
    }

    [Fact]
    public void PageHeader_RendersAllSlotsAndGhostBackground()
    {
        var cut = Render<PageHeader>(parameters => parameters
            .Add(p => p.Title, "Orders")
            .Add(p => p.SubTitle, "Manage customer orders")
            .Add(p => p.Ghost, false)
            .Add(p => p.Breadcrumb, builder => builder.AddMarkupContent(0, "<nav>Home / Orders</nav>"))
            .Add(p => p.Tags, builder => builder.AddMarkupContent(0, "<span>Active</span>"))
            .Add(p => p.Extra, builder => builder.AddMarkupContent(0, "<button>Create</button>"))
            .Add(p => p.Footer, builder => builder.AddMarkupContent(0, "<div>Tabs</div>"))
            .AddChildContent("<p>Order summary</p>"));

        var root = cut.Find(".tento-page-header");
        root.ClassList.Should().Contain("bg-white");
        root.ClassList.Should().NotContain("tento-page-header-ghost");
        cut.Find(".tento-page-header-breadcrumb").TextContent.Should().Contain("Home / Orders");
        cut.Find(".tento-page-header-heading-title").TextContent.Trim().Should().Be("Orders");
        cut.Find(".tento-page-header-heading-sub-title").TextContent.Trim().Should().Be("Manage customer orders");
        cut.Find(".tento-page-header-heading-tags").TextContent.Should().Contain("Active");
        cut.Find(".tento-page-header-heading-extra").TextContent.Should().Contain("Create");
        cut.Find(".tento-page-header-content").TextContent.Should().Contain("Order summary");
        cut.Find(".tento-page-header-footer").TextContent.Should().Contain("Tabs");
    }

    [Fact]
    public void PageHeader_BackButtonInvokesOnBack_WithAccessibleLabel()
    {
        var backClicked = false;

        var cut = Render<PageHeader>(parameters => parameters
            .Add(p => p.Title, "Detail")
            .Add(p => p.BackAriaLabel, "Go back")
            .Add(p => p.OnBack, () => backClicked = true));

        var backBtn = cut.Find(".tento-page-header-back");
        backBtn.GetAttribute("aria-label").Should().Be("Go back");
        backBtn.Click();

        backClicked.Should().BeTrue();
    }
}
