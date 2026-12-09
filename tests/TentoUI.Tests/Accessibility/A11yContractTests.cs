namespace TentoUI.Tests.Accessibility;

public class A11yContractTests : BunitContext
{
    public A11yContractTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void Modal_SatisfiesAriaContract()
    {
        var cut = Render<Modal>(parameters => parameters
            .Add(p => p.Visible, true)
            .Add(p => p.Title, "A11y Dialog")
            .AddChildContent("<p>Dialog body</p>"));

        var markup = cut.Markup;
        markup.Should().Contain("role=\"dialog\"");
        markup.Should().Contain("aria-modal=\"true\"");
        markup.Should().Contain("aria-labelledby");
        markup.Should().Contain("aria-describedby");
    }

    [Fact]
    public void Tabs_SatisfiesAriaContract()
    {
        var cut = Render<Tabs>(parameters => parameters
            .AddChildContent(builder =>
            {
                builder.OpenComponent<TabPane>(0);
                builder.AddAttribute(1, "Key", "tab1");
                builder.AddAttribute(2, "Tab", "First Tab");
                builder.AddAttribute(3, "ChildContent", (RenderFragment)(b => b.AddContent(4, "Tab 1 Content")));
                builder.CloseComponent();
            }));

        var markup = cut.Markup;
        markup.Should().Contain("role=\"tablist\"");
        markup.Should().Contain("role=\"tab\"");
        markup.Should().Contain("role=\"tabpanel\"");
        markup.Should().Contain("aria-selected");
        markup.Should().Contain("aria-controls");
    }

    [Fact]
    public void Menu_SatisfiesAriaContract()
    {
        var cut = Render<Menu>(parameters => parameters
            .AddChildContent(builder =>
            {
                builder.OpenComponent<MenuItem>(0);
                builder.AddAttribute(1, "Key", "m1");
                builder.AddAttribute(2, "Disabled", true);
                builder.AddAttribute(3, "ChildContent", (RenderFragment)(b => b.AddContent(4, "Disabled Item")));
                builder.CloseComponent();
            }));

        var markup = cut.Markup;
        markup.Should().Contain("role=\"menu\"");
        markup.Should().Contain("role=\"menuitem\"");
        markup.Should().Contain("aria-disabled");
    }

    [Fact]
    public void SubMenu_SatisfiesAriaContract()
    {
        var cut = Render<Menu>(parameters => parameters
            .AddChildContent(builder =>
            {
                builder.OpenComponent<SubMenu>(0);
                builder.AddAttribute(1, "Key", "sub");
                builder.AddAttribute(2, "Title", "Sub Navigation");
                builder.CloseComponent();
            }));

        var markup = cut.Markup;
        markup.Should().Contain("aria-haspopup=\"menu\"");
        markup.Should().Contain("aria-expanded");
    }

    [Fact]
    public void FormItem_SatisfiesAriaContract()
    {
        var cut = Render<FormItem>(parameters => parameters
            .Add(p => p.FieldId, "username")
            .Add(p => p.Label, "Username")
            .Add(p => p.Error, "Username is required")
            .AddChildContent(builder =>
            {
                builder.OpenComponent<Input>(0);
                builder.CloseComponent();
            }));

        var markup = cut.Markup;
        markup.Should().Contain("<label");
        markup.Should().Contain("for=");
        markup.Should().Contain("role=\"alert\"");
        markup.Should().Contain("aria-invalid");
        markup.Should().Contain("aria-describedby");
    }

    [Fact]
    public void Spin_SatisfiesAriaContract()
    {
        var cut = Render<Spin>(parameters => parameters
            .Add(p => p.Spinning, true));

        var markup = cut.Markup;
        markup.Should().Contain("role=\"status\"");
        markup.Should().Contain("aria-live=\"polite\"");
    }

    [Fact]
    public void Alert_SatisfiesAriaContract()
    {
        var alertCut = Render<Alert>(parameters => parameters
            .Add(p => p.Type, AlertType.Error)
            .Add(p => p.Message, "Critical Failure"));

        var statusCut = Render<Alert>(parameters => parameters
            .Add(p => p.Type, AlertType.Info)
            .Add(p => p.Message, "Informational note"));

        alertCut.Markup.Should().Contain("role=\"alert\"");
        statusCut.Markup.Should().Contain("role=\"status\"");
    }

