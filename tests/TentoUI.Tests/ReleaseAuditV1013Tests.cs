using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Xml.Linq;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using TentoUI.Docs.Services;

namespace TentoUI.Tests;

public class ReleaseAuditV1013Tests : BunitContext
{
    public ReleaseAuditV1013Tests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddTentoUI();
    }

    [Fact]
    public void AllExportedComponents_SmokeRender_WithoutExceptions()
    {
        var assembly = typeof(Button).Assembly;
        var componentTypes = assembly.GetExportedTypes()
            .Where(t => typeof(IComponent).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface)
            .OrderBy(t => t.Name)
            .ToList();

        componentTypes.Count.Should().BeGreaterThanOrEqualTo(140);

        var failures = new List<string>();
        foreach (var rawType in componentTypes)
        {
            var concreteType = rawType;
            if (rawType.IsGenericTypeDefinition)
            {
                var args = rawType.GetGenericArguments()
                    .Select(a =>
                    {
                        var constraints = a.GetGenericParameterConstraints();
                        if (constraints.Any(c => c == typeof(ValueType)))
                            return typeof(int);
                        if (rawType.Name.StartsWith("Date", StringComparison.Ordinal))
                            return typeof(DateTime?);
                        return typeof(string);
                    })
                    .ToArray();
                concreteType = rawType.MakeGenericType(args);
            }

            try
            {
                Render(builder =>
                {
                    builder.OpenComponent(0, concreteType);
                    builder.CloseComponent();
                });
            }
            catch (Exception ex)
            {
                failures.Add($"{rawType.Name}: {ex.GetType().Name} - {ex.Message}");
            }
        }

        failures.Should().BeEmpty("all exported components should render safely on default parameters");
    }

    [Fact]
    public void XmlDocumentation_CoversAllExportedComponentsAndParameters()
    {
        var asm = typeof(Button).Assembly;
        var xmlPath = Path.ChangeExtension(asm.Location, ".xml");
        File.Exists(xmlPath).Should().BeTrue($"XML documentation file must exist at {xmlPath}");

        var doc = XDocument.Load(xmlPath);
        var documented = doc.Descendants("member")
            .Where(m => m.Attribute("name") is not null && !string.IsNullOrWhiteSpace(m.Element("summary")?.Value))
            .Select(m => m.Attribute("name")!.Value)
            .ToHashSet(StringComparer.Ordinal);

        var componentTypes = asm.GetExportedTypes()
            .Where(t => typeof(IComponent).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface)
            .ToList();

        var missingTypes = new List<string>();
        var missingParams = new List<string>();

        foreach (var t in componentTypes)
        {
            var typeKey = $"T:{t.FullName}";
            if (!documented.Contains(typeKey))
                missingTypes.Add(typeKey);

            foreach (var p in t.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (p.GetCustomAttribute<ParameterAttribute>() is null)
                    continue;

                var propKey = $"P:{t.FullName}.{p.Name}";
                if (!documented.Contains(propKey))
                    missingParams.Add(propKey);
            }
        }

        missingTypes.Should().BeEmpty("every exported component should have an XML <summary>");
        missingParams.Should().BeEmpty("every declared [Parameter] property should have an XML <summary>");
    }

    [Fact]
    public void AllBuiltInLocalePresets_HaveZeroMissingStrings()
    {
        var presets = new (string Name, TentoLocaleOptions Options)[]
        {
            ("EnUS", TentoLocale.EnUS),
            ("DeDE", TentoLocale.DeDE),
            ("FrFR", TentoLocale.FrFR),
            ("EsES", TentoLocale.EsES),
            ("PlPL", TentoLocale.PlPL)
        };

        var missing = new List<string>();
        foreach (var (presetName, options) in presets)
        {
            foreach (var sectionProp in typeof(TentoLocaleOptions).GetProperties())
            {
                if (sectionProp.PropertyType == typeof(Dictionary<string, string>))
                    continue;

                var sectionVal = sectionProp.GetValue(options);
                sectionVal.Should().NotBeNull($"{presetName}.{sectionProp.Name} must be populated");

                foreach (var strProp in sectionProp.PropertyType.GetProperties())
                {
                    if (strProp.PropertyType != typeof(string))
                        continue;

                    var val = strProp.GetValue(sectionVal) as string;
                    if (string.IsNullOrWhiteSpace(val))
                        missing.Add($"{presetName}.{sectionProp.Name}.{strProp.Name}");
                }
            }
        }

        missing.Should().BeEmpty("every built-in locale preset must populate all localization keys");
    }

    [Fact]
    public void TentoLocale_FromCulture_And_FromStringLocalizer_WorkCorrectly()
    {
        TentoLocale.FromCulture(CultureInfo.GetCultureInfo("pl-PL")).Modal.CancelText.Should().Be("Anuluj");
        TentoLocale.FromCulture(CultureInfo.GetCultureInfo("de-DE")).DateRangePicker.Last7DaysText.Should().Be("Letzte 7 Tage");
        TentoLocale.FromCulture(CultureInfo.GetCultureInfo("fr-FR")).DatePicker.ApplyText.Should().Be("Terminé");
        TentoLocale.FromCulture(CultureInfo.GetCultureInfo("es-ES")).DateRangePicker.TodayText.Should().Be("Hoy");
        TentoLocale.FromCulture(CultureInfo.GetCultureInfo("ja-JP")).Modal.CancelText.Should().Be("Cancel");

        var localizer = new DictionaryStringLocalizer(new Dictionary<string, string>
        {
            ["TentoUI.Modal.OkText"] = "Confirmar",
            ["TentoUI.CopyButton.CopyText"] = "Kopiuj tekst"
        });

        var fromLocalizer = TentoLocaleOptions.FromStringLocalizer(localizer, TentoLocale.PlPL);
        fromLocalizer.Modal.OkText.Should().Be("Confirmar");
        fromLocalizer.Modal.CancelText.Should().Be("Anuluj");
        fromLocalizer.CopyButton.CopyText.Should().Be("Kopiuj tekst");
    }

    [Fact]
    public void PlPL_Locale_LocalizesExpandedComponents_WithoutEnglishLeaks()
    {
        var cut = Render<TentoConfigProvider>(p => p
            .Add(x => x.Locale, TentoLocale.PlPL)
            .AddChildContent(b =>
            {
                b.OpenComponent<Calendar>(0);
                b.CloseComponent();

                b.OpenComponent<Transfer>(10);
                b.CloseComponent();

                b.OpenComponent<TimePicker>(20);
                b.CloseComponent();

                b.OpenComponent<CronBuilder>(30);
                b.CloseComponent();

                b.OpenComponent<FilterBuilder>(40);
                b.CloseComponent();

                b.OpenComponent<CopyButton>(50);
                b.AddAttribute(51, nameof(CopyButton.Text), "abc");
                b.CloseComponent();

                b.OpenComponent<PromptInput>(60);
                b.CloseComponent();

                b.OpenComponent<SignaturePad>(70);
                b.CloseComponent();

                b.OpenComponent<MarkdownEditor>(80);
                b.CloseComponent();

                b.OpenComponent<DiffViewer>(90);
                b.AddAttribute(91, nameof(DiffViewer.OldText), "a");
                b.AddAttribute(92, nameof(DiffViewer.NewText), "b");
                b.CloseComponent();

                b.OpenComponent<QRCode>(100);
                b.AddAttribute(101, nameof(QRCode.Value), "https://tentoui.dev");
                b.AddAttribute(102, nameof(QRCode.Status), QRCodeStatus.Expired);
                b.CloseComponent();
            }));

        var markup = cut.Markup;
        markup.Should().Contain("Dzisiaj");
        markup.Should().Contain("Źródło");
        markup.Should().Contain("Cel");
        markup.Should().Contain("Wybierz godzinę");
        markup.Should().Contain("Codziennie");
        markup.Should().Contain("Dodaj warunek");
        markup.Should().Contain("Kopiuj");
        markup.Should().Contain("Wyślij");
        markup.Should().Contain("Wyczyść");
        markup.Should().Contain("Podgląd");
        markup.Should().Contain("Obok siebie");
        markup.Should().Contain("Kod QR wygasł");
        markup.Should().Contain("Odśwież");
    }

    [Fact]
    public void DesignTokensParser_SupportsRootBorderRadius_BulletList_ProseStitch_AndWarnings()
    {
        const string rootYaml = """
            ---
            name: RootScalar
            borderRadius: "10px"
            primary: "#2563eb"
            unknownCustomKey: "hello"
            ---
            """;

        DesignTokensParser.TryParse(rootYaml, out var rootTokens, out var rootErr, out var rootWarnings).Should().BeTrue(rootErr);
        rootTokens.BorderRadius.Should().Be("10px");
        rootTokens.PrimaryColor.Should().Be("#2563eb");
        rootWarnings.Should().ContainSingle(w => w.Contains("unknownCustomKey"));

        // Exact skill bullet-list format
        const string skillSample = """
            # Visual Design System Tokens

            - **Brand Primary**: `#2563eb` (Blue 600)
            - **Dark Brand Primary**: `#3b82f6` (Blue 500)
            - **Success Color**: `#10b981` (Emerald 500)
            - **Warning Color**: `#f59e0b` (Amber 500)
            - **Error Color**: `#ef4444` (Red 500)
            - **Border Radius**: `8px`
            - **Font Family**: `'Inter', system-ui, sans-serif`
            """;

        DesignTokensParser.TryParse(skillSample, out var skillTokens, out var skillErr, out _).Should().BeTrue(skillErr);
        skillTokens.Name.Should().Be("Visual Design System Tokens");
        skillTokens.PrimaryColor.Should().Be("#2563eb");
        skillTokens.DarkPrimaryColor.Should().Be("#3b82f6");
        skillTokens.SuccessColor.Should().Be("#10b981");
        skillTokens.BorderRadius.Should().Be("8px");
        skillTokens.FontFamily.Should().Be("'Inter', system-ui, sans-serif");

        // Prose / Google Stitch style
        const string stitchProse = """
            # Stitch App Design
            ## Colors
            Primary (#4f46e5)
            Background (#f8fafc)
            ## Dark Mode
            Primary (#818cf8)
            Surface (#0f172a)
            """;

        DesignTokensParser.TryParse(stitchProse, out var stitchTokens, out var stitchErr, out _).Should().BeTrue(stitchErr);
        stitchTokens.PrimaryColor.Should().Be("#4f46e5");
        stitchTokens.BackgroundColor.Should().Be("#f8fafc");
        stitchTokens.DarkPrimaryColor.Should().Be("#818cf8");
        stitchTokens.DarkSurfaceColor.Should().Be("#0f172a");
    }

    [Fact]
    public async Task ModalService_ShowAsync_HostsCustomComponentAndReturnsTypedResult()
    {
        var modalService = Services.GetRequiredService<IModalService>();
        var cut = Render<ModalHost>();

        var dialogTask = modalService.ShowAsync<SampleDialogForm, string>(
            "Edit Profile",
            new Dictionary<string, object?> { ["InitialValue"] = "Dominik" });

        cut.Markup.Should().Contain("Edit Profile");
        cut.Markup.Should().Contain("Hello Dominik");

        cut.Find("button.sample-dialog-save").Click();

        var result = await dialogTask;
        result.Cancelled.Should().BeFalse();
        result.Data.Should().Be("Saved:Dominik");
        modalService.ActiveModals.Should().BeEmpty();
    }

    [Fact]
    public void Button_ProtectedVirtualHandleClickAsync_AllowsSubclassing()
    {
        var intercepted = false;
        var cut = Render<InterceptingButton>(p => p
            .Add(x => x.OnIntercepted, () => intercepted = true)
            .AddChildContent("Save"));

        cut.Find("button").Click();
        intercepted.Should().BeTrue();
    }

    [Fact]
    public void WcagContracts_DarkMenuInLightMode_Select_Voiceform_AudioPlayer_Tabs_Badge_DataGridVirtual()
    {
        // Dark menu inside light mode must render light text (text-slate-200), not dark-on-dark text-slate-700
        var menuCut = Render<Menu>(p => p
            .Add(x => x.Theme, MenuTheme.Dark)
            .AddChildContent(b =>
            {
                b.OpenComponent<MenuItem>(0);
                b.AddAttribute(1, nameof(MenuItem.Key), "home");
                b.AddAttribute(2, nameof(MenuItem.Title), "Home");
                b.CloseComponent();
            }));
        var menuItem = menuCut.Find(".tento-menu-item");
        menuItem.ClassList.Should().Contain("text-slate-200");
        menuItem.ClassList.Should().NotContain("text-slate-700");

        // Select multiple tag dismiss button has aria-label & outer wrapper has no aria-expanded
        var selectCut = Render<Select<string, string>>(p => p
            .Add(x => x.Mode, SelectMode.Multiple)
            .Add(x => x.DataSource, new[] { "Alpha", "Beta" })
            .Add(x => x.Values, new[] { "Alpha" }));
        selectCut.Find(".tento-select").HasAttribute("aria-expanded").Should().BeFalse();
        selectCut.Find(".tento-tag button").GetAttribute("aria-label").Should().Be("Remove Alpha");

        // Voiceform slider has aria-label
        var voiceCut = Render<Voiceform>();
        voiceCut.Find("[role='slider']").GetAttribute("aria-label").Should().NotBeNullOrWhiteSpace();

        // AudioPlayer range inputs have aria-label
        var audioCut = Render<AudioPlayer>();
        audioCut.FindAll("input[type='range']").Should().OnlyContain(el => !string.IsNullOrWhiteSpace(el.GetAttribute("aria-label")));

        // Badge dot has role="status"
        var badgeCut = Render<Badge>(p => p.Add(x => x.Dot, true));
        badgeCut.Find(".tento-badge-dot").GetAttribute("role").Should().Be("status");

        // Tabs closable close button is a sibling <button> with aria-label (not nested inside role="tab")
        var tabsCut = Render<Tabs>(p => p
            .Add(x => x.Type, TabType.EditableCard)
            .AddChildContent(b =>
            {
                b.OpenComponent<TabPane>(0);
                b.AddAttribute(1, nameof(TabPane.Key), "t1");
                b.AddAttribute(2, nameof(TabPane.Tab), "Tab One");
                b.AddAttribute(3, nameof(TabPane.Closable), true);
                b.CloseComponent();
            }));
        var closeBtn = tabsCut.Find("button.tento-tab-close");
        closeBtn.GetAttribute("aria-label").Should().Be("Close Tab One");
        tabsCut.Find("[role='tab']").InnerHtml.Should().NotContain("tento-tab-close");

        // DataGridVirtual scrollable container is keyboard focusable
        var gridCut = Render<DataGridVirtual<string>>(p => p.Add(x => x.DataSource, new[] { "A" }));
        gridCut.Find("[role='region'][tabindex='0']").Should().NotBeNull();
    }

    [Fact]
    public void AiDocsAndSkills_HaveNoStaleOrBrokenReferences_AndListAllExportedComponents()
    {
        var repoRoot = FindRepoRoot();
        var filesToAudit = new[]
        {
            Path.Combine(repoRoot, "README.md"),
            Path.Combine(repoRoot, "src", "TentoUI.Docs", "wwwroot", "llms.txt"),
            Path.Combine(repoRoot, "src", "TentoUI.Docs", "wwwroot", "llms-full.txt"),
            Path.Combine(repoRoot, "src", "TentoUI.Docs", "Pages", "Overview", "AiSetup.razor"),
            Path.Combine(repoRoot, ".skills", "tentoui-components", "SKILL.md"),
            Path.Combine(repoRoot, ".skills", "tentoui-tailwind-setup", "SKILL.md"),
            Path.Combine(repoRoot, ".skills", "tentoui-design-system", "SKILL.md")
        };

        var forbiddenPatterns = new[]
        {
            "<script src=\"_content/TentoUI/tentoui.js\">",
            "TentoTemplate",
            "template-architecture-cqrs",
            "IModalService.OpenAsync<",
            "IsVisible=",
            "slot=\"FooterContent\"",
            "override async Task OnClickAsync()",
            "DarkPrimaryColor"
        };

        foreach (var path in filesToAudit)
        {
            File.Exists(path).Should().BeTrue($"expected file {path}");
            var content = File.ReadAllText(path);
            foreach (var bad in forbiddenPatterns)
            {
                content.Should().NotContain(bad, $"{Path.GetFileName(path)} must not contain broken/stale pattern '{bad}'");
            }
        }

        // Verify llms.txt & llms-full.txt include every exported component name and have no tab-escaped skill names
        var llmsShort = File.ReadAllText(Path.Combine(repoRoot, "src", "TentoUI.Docs", "wwwroot", "llms.txt"));
        llmsShort.Should().Contain("`tentoui-components`");
        llmsShort.Should().Contain("`tentoui-tailwind-setup`");
        llmsShort.Should().Contain("`tentoui-design-system`");
        llmsShort.Should().NotContain("\tentoui-");

        var componentsSkill = File.ReadAllText(Path.Combine(repoRoot, ".skills", "tentoui-components", "SKILL.md"));
        componentsSkill.Should().NotContain("`List<TItem>`");
        componentsSkill.Should().Contain("`ListView<TItem>`");
        componentsSkill.Should().Contain("ShowAsync<TComponent>");

        var llmsFull = File.ReadAllText(Path.Combine(repoRoot, "src", "TentoUI.Docs", "wwwroot", "llms-full.txt"));
        var exportedNames = typeof(Button).Assembly.GetExportedTypes()
            .Where(t => typeof(IComponent).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface)
            .Select(t => t.Name.Split('`')[0])
            .Distinct()
            .ToList();

        var missingFromLlmsShort = exportedNames.Where(name => !llmsShort.Contains(name, StringComparison.Ordinal)).ToList();
        missingFromLlmsShort.Should().BeEmpty("llms.txt must list all exported TentoUI components including aliases");

        var missingFromLlms = exportedNames.Where(name => !llmsFull.Contains(name, StringComparison.Ordinal)).ToList();
        missingFromLlms.Should().BeEmpty("llms-full.txt must list all exported TentoUI components");
    }

    [Fact]
    public async Task VersionService_LoadVersionsAsync_WithRootUri_SelectsLatestManifestVersion()
    {
        var manifestJson = """
            [
              { "version": "1.0.99", "label": "v1.0.99", "path": "/", "isLatest": true },
              { "version": "1.0.14", "label": "v1.0.14", "path": "/v1.0.14/", "isLatest": false },
              { "version": "1.0.11", "label": "v1.0.11", "path": "/v1.0.11/", "isLatest": false }
            ]
            """;

        using var http = new HttpClient(new StubJsonHttpMessageHandler(manifestJson))
        {
            BaseAddress = new Uri("https://dominiknita.github.io/TentoUI/")
        };

        var service = new VersionService();
        await service.LoadVersionsAsync(http, "https://dominiknita.github.io/TentoUI/");

        service.IsLoadedFromManifest.Should().BeTrue();
        service.CurrentVersion.Version.Should().Be("1.0.99");
        service.CurrentVersion.IsLatest.Should().BeTrue();

        // Explicit versioned URI still resolves to that archived version
        service.DetectVersionFromUri("https://dominiknita.github.io/TentoUI/v1.0.11/components/button");
        service.CurrentVersion.Version.Should().Be("1.0.11");

        // Returning to root/unversioned URI resolves back to latest
        service.DetectVersionFromUri("https://dominiknita.github.io/TentoUI/components/button");
        service.CurrentVersion.Version.Should().Be("1.0.99");
    }

    [Fact]
    public void DesignTokensParser_GoogleStitchProse_ExtractsColorsWhenSwatchPrecedesHex_AndToTentoThemeWorks()
    {
        var stitchProse = """
            # Ocean Finance Design System

            ## Color Palette
            - **Deep Ocean Blue** (`#1e3a8a`) - Primary brand accent
            - **Pure Snow** (`#f8fafc`) - Page background
            - **Obsidian Ink** (`#0f172a`) - Primary text color
            - **Cool Slate** (`#64748b`) - Muted secondary text
            - **Emerald Leaf** (`#10b981`) - Success state

            ## Typography & Shape
            - **Font Family**: `'Plus Jakarta Sans', sans-serif`
            - **Border Radius**: `12px`
            """;

        var ok = DesignTokensParser.TryParse(stitchProse, out var tokens, out var error, out _);
        ok.Should().BeTrue(error);
        tokens.PrimaryColor.Should().Be("#1e3a8a");
        tokens.BackgroundColor.Should().Be("#f8fafc");
        tokens.TextColor.Should().Be("#0f172a");
        tokens.TextMutedColor.Should().Be("#64748b");
        tokens.SuccessColor.Should().Be("#10b981");
        tokens.BorderRadius.Should().Be("12px");
        tokens.FontFamily.Should().Be("'Plus Jakarta Sans', sans-serif");

        // Instance convenience method compiles and produces matching TentoTheme
        var theme = tokens.ToTentoTheme();
        theme.PrimaryColor.Should().Be("#1e3a8a");
        theme.AppBgColor.Should().Be("#f8fafc");
        theme.BaseTextColor.Should().Be("#0f172a");
        theme.BorderRadius.Should().Be("12px");
    }

    [Fact]
    public void WcagV1014Contracts_Dropdown_AutoComplete_DatePicker_Typography_Badge_CheckableTag()
    {
        // Dropdown: outer div must NOT carry aria-expanded; built-in <button> carries aria-haspopup="menu" and aria-expanded
        var dropdownCut = Render<Dropdown>(p => p
            .Add(x => x.Text, "Actions")
            .Add(x => x.Items, new[] { new DropdownMenuItem("edit", "Edit") }));
        dropdownCut.Find(".tento-dropdown-trigger").HasAttribute("aria-expanded").Should().BeFalse();
        dropdownCut.Find(".tento-dropdown-trigger").HasAttribute("aria-haspopup").Should().BeFalse();
        var dropdownBtn = dropdownCut.Find(".tento-dropdown-trigger button");
        dropdownBtn.GetAttribute("aria-haspopup").Should().Be("menu");
        dropdownBtn.GetAttribute("aria-expanded").Should().Be("false");

        // AutoComplete: native input carrying aria-expanded must declare role="combobox"
        var autoCut = Render<AutoComplete>(p => p.Add(x => x.SimpleOptions, new[] { "Apple", "Apricot" }));
        var autoInput = autoCut.Find("input");
        autoInput.GetAttribute("role").Should().Be("combobox");
        autoInput.GetAttribute("aria-expanded").Should().Be("false");

        // DatePicker: native input carrying aria-expanded must declare role="combobox"
        var dateCut = Render<DatePicker<DateOnly?>>();
        var dateInput = dateCut.Find("input");
        dateInput.GetAttribute("role").Should().Be("combobox");
        dateInput.GetAttribute("aria-expanded").Should().Be("false");

        // Typography contrast tokens (WCAG 2.1 AA in Light & Dark)
        Render<Text>(p => p.Add(x => x.Type, TypographyType.Success).AddChildContent("OK"))
            .Find("span").ClassList.Should().Contain("text-emerald-700").And.Contain("dark:text-emerald-400");
        Render<Text>(p => p.Add(x => x.Type, TypographyType.Warning).AddChildContent("Warn"))
            .Find("span").ClassList.Should().Contain("text-amber-700").And.Contain("dark:text-amber-400");
        Render<Text>(p => p.Add(x => x.Type, TypographyType.Danger).AddChildContent("Err"))
            .Find("span").ClassList.Should().Contain("text-red-600").And.Contain("dark:text-red-400");
        Render<Link>(p => p.Add(x => x.Href, "#").AddChildContent("Docs"))
            .Find("a").ClassList.Should().Contain("text-primary-600").And.Contain("dark:text-primary-400");

        // Badge count & CheckableTag checked use AA-compliant -600 fills
        Render<Badge>(p => p.Add(x => x.Count, 5))
            .Find(".tento-badge-count").ClassList.Should().Contain("bg-red-600");
        Render<CheckableTag>(p => p.Add(x => x.Checked, true).Add(x => x.Text, "Selected"))
            .Find(".tento-tag-checkable").ClassList.Should().Contain("bg-primary-600");
    }

    [Fact]
    public void Localization_PlPL_Pagination_Table_Carousel_HasZeroPreviousOrNextEnglishLeaks()
    {
        var cut = Render<TentoConfigProvider>(p => p
            .Add(x => x.Locale, TentoLocale.PlPL)
            .AddChildContent((RenderFragment)(b =>
            {
                b.OpenComponent<Pagination>(0);
                b.AddAttribute(1, nameof(Pagination.TotalItems), 50);
                b.AddAttribute(2, nameof(Pagination.PageSize), 10);
                b.CloseComponent();

                b.OpenComponent<Table<string>>(3);
                b.AddAttribute(4, nameof(Table<string>.DataSource), new[] { "A", "B", "C" });
                b.AddAttribute(5, nameof(Table<string>.ShowPagination), true);
                b.AddAttribute(6, nameof(Table<string>.PageSize), 1);
                b.CloseComponent();

                b.OpenComponent<Carousel>(7);
                b.AddAttribute(8, nameof(Carousel.Arrows), true);
                b.AddAttribute(9, nameof(Carousel.ChildContent), (RenderFragment)(cb =>
                {
                    cb.OpenComponent<CarouselPanel>(0);
                    cb.AddAttribute(1, nameof(CarouselPanel.ChildContent), (RenderFragment)(s => s.AddContent(0, "Slajd 1")));
                    cb.CloseComponent();
                    cb.OpenComponent<CarouselPanel>(2);
                    cb.AddAttribute(3, nameof(CarouselPanel.ChildContent), (RenderFragment)(s => s.AddContent(0, "Slajd 2")));
                    cb.CloseComponent();
                }));
                b.CloseComponent();
            })));

        cut.Markup.Should().Contain("Poprzednia strona");
        cut.Markup.Should().Contain("Następna strona");
        cut.Markup.Should().Contain("Poprzedni slajd");
        cut.Markup.Should().Contain("Następny slajd");
        cut.Markup.Should().NotContain("Previous");
        cut.Markup.Should().NotContain("Next");
    }

    private sealed class StubJsonHttpMessageHandler(string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        }
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "TentoUI.slnx")))
                return dir.FullName;
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("Could not find TentoUI.slnx");
    }

    private sealed class DictionaryStringLocalizer(Dictionary<string, string> entries) : IStringLocalizer
    {
        public LocalizedString this[string name] =>
            entries.TryGetValue(name, out var val)
                ? new LocalizedString(name, val, resourceNotFound: false)
                : new LocalizedString(name, name, resourceNotFound: true);

        public LocalizedString this[string name, params object[] arguments] => this[name];

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
            entries.Select(kv => new LocalizedString(kv.Key, kv.Value, resourceNotFound: false));
    }

    private sealed class SampleDialogForm : ComponentBase
    {
        [CascadingParameter] public TentoModalReference? ModalRef { get; set; }
        [Parameter] public string InitialValue { get; set; } = string.Empty;

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "div");
            builder.AddContent(1, $"Hello {InitialValue}");
            builder.OpenElement(2, "button");
            builder.AddAttribute(3, "type", "button");
            builder.AddAttribute(4, "class", "sample-dialog-save");
            builder.AddAttribute(5, "onclick", EventCallback.Factory.Create(this, () => ModalRef?.Close($"Saved:{InitialValue}")));
            builder.AddContent(6, "Save");
            builder.CloseElement();
            builder.CloseElement();
        }
    }

    private sealed class InterceptingButton : Button
    {
        [Parameter] public Action? OnIntercepted { get; set; }

        protected override async Task HandleClickAsync(MouseEventArgs e)
        {
            OnIntercepted?.Invoke();
            await base.HandleClickAsync(e);
        }
    }
}

