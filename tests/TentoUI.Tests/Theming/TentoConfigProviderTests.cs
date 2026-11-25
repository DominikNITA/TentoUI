namespace TentoUI.Tests.Theming;

public class TentoConfigProviderTests : BunitContext
{
    [Fact]
    public void TentoConfigProvider_DefaultsToSystemMode_AndFallsBackDeterministicallyInLooseBunit()
    {
        var cut = Render<TentoConfigProvider>(parameters => parameters
            .AddChildContent("<div>App</div>"));

        var root = cut.Find(".tento-config-provider");
        root.GetAttribute("data-theme").Should().Be("light");
        root.ClassList.Should().NotContain("dark");
        root.GetAttribute("data-density").Should().Be("default");
    }

    [Fact]
    public async Task TentoConfigProvider_SystemMode_ReactsToOnSystemThemeChanged_AndFiresCallback()
    {
        bool? resolvedDark = null;
        var cut = Render<TentoConfigProvider>(parameters => parameters
            .Add(p => p.ThemeMode, ThemeMode.System)
            .Add(p => p.SyncBodyTheme, true)
            .Add(p => p.OnResolvedDarkModeChanged, EventCallback.Factory.Create<bool>(this, val => resolvedDark = val))
            .AddChildContent("<div>App</div>"));

        cut.Find(".tento-config-provider").GetAttribute("data-theme").Should().Be("light");

        await cut.InvokeAsync(() => cut.Instance.OnSystemThemeChanged(true));

        var root = cut.Find(".tento-config-provider");
        root.GetAttribute("data-theme").Should().Be("dark");
        root.ClassList.Should().Contain("dark");
        resolvedDark.Should().BeTrue();
        var syncInvocations = JSInterop.VerifyInvoke("tentoTheme.sync", calledTimes: 2);
        syncInvocations[1].Arguments[0].Should().Be(true);
    }

    [Fact]
    public void TentoConfigProvider_DarkModeShorthand_SetsDarkWhenThemeModeOmitted()
    {
        var cut = Render<TentoConfigProvider>(parameters => parameters
            .Add(p => p.DarkMode, true)
            .AddChildContent("<div>App</div>"));

        var root = cut.Find(".tento-config-provider");
        root.GetAttribute("data-theme").Should().Be("dark");
        root.ClassList.Should().Contain("dark");
    }

