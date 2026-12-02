using DatePicker = TentoUI.DatePicker<System.DateTime?>;

namespace TentoUI.Tests.Theming;

public class TentoLocaleTests : BunitContext
{
    public TentoLocaleTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    private sealed record SampleRow(string Name);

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
    public void Modal_InheritsEsES_AndExplicitOverrideAndEmptyStringHidingWork()
    {
        var cut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.EsES)
            .AddChildContent<Modal>(m => m
                .Add(x => x.Visible, true)
                .Add(x => x.Title, "Confirm")));

        cut.Find(".tento-modal-cancel").TextContent.Trim().Should().Be("Cancelar");
        cut.Markup.Should().Contain("Aceptar");

        var overrideCut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.EsES)
            .AddChildContent<Modal>(m => m
                .Add(x => x.Visible, true)
                .Add(x => x.OkText, "Save Now")
                .Add(x => x.CancelText, "Dismiss")));

        overrideCut.Find(".tento-modal-cancel").TextContent.Trim().Should().Be("Dismiss");
        overrideCut.Markup.Should().Contain("Save Now");

        var hiddenOkCut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.EsES)
            .AddChildContent<Modal>(m => m
                .Add(x => x.Visible, true)
                .Add(x => x.OkText, "")));

        hiddenOkCut.Markup.Should().NotContain("Aceptar");
        hiddenOkCut.Find(".tento-modal-cancel").TextContent.Trim().Should().Be("Cancelar");
    }

    [Fact]
    public void Popconfirm_InheritsDeDE_AndRespectsExplicitOverrides()
    {
        var cut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.DeDE)
            .AddChildContent<Popconfirm>(pc => pc.Add(x => x.Open, true)));

        cut.Find(".tento-popconfirm-title").TextContent.Trim().Should().Be("Sind Sie sicher?");
        cut.Find(".tento-popconfirm-ok").TextContent.Trim().Should().Be("Ja");
        cut.Find(".tento-popconfirm-cancel").TextContent.Trim().Should().Be("Nein");

        var overrideCut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.DeDE)
            .AddChildContent<Popconfirm>(pc => pc
                .Add(x => x.Open, true)
                .Add(x => x.Title, "Delete item?")
                .Add(x => x.OkText, "Delete")));

        overrideCut.Find(".tento-popconfirm-title").TextContent.Trim().Should().Be("Delete item?");
        overrideCut.Find(".tento-popconfirm-ok").TextContent.Trim().Should().Be("Delete");
        overrideCut.Find(".tento-popconfirm-cancel").TextContent.Trim().Should().Be("Nein");
    }

    [Fact]
    public void DatePicker_InheritsFrFR_AndRespectsExplicitPlaceholder()
    {
        var cut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.FrFR)
            .AddChildContent<DatePicker>());

        cut.Find("input").GetAttribute("placeholder").Should().Be("Sélectionner une date");

        cut.Find(".tento-datepicker > div").Click();
        cut.Find(".tento-datepicker-popover").TextContent.Should().Contain("Aujourd'hui");

        var overrideCut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.FrFR)
            .AddChildContent<DatePicker>(dp => dp.Add(x => x.Placeholder, "Pick a day")));

        overrideCut.Find("input").GetAttribute("placeholder").Should().Be("Pick a day");
    }

    [Fact]
    public void Pagination_InheritsDeDE_ViaTentoConfigProvider()
    {
        var cut = Render<TentoConfigProvider>(p => p
            .Add(x => x.Locale, TentoLocale.DeDE)
            .AddChildContent<Pagination>(pg => pg
                .Add(x => x.TotalItems, 50)
                .Add(x => x.ShowSizeChanger, true)
                .Add(x => x.ShowQuickJumper, true)));

        cut.Find(".tento-pagination-total").TextContent.Trim().Should().Be("Gesamt 50 Einträge");
        cut.Find(".tento-pagination-size-changer option").TextContent.Trim().Should().Be("10 / Seite");
        cut.Find(".tento-pagination-jumper span").TextContent.Trim().Should().Be("Gehe zu");
    }

    [Fact]
    public void Table_InheritsEsES_AndRespectsExplicitEmptyText()
    {
        var cut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.EsES)
            .AddChildContent<Table<SampleRow>>(t => t
                .Add(x => x.DataSource, Array.Empty<SampleRow>())
                .Add(x => x.RowSelection, RowSelectionMode.Multiple)));

        cut.Find("tbody td").TextContent.Trim().Should().Be("Sin datos");
        cut.Find("thead input[type='checkbox']").GetAttribute("aria-label").Should().Be("Seleccionar todo");

        var overrideCut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.EsES)
            .AddChildContent<Table<SampleRow>>(t => t
                .Add(x => x.DataSource, Array.Empty<SampleRow>())
                .Add(x => x.EmptyText, "Custom empty")));

        overrideCut.Find("tbody td").TextContent.Trim().Should().Be("Custom empty");
    }

    [Fact]
    public void BuiltInPresets_EnUS_DeDE_FrFR_EsES_PlPL_AreAllPopulated()
    {
        var presets = new[] { TentoLocale.EnUS, TentoLocale.DeDE, TentoLocale.FrFR, TentoLocale.EsES, TentoLocale.PlPL };

        foreach (var preset in presets)
        {
            preset.Table.EmptyText.Should().NotBeNullOrWhiteSpace();
            preset.Table.SelectAllText.Should().NotBeNullOrWhiteSpace();
            preset.Pagination.ItemsPerPageText.Should().NotBeNullOrWhiteSpace();
            preset.Pagination.TotalText.Should().NotBeNullOrWhiteSpace();
            preset.Pagination.JumpToText.Should().NotBeNullOrWhiteSpace();
            preset.DatePicker.Placeholder.Should().NotBeNullOrWhiteSpace();
            preset.DatePicker.TodayText.Should().NotBeNullOrWhiteSpace();
            preset.DatePicker.CultureName.Should().NotBeNullOrWhiteSpace();
            preset.Empty.Description.Should().NotBeNullOrWhiteSpace();
            preset.Popconfirm.Title.Should().NotBeNullOrWhiteSpace();
            preset.Popconfirm.OkText.Should().NotBeNullOrWhiteSpace();
            preset.Popconfirm.CancelText.Should().NotBeNullOrWhiteSpace();
            preset.Modal.OkText.Should().NotBeNullOrWhiteSpace();
            preset.Modal.CancelText.Should().NotBeNullOrWhiteSpace();
            preset.StepperForm.PreviousText.Should().NotBeNullOrWhiteSpace();
            preset.StepperForm.NextText.Should().NotBeNullOrWhiteSpace();
            preset.StepperForm.SubmitText.Should().NotBeNullOrWhiteSpace();
        }
    }

    [Fact]
    public void DatePicker_InheritsPolishCultureAndDateRangeStrings()
    {
        var cut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.PlPL)
            .AddChildContent<DatePicker>());

        cut.Find("input").GetAttribute("placeholder").Should().Be("Wybierz datę");
        cut.Find(".tento-datepicker > div").Click();
        cut.Find(".tento-datepicker-popover").TextContent.Should().Contain("Dzisiaj");
        cut.Find(".tento-datepicker-popover").TextContent.Should().Contain("pon");
    }

    [Fact]
    public void StepperForm_InheritsDeDE_AndExplicitOverrideWins()
    {
        var cut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.DeDE)
            .AddChildContent<StepperForm<object>>(sf => sf
                .AddChildContent(b =>
                {
                    b.OpenComponent<StepperFormStep>(0);
                    b.AddAttribute(1, "Title", "Step 1");
                    b.AddAttribute(2, "ChildContent", (RenderFragment)(c => c.AddContent(0, "One")));
                    b.CloseComponent();
                    b.OpenComponent<StepperFormStep>(3);
                    b.AddAttribute(4, "Title", "Step 2");
                    b.AddAttribute(5, "ChildContent", (RenderFragment)(c => c.AddContent(0, "Two")));
                    b.CloseComponent();
                })));

        cut.Find(".tento-stepper-footer").TextContent.Should().Contain("Nächster Schritt");

        var overrideCut = Render<TentoLocale>(p => p
            .Add(x => x.Value, TentoLocale.DeDE)
            .AddChildContent<StepperForm<object>>(sf => sf
                .Add(x => x.NextText, "Continue")
                .AddChildContent(b =>
                {
                    b.OpenComponent<StepperFormStep>(0);
                    b.AddAttribute(1, "Title", "Step 1");
                    b.AddAttribute(2, "ChildContent", (RenderFragment)(c => c.AddContent(0, "One")));
                    b.CloseComponent();
                    b.OpenComponent<StepperFormStep>(3);
                    b.AddAttribute(4, "Title", "Step 2");
                    b.AddAttribute(5, "ChildContent", (RenderFragment)(c => c.AddContent(0, "Two")));
                    b.CloseComponent();
                })));

        overrideCut.Find(".tento-stepper-footer").TextContent.Should().Contain("Continue");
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
