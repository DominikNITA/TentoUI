namespace TentoUI.Tests.Theming;

public class ThemeTests : BunitContext
{
    [Fact]
    public void TentoTheme_GeneratesAll13CoreCssTokens()
    {
        var theme = new TentoTheme();
        var style = theme.ToStyleString();

        var expectedTokens = new[]
        {
            "--tento-bg-app",
            "--tento-bg-surface",
            "--tento-bg-subtle",
            "--tento-text-base",
            "--tento-text-muted",
            "--tento-border-base",
            "--tento-primary-500",
            "--tento-primary-600",
            "--tento-success",
            "--tento-warning",
            "--tento-error",
            "--tento-info",
            "--tento-radius-md"
        };

        foreach (var token in expectedTokens)
        {
            style.Should().Contain(token, $"Token {token} must be present in theme style string");
        }
    }

    [Fact]
    public void TentoTheme_DarkMode_EmitsDarkPalette()
    {
        var theme = new TentoTheme { DarkMode = true };
        var style = theme.ToStyleString();

        style.Should().Contain("--tento-bg-app: #090d16;");
        style.Should().Contain("--tento-bg-surface: #111827;");
        style.Should().Contain("--tento-text-base: #f9fafb;");
        style.Should().Contain("--tento-text-inverse: #111827;");
    }

    [Fact]
    public void TentoTheme_CustomColorsAndRadius_OverridesDefaults()
    {
        var theme = new TentoTheme
        {
            PrimaryColor = "#8b5cf6",
            BorderRadius = "1rem"
        };
        var style = theme.ToStyleString();

        style.Should().Contain("--tento-primary-500: #8b5cf6;");
        style.Should().Contain("--tento-radius-md: 1rem;");
    }

    [Fact]
    public void TentoTheme_PrimaryColor_AutoDerivesPrimaryHoverColor_WhenHoverNotExplicitlySet()
    {
        var theme = new TentoTheme
        {
            PrimaryColor = "#58cc02"
        };
        var style = theme.ToStyleString();

        style.Should().Contain("--tento-primary-500: #58cc02;");
        style.Should().Contain("--tento-primary-600: color-mix(in srgb, #58cc02 88%, black);");
        style.Should().NotContain("--tento-primary-600: #2563eb;");
    }

    [Fact]
    public void TentoTheme_PrimaryHoverColor_HonorsExplicitOverride()
    {
        var theme = new TentoTheme
        {
            PrimaryColor = "#58cc02",
            PrimaryHoverColor = "#46a302"
        };
        var style = theme.ToStyleString();

        style.Should().Contain("--tento-primary-500: #58cc02;");
        style.Should().Contain("--tento-primary-600: #46a302;");
    }

    [Fact]
    public void TentoConfigProvider_EmitsRootContainerWithThemeAttributes()
    {
        var cut = Render<TentoConfigProvider>(parameters => parameters
            .Add(p => p.DarkMode, true)
            .Add(p => p.Theme, new TentoTheme { PrimaryColor = "#ec4899" })
            .AddChildContent("<div>App Content</div>"));

        var root = cut.Find("div");
        root.GetAttribute("data-theme").Should().Be("dark");
        root.ClassList.Should().Contain("dark");
        root.GetAttribute("style").Should().Contain("--tento-primary-500: #ec4899;");
        root.InnerHtml.Should().Contain("App Content");
    }

    [Fact]
    public void TentoConfigProvider_UsesInjectedThemeFromDI_WhenThemeParameterNotProvided()
    {
        Services.AddTentoUI(theme =>
        {
            theme.PrimaryColor = "#58cc02";
            theme.AppBgColor = "#ddf4ff";
            theme.BaseTextColor = "#3c3c3c";
            theme.BorderRadius = "16px";
            theme.FontFamily = "duolingo-sans, sans-serif";
        });

        var cut = Render<TentoConfigProvider>(parameters => parameters
            .AddChildContent("<span>Content</span>"));

        var root = cut.Find("div");
        var style = root.GetAttribute("style");

        style.Should().Contain("--tento-primary-500: #58cc02;");
        style.Should().Contain("--tento-bg-app: #ddf4ff;");
        style.Should().Contain("--tento-text-base: #3c3c3c;");
        style.Should().Contain("--tento-radius-md: 16px;");
        style.Should().Contain("--tento-font-family: duolingo-sans, sans-serif;");
    }

    [Fact]
    public void TentoConfigProvider_ExplicitThemeParameter_OverridesInjectedThemeFromDI()
    {
        Services.AddTentoUI(theme =>
        {
            theme.PrimaryColor = "#58cc02";
        });

        var cut = Render<TentoConfigProvider>(parameters => parameters
            .Add(p => p.Theme, new TentoTheme { PrimaryColor = "#ff0000" })
            .AddChildContent("<span>Overridden</span>"));

        var root = cut.Find("div");
        var style = root.GetAttribute("style");

        style.Should().Contain("--tento-primary-500: #ff0000;");
        style.Should().NotContain("--tento-primary-500: #58cc02;");
    }

    [Fact]
    public void CssBuilder_MergesAndConditionsClassesAccurately()
    {
        var builder = new CssBuilder("base-class")
            .AddClass("active", true)
            .AddClass("hidden", false)
            .AddClass("custom-class");

        builder.Build().Should().Be("base-class active custom-class");
    }

