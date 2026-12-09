namespace TentoUI.Tests.Theming;

public class ComponentTokensTests : BunitContext
{
    public ComponentTokensTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    private sealed record SampleRow(string Name);

    [Fact]
    public void TentoTheme_DefaultComponentTokens_EmitsZeroComponentCssVariables()
    {
        var theme = new TentoTheme();
        var style = theme.ToCssStyle();

        style.Should().NotContain("--tento-button-");
        style.Should().NotContain("--tento-input-");
        style.Should().NotContain("--tento-table-");
        style.Should().NotContain("--tento-card-");
        style.Should().NotContain("--tento-modal-");
    }

    [Fact]
    public void TentoTheme_ButtonTokenOverride_EmitsOnlyOverriddenButtonVariables()
    {
        var theme = new TentoTheme();
        theme.ComponentTokens.Button.BorderRadius = "9999px";
        theme.ComponentTokens.Button.CustomTokens["shadow"] = "0 4px 12px rgb(0 0 0 / 0.15)";
        theme.ComponentTokens.Button.CustomTokens["--custom-btn-outline"] = "2px solid currentColor";

        var style = theme.ToCssStyle();

        style.Should().Contain("--tento-button-radius: 9999px;");
        style.Should().Contain("--tento-button-shadow: 0 4px 12px rgb(0 0 0 / 0.15);");
        style.Should().Contain("--custom-btn-outline: 2px solid currentColor;");

        // Unset Button properties and unrelated component namespaces must not be emitted
        style.Should().NotContain("--tento-button-height-md");
        style.Should().NotContain("--tento-button-bg");
        style.Should().NotContain("--tento-input-");
        style.Should().NotContain("--tento-table-");
        style.Should().NotContain("--tento-card-");
        style.Should().NotContain("--tento-modal-");
    }

    [Fact]
    public void TentoTheme_AllFiveComponentTokenFamilies_EmitExpectedVariables()
    {
        var theme = new TentoTheme();
        theme.ComponentTokens.Button.BackgroundColor = "#1d4ed8";
        theme.ComponentTokens.Input.BorderRadius = "0.75rem";
        theme.ComponentTokens.Table.HeaderBackgroundColor = "#f1f5f9";
        theme.ComponentTokens.Card.Padding = "2rem";
        theme.ComponentTokens.Modal.Shadow = "0 25px 50px -12px rgb(0 0 0 / 0.25)";

        var style = theme.ToCssStyle();

        style.Should().Contain("--tento-button-bg: #1d4ed8;");
        style.Should().Contain("--tento-input-radius: 0.75rem;");
        style.Should().Contain("--tento-table-header-bg: #f1f5f9;");
        style.Should().Contain("--tento-card-padding: 2rem;");
        style.Should().Contain("--tento-modal-shadow: 0 25px 50px -12px rgb(0 0 0 / 0.25);");
    }

    [Fact]
    public void TentoTheme_MergeOnto_PreservesParentComponentTokensAndAppliesChildOverrides()
    {
        var parent = new TentoTheme();
        parent.ComponentTokens.Button.BorderRadius = "0.5rem";
        parent.ComponentTokens.Button.BackgroundColor = "#0f172a";
        parent.ComponentTokens.Button.CustomTokens["gap"] = "0.5rem";
        parent.ComponentTokens.Card.Padding = "1.5rem";

        var child = new TentoTheme();
        child.ComponentTokens.Button.BorderRadius = "9999px";
        child.ComponentTokens.Button.CustomTokens["shadow"] = "none";
        child.ComponentTokens.Modal.BorderRadius = "1rem";

        var merged = child.MergeOnto(parent);

        merged.ComponentTokens.Button.BorderRadius.Should().Be("9999px");
        merged.ComponentTokens.Button.BackgroundColor.Should().Be("#0f172a");
        merged.ComponentTokens.Button.CustomTokens.Should().ContainKey("gap").WhoseValue.Should().Be("0.5rem");
        merged.ComponentTokens.Button.CustomTokens.Should().ContainKey("shadow").WhoseValue.Should().Be("none");
        merged.ComponentTokens.Card.Padding.Should().Be("1.5rem");
        merged.ComponentTokens.Modal.BorderRadius.Should().Be("1rem");
    }

