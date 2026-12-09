using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;

namespace TentoUI.Tests;

public class ReleaseAuditV1016Tests : BunitContext
{
    public ReleaseAuditV1016Tests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddTentoUI();
    }

    [Fact]
    public void RowAndCol_ParseStringGuttersAndResponsiveBreakpoints_ViaCssVariables()
    {
        var cut = Render<Row>(p => p
            .Add(x => x.Gutter, "20")
            .AddChildContent((RenderFragment)(b =>
            {
                b.OpenComponent<Col>(0);
                b.AddAttribute(1, nameof(Col.Xs), "24");
                b.AddAttribute(2, nameof(Col.Md), "8");
                b.AddAttribute(3, nameof(Col.Lg), new ColSpanSettings { Span = 6, Offset = 2 });
                b.AddAttribute(4, nameof(Col.ChildContent), (RenderFragment)(c => c.AddContent(0, "Card 1")));
                b.CloseComponent();
            })));

        var row = cut.Find(".tento-row");
        var rowStyle = row.GetAttribute("style") ?? string.Empty;
        rowStyle.Should().Contain("--tento-row-gutter-x: 20px");
        rowStyle.Should().Contain("--tento-row-gutter-y: 20px");

        var col = cut.Find(".tento-col");
        var colStyle = col.GetAttribute("style") ?? string.Empty;
        colStyle.Should().Contain("--tento-col-span: 24");
        colStyle.Should().Contain("--tento-col-md: 8");
        colStyle.Should().Contain("--tento-col-lg: 6");
        colStyle.Should().Contain("--tento-col-offset-lg: 2");
        col.ClassList.Should().NotContain(c => c.StartsWith("px-", StringComparison.Ordinal) || c.Contains("calc(", StringComparison.Ordinal));
    }

    [Fact]
    public void Row_Gutter_SupportsCommaPairAndTuple()
    {
        var pairCut = Render<Row>(p => p.Add(x => x.Gutter, "16,24"));
        var pairStyle = pairCut.Find(".tento-row").GetAttribute("style") ?? string.Empty;
        pairStyle.Should().Contain("--tento-row-gutter-x: 16px");
        pairStyle.Should().Contain("--tento-row-gutter-y: 24px");

        var tupleCut = Render<Row>(p => p.Add(x => x.Gutter, (12, 28)));
        var tupleStyle = tupleCut.Find(".tento-row").GetAttribute("style") ?? string.Empty;
        tupleStyle.Should().Contain("--tento-row-gutter-x: 12px");
        tupleStyle.Should().Contain("--tento-row-gutter-y: 28px");
    }

    [Fact]
    public void VoidElementAliases_GridColAndTypographyLink_RenderIdentically()
    {
        var colCut = Render<GridCol>(p => p
            .Add(x => x.Xs, "24")
            .Add(x => x.Md, "12")
            .AddChildContent("Grid Content"));
        var colEl = colCut.Find(".tento-col");
        colEl.GetAttribute("style").Should().Contain("--tento-col-md: 12");
        colEl.TextContent.Should().Contain("Grid Content");

        var linkCut = Render<TypographyLink>(p => p
            .Add(x => x.Href, "/stays")
            .AddChildContent("Explore Stays"));
        var aEl = linkCut.Find("a.tento-typography-link");
        aEl.GetAttribute("href").Should().Be("/stays");
        aEl.TextContent.Should().Contain("Explore Stays");
    }

    [Fact]
    public void DarkTheme_DistinctDarkPrimary_AutoComputesOnPrimaryInsteadOfInheritingLightOnPrimary()
    {
        var designMd = """
            ---
            name: VelvetStay
            colors:
              primary: "#047857"
              onPrimary: "#ffffff"
              dark:
                primary: "#10b981"
            ---
            """;

        var theme = DesignTokensParser.Parse(designMd).ToTentoTheme();

        // Light mode uses explicit white on dark forest emerald
        theme.ToCssStyle(darkMode: false).Should().Contain("--tento-on-primary: #ffffff;");

        // Dark mode has distinct bright emerald (#10b981) and no explicit dark onPrimary -> auto-computes dark ink (#0f172a)
        theme.ToCssStyle(darkMode: true).Should().Contain("--tento-on-primary: #0f172a;");

        // Explicit dark onPrimary overrides auto-computation
        var explicitDarkMd = """
            ---
            name: VelvetStayExplicit
            colors:
              primary: "#047857"
              onPrimary: "#ffffff"
              dark:
                primary: "#10b981"
                onPrimary: "#022c22"
            ---
            """;
        var explicitTheme = DesignTokensParser.Parse(explicitDarkMd).ToTentoTheme();
        explicitTheme.Dark.OnPrimaryColor.Should().Be("#022c22");
        explicitTheme.ToCssStyle(darkMode: true).Should().Contain("--tento-on-primary: #022c22;");

        // FilterBuilder active AND/OR button uses --tento-on-primary
        var fbCut = Render<FilterBuilder>();
        var activeAndBtn = fbCut.FindAll("button").First(b => b.TextContent.Trim() == "AND");
        activeAndBtn.ClassList.Should().Contain("text-[var(--tento-on-primary,#ffffff)]");
    }

    [Fact]
    public void PromptInput_Suggestions_KeepNativeButtonRoleInsideListItemWrapper()
    {
        var cut = Render<PromptInput>(p => p
            .Add(x => x.Suggestions, new[] { "Check arrivals today", "List VIP guests" }));

        var listItems = cut.FindAll("[role='listitem']");
        listItems.Should().HaveCount(2);
        listItems.Should().OnlyContain(el => el.TagName.Equals("DIV", StringComparison.OrdinalIgnoreCase));

        var buttons = cut.FindAll("[role='listitem'] > button[type='button']");
        buttons.Should().HaveCount(2);
        buttons.Should().OnlyContain(b => !b.HasAttribute("role"));
    }

    [Fact]
    public void Calendar_OutOfMonthDayCells_MeetContrastGuidelines()
    {
        var cut = Render<Calendar>(p => p.Add(x => x.Value, new DateOnly(2026, 12, 9)));
        var dayCells = cut.FindAll(".tento-calendar > .grid:last-of-type > div");
        dayCells.Should().HaveCount(42);
        dayCells.Should().OnlyContain(cell => !cell.ClassList.Contains("text-slate-300") && !cell.ClassList.Contains("dark:text-slate-600"));
        dayCells.Should().Contain(cell => cell.ClassList.Contains("text-slate-500") && cell.ClassList.Contains("dark:text-slate-400"));
    }

    [Fact]
    public void TailwindManifest_HasNoBrokenNegativeMarginFragments_AndSkillHasCorrectShowAsyncSignature()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "TentoUI.slnx")))
            dir = dir.Parent;
        dir.Should().NotBeNull();

        var classesLines = File.ReadAllLines(Path.Combine(dir!.FullName, "src", "TentoUI", "tailwind", "tentoui.classes.txt"));
        classesLines.Should().NotContain("-mx-");
        classesLines.Should().NotContain("-my-");

        var skillContent = File.ReadAllText(Path.Combine(dir.FullName, ".skills", "tentoui-components", "SKILL.md"));
        skillContent.Should().Contain("ShowAsync<TComponent>(title, parameters, options)");
        skillContent.Should().NotContain("ShowAsync<TComponent>(options, parameters)");
        skillContent.Should().Contain("GridCol");
        skillContent.Should().Contain("TypographyLink");
    }
}