    [Fact]
    public void NestedProvider_InheritsUnspecifiedParametersFromParentContext()
    {
        TentoConfigContext? childContext = null;
        var parentTheme = new TentoTheme
        {
            PrimaryColor = "#10b981",
            FontFamily = "'Inter', sans-serif"
        };

        var cut = Render<TentoConfigProvider>(parameters => parameters
            .Add(p => p.Theme, parentTheme)
            .Add(p => p.ThemeMode, ThemeMode.Dark)
            .Add(p => p.ComponentSize, ComponentSize.Small)
            .Add(p => p.Direction, Direction.Rtl)
            .Add(p => p.DensityMode, DensityMode.Compact)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<TentoConfigProvider>(0);
                builder.AddAttribute(1, "Class", "nested-provider");
                builder.AddAttribute(2, "ChildContent", (RenderFragment)(inner =>
                {
                    inner.OpenComponent<ContextProbe>(0);
                    inner.AddAttribute(1, "OnContext", (Action<TentoConfigContext?>)(ctx => childContext = ctx));
                    inner.CloseComponent();
                }));
                builder.CloseComponent();
            }));

        var nested = cut.Find(".nested-provider");
        nested.GetAttribute("data-theme").Should().Be("dark");
        nested.GetAttribute("data-density").Should().Be("compact");
        nested.GetAttribute("dir").Should().Be("rtl");
        nested.GetAttribute("style").Should().Contain("--tento-primary-500: #10b981;");

        childContext.Should().NotBeNull();
        childContext!.DarkMode.Should().BeTrue();
        childContext.ThemeMode.Should().Be(ThemeMode.Dark);
        childContext.ComponentSize.Should().Be(ComponentSize.Small);
        childContext.Direction.Should().Be(Direction.Rtl);
        childContext.DensityMode.Should().Be(DensityMode.Compact);
        childContext.Theme.FontFamily.Should().Be("'Inter', sans-serif");
    }

    [Fact]
    public void NestedProvider_MergesExplicitThemeOntoParentWithoutOverwritingUnspecifiedTokens()
    {
        var parentTheme = new TentoTheme
        {
            PrimaryColor = "#2563eb",
            AppBgColor = "#f0f9ff",
            FontFamily = "'Plus Jakarta Sans', sans-serif"
        };

        var childTheme = new TentoTheme
        {
            PrimaryColor = "#ec4899"
        };

        var cut = Render<TentoConfigProvider>(parameters => parameters
            .Add(p => p.Theme, parentTheme)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<TentoConfigProvider>(0);
                builder.AddAttribute(1, "Class", "nested-provider");
                builder.AddAttribute(2, "Theme", childTheme);
                builder.AddAttribute(3, "ChildContent", (RenderFragment)(inner => inner.AddContent(0, "Child")));
                builder.CloseComponent();
            }));

        var nestedStyle = cut.Find(".nested-provider").GetAttribute("style");
        nestedStyle.Should().Contain("--tento-primary-500: #ec4899;");
        nestedStyle.Should().Contain("--tento-bg-app: #f0f9ff;");
        nestedStyle.Should().Contain("--tento-font-family: 'Plus Jakarta Sans', sans-serif;");
    }

    [Fact]
    public void NestedProvider_LightOverrideInsideDarkParent_SetsLightAndDoesNotSyncBodyByDefault()
    {
        var cut = Render<TentoConfigProvider>(parameters => parameters
            .Add(p => p.ThemeMode, ThemeMode.Dark)
            .Add(p => p.SyncBodyTheme, false)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<TentoConfigProvider>(0);
                builder.AddAttribute(1, "Class", "nested-light");
                builder.AddAttribute(2, "ThemeMode", ThemeMode.Light);
                builder.AddAttribute(3, "ChildContent", (RenderFragment)(inner => inner.AddContent(0, "Light Card")));
                builder.CloseComponent();
            }));

        var nested = cut.Find(".nested-light");
        nested.GetAttribute("data-theme").Should().Be("light");
        nested.ClassList.Should().NotContain("dark");
        JSInterop.VerifyNotInvoke("tentoTheme.sync");
    }

    [Fact]
    public void TentoConfigProvider_CompactDensity_EmitsDataDensityAndScaledControlVariablesWithoutAlteringFontSize()
    {
        var cut = Render<TentoConfigProvider>(parameters => parameters
            .Add(p => p.DensityMode, DensityMode.Compact)
            .AddChildContent("<div>Compact</div>"));

        var root = cut.Find(".tento-config-provider");
        root.GetAttribute("data-density").Should().Be("compact");

        var style = root.GetAttribute("style");
        style.Should().Contain("--tento-control-height-sm: 1.5rem;");
        style.Should().Contain("--tento-control-height-md: 1.75rem;");
        style.Should().Contain("--tento-control-height-lg: 2rem;");
        style.Should().Contain("--tento-control-padding-x-sm: 0.5rem;");
        style.Should().Contain("--tento-control-padding-x-md: 0.625rem;");
        style.Should().Contain("--tento-control-padding-x-lg: 0.875rem;");
        style.Should().Contain("--tento-control-gap: 0.375rem;");
        style.Should().Contain("--tento-font-size-md: 0.875rem;");
    }

    private sealed class ContextProbe : ComponentBase
    {
        [CascadingParameter] public TentoConfigContext? ConfigContext { get; set; }
        [Parameter] public Action<TentoConfigContext?>? OnContext { get; set; }

        protected override void OnParametersSet()
        {
            OnContext?.Invoke(ConfigContext);
        }
    }
}