    [Fact]
    public void Checkbox_SatisfiesAriaContract()
    {
        var cut = Render<Checkbox>(parameters => parameters
            .Add(p => p.Checked, true)
            .AddChildContent("Accept Terms"));

        var markup = cut.Markup;
        markup.Should().Contain("type=\"checkbox\"");
        markup.Should().Contain("checked");
        markup.Should().NotContain("aria-checked");
    }

    [Fact]
    public void Switch_SatisfiesAriaContract()
    {
        var cut = Render<Switch>(parameters => parameters
            .Add(p => p.Checked, true));

        var markup = cut.Markup;
        markup.Should().Contain("role=\"switch\"");
        markup.Should().Contain("aria-checked");
    }

    [Fact]
    public void CheckableTag_SatisfiesAriaContract()
    {
        var cut = Render<CheckableTag>(parameters => parameters
            .Add(p => p.Checked, true)
            .AddChildContent("Tag Filter"));

        var tag = cut.Find("[role='checkbox']");
        tag.GetAttribute("aria-checked").Should().Be("true");
        tag.GetAttribute("tabindex").Should().Be("0");
    }

    [Fact]
    public void PageHeader_SatisfiesAriaContract()
    {
        var cut = Render<PageHeader>(parameters => parameters
            .Add(p => p.Title, "Settings")
            .Add(p => p.ShowBack, true));

        var backButton = cut.Find("button.tento-page-header-back");
        backButton.GetAttribute("aria-label").Should().Be("Back");
        backButton.ClassName.Should().Contain("focus-visible:ring-2");
    }

    [Fact]
    public void SpaceCompact_SatisfiesAriaContract()
    {
        var cut = Render<SpaceCompact>(parameters => parameters
            .AddChildContent(builder =>
            {
                builder.OpenComponent<Button>(0);
                builder.AddAttribute(1, "ChildContent", (RenderFragment)(b => b.AddContent(2, "Submit")));
                builder.CloseComponent();
            }));

        var compact = cut.Find(".tento-space-compact");
        compact.Should().NotBeNull();
        cut.Find("button").TextContent.Should().Contain("Submit");
    }

    [Fact]
    public void Masonry_SatisfiesAriaContract()
    {
        var cut = Render<Masonry>(parameters => parameters
            .Add(p => p.Columns, 3)
            .AddChildContent("<div>Masonry Item</div>"));

        var masonry = cut.Find(".tento-masonry");
        masonry.GetAttribute("style").Should().Contain("--tento-masonry-cols: 3");
        masonry.TextContent.Should().Contain("Masonry Item");
    }

    [Fact]
    public void StatisticCountdown_SatisfiesAriaContract()
    {
        var cut = Render<StatisticCountdown>(parameters => parameters
            .Add(p => p.Title, "Sale Ends")
            .Add(p => p.Value, DateTimeOffset.UtcNow.AddMinutes(5)));

        var root = cut.Find(".tento-statistic-countdown");
        root.TextContent.Should().Contain("Sale Ends");
        cut.Find(".tento-statistic-content").ClassName.Should().Contain("tabular-nums");
    }

    [Fact]
    public void CardMeta_SatisfiesAriaContract()
    {
        var cut = Render<CardMeta>(parameters => parameters
            .Add(p => p.Title, "Card Title")
            .Add(p => p.Description, "Card Description"));

        var meta = cut.Find(".tento-card-meta");
        meta.TextContent.Should().Contain("Card Title");
        meta.TextContent.Should().Contain("Card Description");
    }

    [Fact]
    public void BadgeRibbon_SatisfiesAriaContract()
    {
        var cut = Render<BadgeRibbon>(parameters => parameters
            .Add(p => p.Text, "New")
            .AddChildContent("<div>Card Content</div>"));

        cut.Find(".tento-badge-ribbon-wrapper").Should().NotBeNull();
        cut.Find(".tento-badge-ribbon").TextContent.Should().Contain("New");
    }
}