    [Fact]
    public void StyleBuilder_BuildsInlineCssProperties()
    {
        var style = new StyleBuilder()
            .AddStyle("color", "red", true)
            .AddStyle("display", "none", false)
            .AddRaw("font-size: 14px;")
            .Build();

        style.Should().Contain("color: red;");
        style.Should().NotContain("display: none;");
        style.Should().Contain("font-size: 14px;");
    }

    [Fact]
    public void TentoTheme_GeneratesExpandedScaleAndSemanticTokens()
    {
        var theme = new TentoTheme();
        var style = theme.ToCssStyle();

        var expectedTokens = new[]
        {
            "--tento-bg-surface-elevated: #ffffff;",
            "--tento-border-subtle: #f1f5f9;",
            "--tento-text-inverse: #ffffff;",
            "--tento-radius-xs: 0.125rem;",
            "--tento-radius-sm: 0.25rem;",
            "--tento-radius-md: 0.375rem;",
            "--tento-radius-lg: 0.5rem;",
            "--tento-radius-xl: 0.75rem;",
            "--tento-radius-full: 9999px;",
            "--tento-shadow-xs:",
            "--tento-shadow-sm:",
            "--tento-shadow-md:",
            "--tento-shadow-lg:",
            "--tento-control-height-sm: 1.75rem;",
            "--tento-control-height-md: 2.25rem;",
            "--tento-control-height-lg: 2.75rem;",
            "--tento-control-padding-x-sm: 0.625rem;",
            "--tento-control-padding-x-md: 0.875rem;",
            "--tento-control-padding-x-lg: 1.125rem;",
            "--tento-font-size-xs: 0.75rem;",
            "--tento-font-size-sm: 0.875rem;",
            "--tento-font-size-md: 0.875rem;",
            "--tento-font-size-lg: 1.25rem;",
            "--tento-font-size-xl: 1.75rem;",
            "--tento-motion-duration-fast: 150ms;",
            "--tento-motion-duration-normal: 200ms;",
            "--tento-motion-duration-slow: 300ms;",
            "--tento-motion-easing: cubic-bezier(0.16, 1, 0.3, 1);"
        };

        foreach (var token in expectedTokens)
        {
            style.Should().Contain(token, $"Expanded token '{token}' must be present in theme style string");
        }
    }

    [Fact]
    public void TentoTheme_DarkMode_AppliesDarkShadowAndSurfaceOverrides_WithLightFallbackWhenNull()
    {
        var themeWithOverrides = new TentoTheme
        {
            ElevatedSurfaceBgColor = "#fafafa",
            SubtleBorderColor = "#e5e7eb",
            ShadowXs = "0 1px 1px rgb(0 0 0 / 0.05)",
            ShadowSm = "0 1px 2px rgb(0 0 0 / 0.1)",
            ShadowMd = "0 4px 6px rgb(0 0 0 / 0.1)",
            ShadowLg = "0 10px 15px rgb(0 0 0 / 0.1)",
            Dark = new DarkThemeOptions
            {
                ElevatedSurfaceBgColor = "#1f2937",
                SubtleBorderColor = "#374151",
                ShadowXs = "0 1px 1px rgb(0 0 0 / 0.3)",
                ShadowSm = "0 1px 2px rgb(0 0 0 / 0.4)",
                ShadowMd = "0 4px 6px rgb(0 0 0 / 0.5)",
                ShadowLg = "0 10px 15px rgb(0 0 0 / 0.6)"
            }
        };

        var darkStyle = themeWithOverrides.ToCssStyle(darkMode: true);
        darkStyle.Should().Contain("--tento-bg-surface-elevated: #1f2937;");
        darkStyle.Should().Contain("--tento-border-subtle: #374151;");
        darkStyle.Should().Contain("--tento-shadow-xs: 0 1px 1px rgb(0 0 0 / 0.3);");
        darkStyle.Should().Contain("--tento-shadow-sm: 0 1px 2px rgb(0 0 0 / 0.4);");
        darkStyle.Should().Contain("--tento-shadow-md: 0 4px 6px rgb(0 0 0 / 0.5);");
        darkStyle.Should().Contain("--tento-shadow-lg: 0 10px 15px rgb(0 0 0 / 0.6);");

        var themeWithoutDarkOverrides = new TentoTheme
        {
            ElevatedSurfaceBgColor = "#fafafa",
            SubtleBorderColor = "#e5e7eb",
            ShadowXs = "0 1px 1px rgb(0 0 0 / 0.05)",
            Dark = new DarkThemeOptions
            {
                BaseTextColor = "#e2e8f0"
            }
        };

        var fallbackDarkStyle = themeWithoutDarkOverrides.ToCssStyle(darkMode: true);
        fallbackDarkStyle.Should().Contain("--tento-bg-surface-elevated: #1f2937;");
        fallbackDarkStyle.Should().Contain("--tento-bg-elevated: #1f2937;");
        fallbackDarkStyle.Should().Contain("--tento-border-subtle: #374151;");
        fallbackDarkStyle.Should().Contain("--tento-shadow-xs: 0 1px 2px 0 rgb(0 0 0 / 0.35);");
        fallbackDarkStyle.Should().Contain("--tento-text-inverse: #111827;");
        fallbackDarkStyle.Should().NotContain("--tento-bg-surface-elevated: #ffffff;");
        fallbackDarkStyle.Should().NotContain("--tento-border-subtle: #f1f5f9;");
    }
}
