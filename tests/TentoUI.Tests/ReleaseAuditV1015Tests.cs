using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace TentoUI.Tests;

public class ReleaseAuditV1015Tests : BunitContext
{
    public ReleaseAuditV1015Tests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddTentoUI();
    }

    [Fact]
    public void Splitter_WithSplitterPanels_RendersEachChildExactlyOnce()
    {
        var initCountA = 0;
        var initCountB = 0;

        var cut = Render<Splitter>(p => p.AddChildContent((RenderFragment)(b =>
        {
            b.OpenComponent<SplitterPanel>(0);
            b.AddAttribute(1, nameof(SplitterPanel.ChildContent), (RenderFragment)(pb =>
            {
                pb.OpenComponent<CountingChild>(0);
                pb.AddAttribute(1, nameof(CountingChild.Label), "Pane-Alpha-Unique");
                pb.AddAttribute(2, nameof(CountingChild.OnInit), (Action)(() => { initCountA++; }));
                pb.CloseComponent();
            }));
            b.CloseComponent();

            b.OpenComponent<SplitterPanel>(2);
            b.AddAttribute(3, nameof(SplitterPanel.ChildContent), (RenderFragment)(pb =>
            {
                pb.OpenComponent<CountingChild>(0);
                pb.AddAttribute(1, nameof(CountingChild.Label), "Pane-Beta-Unique");
                pb.AddAttribute(2, nameof(CountingChild.OnInit), (Action)(() => { initCountB++; }));
                pb.CloseComponent();
            }));
            b.CloseComponent();
        })));

        initCountA.Should().Be(1, "SplitterPanel child A must only be initialized once, not double-rendered");
        initCountB.Should().Be(1, "SplitterPanel child B must only be initialized once, not double-rendered");
        cut.FindAll("[data-counting-child='Pane-Alpha-Unique']").Should().HaveCount(1);
        cut.FindAll("[data-counting-child='Pane-Beta-Unique']").Should().HaveCount(1);
    }

    [Fact]
    public async Task CommandPalette_RegistersCtrlKShortcutOnMount_TogglesAndDisposes()
    {
        var handle = JSInterop.SetupModule(inv => inv.Identifier == "tentoCommandPalette.registerCallback");
        var disposeCall = handle.SetupVoid("dispose");
        disposeCall.SetVoidResult();

        var isOpen = false;
        var cut = Render<CommandPalette>(p => p
            .Add(x => x.Open, isOpen)
            .Add(x => x.OpenChanged, EventCallback.Factory.Create<bool>(this, v => isOpen = v))
            .Add(x => x.Items, new[] { new CommandItem("dash", "Dashboard") }));

        // Shortcut callback should be registered on mount even while closed
        JSInterop.Invocations.Should().Contain(inv => inv.Identifier == "tentoCommandPalette.registerCallback");

        await cut.InvokeAsync(() => cut.Instance.ToggleFromShortcutAsync());
        isOpen.Should().BeTrue();
        cut.FindAll(".tento-command-palette-root").Should().HaveCount(1);

        await cut.InvokeAsync(() => cut.Instance.ToggleFromShortcutAsync());
        isOpen.Should().BeFalse();
        cut.FindAll(".tento-command-palette-root").Should().BeEmpty();

        await ((IAsyncDisposable)cut.Instance).DisposeAsync();
        disposeCall.Invocations.Should().HaveCount(1);
    }

    [Fact]
    public void CommandPalette_EnableShortcutFalse_SkipsGlobalRegistration()
    {
        Render<CommandPalette>(p => p
            .Add(x => x.EnableShortcut, false)
            .Add(x => x.Items, new[] { new CommandItem("dash", "Dashboard") }));

        JSInterop.Invocations.Should().NotContain(inv => inv.Identifier == "tentoCommandPalette.registerCallback");
    }

    [Fact]
    public void MenuGroup_InsideDarkMenu_UsesHighContrastLightLabel()
    {
        var cut = Render<Menu>(p => p
            .Add(x => x.Theme, MenuTheme.Dark)
            .AddChildContent((RenderFragment)(b =>
            {
                b.OpenComponent<MenuGroup>(0);
                b.AddAttribute(1, nameof(MenuGroup.Title), "Operations");
                b.CloseComponent();
            })));

        var groupTitle = cut.Find(".tento-menu-group > div");
        groupTitle.ClassList.Should().Contain("text-slate-300");
        groupTitle.ClassList.Should().NotContain("text-slate-600");
    }

    [Fact]
    public void BreadcrumbItem_Link_IncludesDarkModeContrastClasses()
    {
        var cut = Render<Breadcrumb>(p => p.AddChildContent((RenderFragment)(b =>
        {
            b.OpenComponent<BreadcrumbItem>(0);
            b.AddAttribute(1, nameof(BreadcrumbItem.Href), "/");
            b.AddAttribute(2, nameof(BreadcrumbItem.ChildContent), (RenderFragment)(c => c.AddContent(0, "Ops Dashboard")));
            b.CloseComponent();
        })));

        var anchor = cut.Find("a");
        anchor.ClassList.Should().Contain("text-slate-600");
        anchor.ClassList.Should().Contain("dark:text-slate-300");
    }

    [Fact]
    public async Task Sider_Breakpoint_ObservesMediaQueryAndAutoCollapses()
    {
        var collapsed = false;
        var breakpointEvents = new List<bool>();

        var cut = Render<Sider>(p => p
            .Add(x => x.Breakpoint, Breakpoint.Md)
            .Add(x => x.CollapsedWidth, 0)
            .Add(x => x.Collapsed, collapsed)
            .Add(x => x.CollapsedChanged, EventCallback.Factory.Create<bool>(this, v => collapsed = v))
            .Add(x => x.OnBreakpoint, EventCallback.Factory.Create<bool>(this, b => breakpointEvents.Add(b))));

        JSInterop.Invocations.Should().Contain(inv =>
            inv.Identifier == "tentoMedia.observeMaxWidth" &&
            inv.Arguments.Count >= 1 &&
            Equals(inv.Arguments[0], 768));

        await cut.InvokeAsync(() => cut.Instance.HandleBreakpointChangedAsync(true));
        collapsed.Should().BeTrue();
        breakpointEvents.Should().ContainSingle().Which.Should().BeTrue();

        var aside = cut.Find("aside.tento-sider");
        aside.GetAttribute("style").Should().Contain("width: 0px");
        aside.ClassList.Should().Contain("overflow-hidden");
        aside.ClassList.Should().Contain("border-r-0");
    }

    [Fact]
    public void TentoTheme_OnPrimaryColor_MapsFromDesignTokensAndAutoResolvesContrastForBrightBrands()
    {
        // Default purple keeps white foreground
        var defaultCss = new TentoTheme().ToCssStyle(darkMode: false);
        defaultCss.Should().Contain("--tento-on-primary: #ffffff;");

        // Bright Emerald in dark mode automatically switches --tento-on-primary to dark ink (#0f172a) to maintain >= 4.5:1 contrast
        var emeraldTheme = new TentoTheme();
        emeraldTheme.Dark.PrimaryColor = "#10b981";
        var darkEmeraldCss = emeraldTheme.ToCssStyle(darkMode: true);
        darkEmeraldCss.Should().Contain("--tento-on-primary: #0f172a;");

        // Explicit DesignTokens.OnPrimaryColor flows through ToTentoTheme()
        var designMd = """
            ---
            name: BrightBrand
            colors:
              primary: "#10b981"
              onPrimary: "#052e16"
            ---
            """;
        var parsedTheme = DesignTokensParser.Parse(designMd).ToTentoTheme();
        parsedTheme.OnPrimaryColor.Should().Be("#052e16");
        parsedTheme.ToCssStyle(darkMode: false).Should().Contain("--tento-on-primary: #052e16;");

        // Primary button consumes --tento-on-primary variable
        var btnCut = Render<Button>(p => p.Add(x => x.Type, ButtonType.Primary).AddChildContent("Deploy"));
        btnCut.Find("button").ClassList.Should().Contain("text-[var(--tento-on-primary,#ffffff)]");
    }

    [Fact]
    public void LucideIcons_FullEmbeddedPack_ContainsAllOfficialIconsAndSupportsAliasesAndNotation()
    {
        var allNames = LucideIcons.GetAllIconNames();
        allNames.Count.Should().BeGreaterThanOrEqualTo(2500, "full embedded Lucide pack should provide all official icons");
        LucideIcons.IsFullPackLoaded.Should().BeTrue();

        // Non-core icons from the compressed embedded pack resolve real SVG paths (not fallback data-name placeholder)
        var rocketPath = LucideIcons.GetPath(IconNames.Rocket);
        rocketPath.Should().NotContain("data-name=").And.Contain("<path");

        var alarmPath = LucideIcons.GetPath(IconNames.AlarmClock);
        alarmPath.Should().NotContain("data-name=").And.Contain("<circle");

        var plusCirclePath = LucideIcons.GetPath(IconNames.PlusCircle);
        plusCirclePath.Should().NotContain("data-name=").And.Contain("<circle");

        // PascalCase, kebab-case, and IconNames.* prefix all resolve cleanly
        LucideIcons.ResolveIconName("IconNames.AlarmClock").Should().Be("alarm-clock");
        LucideIcons.ResolveIconName("PlusCircle").Should().Be("circle-plus");
        LucideIcons.GetPath("Accessibility").Should().NotContain("data-name=");
    }

    [Fact]
    public void DxSlotAliases_RenderWithoutNamespaceCollisions()
    {
        var pageHeaderCut = Render<PageHeader>(p => p
            .Add(x => x.Title, "Releases")
            .Add(x => x.BreadcrumbTemplate, (RenderFragment)(b => b.AddContent(0, "Home / Releases"))));
        pageHeaderCut.Find(".tento-page-header-breadcrumb").TextContent.Should().Contain("Home / Releases");

        var menuCut = Render<Menu>(p => p.AddChildContent((RenderFragment)(b =>
        {
            b.OpenComponent<MenuItem>(0);
            b.AddAttribute(1, nameof(MenuItem.Key), "k1");
            b.AddAttribute(2, nameof(MenuItem.Title), "Deploy");
            b.AddAttribute(3, nameof(MenuItem.IconTemplate), (RenderFragment)(ib => ib.AddContent(0, "[icon-slot]")));
            b.CloseComponent();
        })));
        menuCut.Markup.Should().Contain("[icon-slot]");

        var cardMetaCut = Render<CardMeta>(p => p
            .Add(x => x.Title, "API Gateway")
            .Add(x => x.AvatarTemplate, (RenderFragment)(ab => ab.AddContent(0, "[avatar-slot]"))));
        cardMetaCut.Find(".tento-card-meta-avatar").TextContent.Should().Contain("[avatar-slot]");

        var listMetaCut = Render<ListItemMeta>(p => p
            .Add(x => x.Title, "Worker")
            .Add(x => x.AvatarTemplate, (RenderFragment)(ab => ab.AddContent(0, "[list-avatar]"))));
        listMetaCut.Markup.Should().Contain("[list-avatar]");
    }

    [Fact]
    public void Select_SingleTypeParameter_AndDeclarativeSelectOption_WorkWithoutBoilerplate()
    {
        // 1. Simple string list with SimpleSelect<string> (zero ValueProperty/LabelProperty boilerplate)
        string? selectedService = null;
        var listCut = Render<SimpleSelect<string>>(p => p
            .Add(x => x.DataSource, new[] { "Auth", "Billing", "Search" })
            .Add(x => x.Value, selectedService)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string>(this, v => selectedService = v)));

        listCut.Find("[role='combobox']").Click();
        listCut.FindAll("[role='option']").Should().HaveCount(3);
        listCut.Find("[role='option'][data-value='Billing']").Click();
        selectedService.Should().Be("Billing");

        // 2. Declarative <SelectOption> children inside SimpleSelect<string>
        string? selectedEnv = null;
        var optCut = Render<SimpleSelect<string>>(p => p
            .Add(x => x.Value, selectedEnv)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string>(this, v => selectedEnv = v))
            .AddChildContent((RenderFragment)(b =>
            {
                b.OpenComponent<SelectOption<string>>(0);
                b.AddAttribute(1, nameof(SelectOption<string>.Value), "prod");
                b.AddAttribute(2, nameof(SelectOption<string>.Label), "Production");
                b.CloseComponent();

                b.OpenComponent<SelectOption<string>>(3);
                b.AddAttribute(4, nameof(SelectOption<string>.Value), "staging");
                b.AddAttribute(5, nameof(SelectOption<string>.Label), "Staging");
                b.CloseComponent();
            })));

        optCut.Find("[role='combobox']").Click();
        optCut.FindAll("[role='option']").Should().HaveCount(2);
        optCut.Find("[role='option'][data-value='prod']").Click();
        selectedEnv.Should().Be("prod");
    }

    [Fact]
    public void FilterBuilder_OnApplyRules_PreservesOperatorsDuplicateFieldsAndLogicalOperator()
    {
        FilterApplyEventArgs? received = null;
        var rules = new List<FilterRule>
        {
            new() { FieldKey = "Status", Operator = FilterComparisonOperator.Equals, Value = "Failed" },
            new() { FieldKey = "Status", Operator = FilterComparisonOperator.StartsWith, Value = "Roll" }
        };

        var cut = Render<FilterBuilder>(p => p
            .Add(x => x.Rules, rules)
            .Add(x => x.LogicalOperator, FilterLogicalOperator.Or)
            .Add(x => x.OnApplyRules, EventCallback.Factory.Create<FilterApplyEventArgs>(this, args => received = args)));

        cut.FindAll("button").First(b => b.TextContent.Contains("Apply Filters")).Click();

        received.Should().NotBeNull();
        received!.LogicalOperator.Should().Be(FilterLogicalOperator.Or);
        received.Rules.Should().HaveCount(2);
        received.Rules[0].Operator.Should().Be(FilterComparisonOperator.Equals);
        received.Rules[1].Operator.Should().Be(FilterComparisonOperator.StartsWith);
        received.FlatFilters.Should().ContainKey("Status");
    }

    private sealed class CountingChild : ComponentBase
    {
        [Parameter] public string Label { get; set; } = string.Empty;
        [Parameter] public Action? OnInit { get; set; }

        protected override void OnInitialized() => OnInit?.Invoke();

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "div");
            builder.AddAttribute(1, "data-counting-child", Label);
            builder.AddContent(2, Label);
            builder.CloseElement();
        }
    }
}