    [Fact]
    public void CoreComponents_InsideConfigProvider_ConsumeComponentTokenCssVariables()
    {
        var theme = new TentoTheme();
        theme.ComponentTokens.Button.BackgroundColor = "#4f46e5";
        theme.ComponentTokens.Button.BorderRadius = "9999px";
        theme.ComponentTokens.Input.BorderRadius = "0.75rem";
        theme.ComponentTokens.Table.HeaderBackgroundColor = "#eef2ff";
        theme.ComponentTokens.Card.Padding = "1.5rem";
        theme.ComponentTokens.Modal.BorderRadius = "1rem";

        var cut = Render<TentoConfigProvider>(parameters => parameters
            .Add(p => p.Theme, theme)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<Button>(0);
                builder.AddAttribute(1, nameof(Button.Type), ButtonType.Primary);
                builder.AddAttribute(2, nameof(Button.ChildContent), (RenderFragment)(b => b.AddContent(0, "Save")));
                builder.CloseComponent();

                builder.OpenComponent<Input>(10);
                builder.AddAttribute(11, nameof(Input.Placeholder), "Name");
                builder.CloseComponent();

                builder.OpenComponent<Card>(20);
                builder.AddAttribute(21, nameof(Card.Title), "Details");
                builder.AddAttribute(22, nameof(Card.ChildContent), (RenderFragment)(b => b.AddContent(0, "Body")));
                builder.CloseComponent();

                builder.OpenComponent<Table<SampleRow>>(30);
                builder.AddAttribute(31, nameof(Table<SampleRow>.DataSource), new[] { new SampleRow("Alpha") });
                builder.AddAttribute(32, nameof(Table<SampleRow>.Columns), (RenderFragment)(cols =>
                {
                    cols.OpenComponent<Column<SampleRow>>(0);
                    cols.AddAttribute(1, nameof(Column<SampleRow>.Title), "Name");
                    cols.AddAttribute(2, nameof(Column<SampleRow>.Field), nameof(SampleRow.Name));
                    cols.CloseComponent();
                }));
                builder.CloseComponent();

                builder.OpenComponent<Modal>(40);
                builder.AddAttribute(41, nameof(Modal.Visible), true);
                builder.AddAttribute(42, nameof(Modal.Title), "Confirm");
                builder.AddAttribute(43, nameof(Modal.ChildContent), (RenderFragment)(b => b.AddContent(0, "Sure?")));
                builder.CloseComponent();
            }));

        var providerStyle = cut.Find(".tento-config-provider").GetAttribute("style");
        providerStyle.Should().Contain("--tento-button-bg: #4f46e5;");
        providerStyle.Should().Contain("--tento-button-radius: 9999px;");
        providerStyle.Should().Contain("--tento-input-radius: 0.75rem;");
        providerStyle.Should().Contain("--tento-table-header-bg: #eef2ff;");
        providerStyle.Should().Contain("--tento-card-padding: 1.5rem;");
        providerStyle.Should().Contain("--tento-modal-radius: 1rem;");

        var button = cut.Find("button.tento-btn");
        button.GetAttribute("class").Should().Contain("--tento-button-radius");
        button.GetAttribute("style").Should().Contain("background-color: var(--tento-button-bg)");

        var inputWrapper = cut.Find(".tento-input-wrapper");
        inputWrapper.GetAttribute("class").Should().Contain("--tento-input-radius");

        var card = cut.Find(".tento-card");
        card.GetAttribute("class").Should().Contain("--tento-card-bg");
        cut.Find(".tento-card-body").GetAttribute("class").Should().Contain("--tento-card-padding");

        var tableContainer = cut.Find(".tento-table-container");
        tableContainer.GetAttribute("class").Should().Contain("--tento-table-bg");
        cut.Find("thead").GetAttribute("class").Should().Contain("--tento-table-header-bg");

        var modalDialog = cut.Find("[role='dialog'] .tento-animate-scale-in");
        modalDialog.GetAttribute("class").Should().Contain("--tento-modal-radius");
    }

    [Fact]
    public void ButtonComponentToken_BackgroundColor_OnlyAppliesToNonDangerPrimaryButtons()
    {
        var theme = new TentoTheme();
        theme.ComponentTokens.Button.BackgroundColor = "#4f46e5";

        var cut = Render<TentoConfigProvider>(parameters => parameters
            .Add(p => p.Theme, theme)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<Button>(0);
                builder.AddAttribute(1, nameof(Button.Type), ButtonType.Primary);
                builder.AddAttribute(2, nameof(Button.ChildContent), (RenderFragment)(b => b.AddContent(0, "Primary")));
                builder.CloseComponent();

                builder.OpenComponent<Button>(10);
                builder.AddAttribute(11, nameof(Button.Type), ButtonType.Default);
                builder.AddAttribute(12, nameof(Button.ChildContent), (RenderFragment)(b => b.AddContent(0, "Default")));
                builder.CloseComponent();

                builder.OpenComponent<Button>(20);
                builder.AddAttribute(21, nameof(Button.Type), ButtonType.Text);
                builder.AddAttribute(22, nameof(Button.ChildContent), (RenderFragment)(b => b.AddContent(0, "Text")));
                builder.CloseComponent();

                builder.OpenComponent<Button>(30);
                builder.AddAttribute(31, nameof(Button.Type), ButtonType.Primary);
                builder.AddAttribute(32, nameof(Button.Danger), true);
                builder.AddAttribute(33, nameof(Button.ChildContent), (RenderFragment)(b => b.AddContent(0, "Danger")));
                builder.CloseComponent();
            }));

        var buttons = cut.FindAll("button.tento-btn");
        buttons[0].GetAttribute("style").Should().Contain("background-color: var(--tento-button-bg)");
        (buttons[1].GetAttribute("style") ?? string.Empty).Should().NotContain("--tento-button-bg");
        (buttons[2].GetAttribute("style") ?? string.Empty).Should().NotContain("--tento-button-bg");
        (buttons[3].GetAttribute("style") ?? string.Empty).Should().NotContain("--tento-button-bg");
    }
}
