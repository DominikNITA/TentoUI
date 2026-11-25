namespace TentoUI.Tests.Theming;

public class TentoLocaleTests : BunitContext
{
    public TentoLocaleTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void Empty_DefaultsToEnglish_WhenNoLocaleCascaded()
    {
        var cut = Render<Empty>();

        cut.Find(".tento-empty-description").TextContent.Trim().Should().Be("No Data");
    }

    [Fact]
    public void Empty_InheritsDeDE_ViaStandaloneTentoLocale()
    {
        var cut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.DeDE)
            .AddChildContent<Empty>());

        cut.Find(".tento-empty-description").TextContent.Trim().Should().Be("Keine Daten");
    }

    [Fact]
    public void Empty_InheritsLocale_ViaTentoConfigProvider()
    {
        var cut = Render<TentoConfigProvider>(p => p
            .Add(x => x.Locale, TentoLocale.FrFR)
            .AddChildContent<Empty>());

        cut.Find(".tento-empty-description").TextContent.Trim().Should().Be("Aucune donnée");
    }

    [Fact]
    public void Empty_ExplicitDescription_OverridesCascadedLocale()
    {
        var cut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.DeDE)
            .AddChildContent<Empty>(e => e.Add(x => x.Description, "Nothing to show")));

        cut.Find(".tento-empty-description").TextContent.Trim().Should().Be("Nothing to show");
    }

    [Fact]
    public void TentoLocale_CustomStrings_ArePreservedAndMergedInNestedProviders()
    {
        var parentLocale = new TentoLocaleOptions
        {
            Empty = new EmptyLocale { Description = "Parent Empty" },
            CustomStrings = new Dictionary<string, string>
            {
                ["greeting"] = "Hello",
                ["farewell"] = "Goodbye"
            }
        };

        var childLocale = new TentoLocaleOptions
        {
            CustomStrings = new Dictionary<string, string>
            {
                ["greeting"] = "Hallo"
            }
        };

        TentoConfigContext? captured = null;

        Render<TentoConfigProvider>(p => p
            .Add(x => x.Locale, parentLocale)
            .AddChildContent<TentoConfigProvider>(nested => nested
                .Add(x => x.Locale, childLocale)
                .AddChildContent<ContextSpy>(spy => spy.Add(x => x.OnContext, ctx => captured = ctx))));

        captured.Should().NotBeNull();
        captured!.Locale.Should().NotBeNull();
        captured.Locale!.Empty.Description.Should().Be("Parent Empty");
        captured.Locale.CustomStrings["greeting"].Should().Be("Hallo");
        captured.Locale.CustomStrings["farewell"].Should().Be("Goodbye");
    }

    private sealed class ContextSpy : ComponentBase
    {
        [CascadingParameter] public TentoConfigContext? Context { get; set; }
        [Parameter] public Action<TentoConfigContext?>? OnContext { get; set; }

        protected override void OnParametersSet()
        {
            OnContext?.Invoke(Context);
        }
    }
}
