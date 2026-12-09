using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using TentoUI.Docs.Components;
using TentoUI.Docs.Pages;
using TentoUI.Docs.Pages.Components;
using TentoUI.Docs.Pages.Showcase;
using Xunit;

namespace TentoUI.Tests.Docs;

/// <summary>
/// Regression tests verifying all P0, P1, and P2 fixes from DOCS_COMPONENT_AUDIT.md.
/// </summary>
public class DocsAuditRegressionTests : BunitContext
{
    public DocsAuditRegressionTests()
    {
        Services.AddTentoUI();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void TentoMarkupRenderer_Rate_WithDecimalAndVariableBinding_DoesNotThrowInvalidCast()
    {
        var cutDecimal = Render<TentoMarkupRenderer>(p => p
            .Add(x => x.Markup, """<Rate Value="4.5" AllowHalf="true" ReadOnly="true" />"""));

        cutDecimal.Instance.ParseError.Should().BeNull();
        cutDecimal.FindAll(".tento-rate-star").Should().HaveCount(5);

        var cutBound = Render<TentoMarkupRenderer>(p => p
            .Add(x => x.Markup, """<Rate @bind-Value="score" Count="10" />"""));

        cutBound.Instance.ParseError.Should().BeNull();
        cutBound.FindAll(".tento-rate-star").Should().HaveCount(10);
    }

    [Fact]
    public void TentoMarkupRenderer_Masonry_ParsesIntegerAndTupleGutters()
    {
        var cutInt = Render<TentoMarkupRenderer>(p => p
            .Add(x => x.Markup, """<Masonry Columns="4" Gutter="24" />"""));

        cutInt.Find(".tento-masonry").GetAttribute("style").Should().Contain("--tento-masonry-gap-x: 24px");
        cutInt.Find(".tento-masonry").GetAttribute("style").Should().Contain("--tento-masonry-gap-y: 24px");

        var cutTuple = Render<TentoMarkupRenderer>(p => p
            .Add(x => x.Markup, """<Masonry Columns="3" Gutter="@((24, 12))" />"""));

        cutTuple.Find(".tento-masonry").GetAttribute("style").Should().Contain("--tento-masonry-gap-x: 24px");
        cutTuple.Find(".tento-masonry").GetAttribute("style").Should().Contain("--tento-masonry-gap-y: 12px");
    }

    [Fact]
    public void PropsPlayground_BooleanSwitches_HavePropSpecificAriaLabels()
    {
        var controls = new List<PropsPlayground.PlaygroundControl>
        {
            new() { Name = "Disabled", Kind = PropsPlayground.PlaygroundControlKind.Boolean, CurrentValue = "false", DefaultValue = "false" },
            new() { Name = "Loading", Kind = PropsPlayground.PlaygroundControlKind.Boolean, CurrentValue = "true", DefaultValue = "false" }
        };

        var cut = Render<PropsPlayground>(p => p
            .Add(x => x.Title, "Button Playground")
            .Add(x => x.ComponentTag, "Button")
            .Add(x => x.Controls, controls));

        var switches = cut.FindAll("button[role='switch']");
        switches.Should().HaveCount(2);
        switches[0].GetAttribute("aria-label").Should().Be("Disabled");
        switches[1].GetAttribute("aria-label").Should().Be("Loading");
        switches.Should().NotContain(s => s.GetAttribute("aria-label") == "Toggle switch");
    }

    [Fact]
    public void DemoCard_WithAllowLiveEditFalse_ShowsReadOnlyCodeAndHidesTextarea()
    {
        const string code = """<Table TItem="Employee" DataSource="@_rows" />""";

        var cut = Render<DemoCard>(p => p
            .Add(x => x.Title, "Compiled Table Demo")
            .Add(x => x.AllowLiveEdit, false)
            .Add(x => x.Code, code)
            .Add(x => x.ChildContent, builder => builder.AddContent(0, "Compiled preview content")));

        cut.Markup.Should().NotContain("Modify Code");
        var showBtn = cut.FindAll("button").First(b => b.TextContent.Contains("Show Code"));
        showBtn.Click();

        cut.FindAll("textarea").Should().BeEmpty();
        cut.Find("pre code").TextContent.Should().Contain("DataSource=\"@_rows\"");
    }

    [Fact]
    public void PaginationDoc_UsesTotalItemsAndPageIndex_NeverShowsZeroOfZero()
    {
        var cut = Render<PaginationDoc>();

        cut.Markup.Should().NotContain("Showing 0 to 0 of 0");
        cut.Markup.Should().Contain("Showing 1 to 10 of 120");
        cut.Markup.Should().Contain("Showing 1 to 10 of 50");
        cut.Markup.Should().Contain("TotalItems=");
        cut.Markup.Should().NotContain("@bind-Current");
    }

    [Fact]
    public void MessageAndNotificationDocs_ExposeRealServiceOptionsPlaygrounds()
    {
        var msgCut = Render<MessageDoc>();
        msgCut.Find(".tento-props-playground").TextContent.Should().Contain("DurationSeconds");
        msgCut.FindAll(".tento-props-playground code").Last().TextContent.Should().Contain("MessageService.Open(new MessageOptions");

        var notifCut = Render<NotificationDoc>();
        notifCut.Find(".tento-props-playground").TextContent.Should().Contain("Placement");
        notifCut.FindAll(".tento-props-playground code").Last().TextContent.Should().Contain("NotificationService.Open(new NotificationOptions");
    }

    [Fact]
    public void ContextMenuAndImagePreviewGroupDocs_HaveNoEmptyPlaygrounds()
    {
        var ctxCut = Render<ContextMenuDoc>();
        ctxCut.FindAll(".tento-props-playground").Should().BeEmpty();

        var imgCut = Render<ImagePreviewGroupDoc>();
        imgCut.FindAll(".tento-props-playground").Should().BeEmpty();
    }

    [Fact]
    public void MasonryPageHeaderAndLocaleDocs_HaveInteractivePlaygrounds()
    {
        var masonryCut = Render<MasonryDoc>();
        masonryCut.FindAll(".tento-props-playground").Should().HaveCount(1);
        masonryCut.Find(".tento-props-playground").TextContent.Should().Contain("Columns");

        var headerCut = Render<PageHeaderDoc>();
        headerCut.FindAll(".tento-props-playground").Should().HaveCount(1);
        headerCut.Find(".tento-props-playground").TextContent.Should().Contain("ShowBack");

        var localeCut = Render<LocaleDoc>();
        localeCut.FindAll(".tento-props-playground").Should().HaveCount(1);
        localeCut.Find(".tento-props-playground code").TextContent.Should().Contain("TentoLocale.PlPL");
        localeCut.Markup.Should().NotContain("Showing 0 to 0 of 0");
    }

    [Fact]
    public void TableDoc_PlaygroundRendersPopulatedRows_AndDemosUseReadOnlyCode()
    {
        var cut = Render<TableDoc>();

        var playground = cut.Find(".tento-props-playground");
        playground.TextContent.Should().Contain("Engineer #001");
        playground.TextContent.Should().NotContain("Content");
        playground.QuerySelector(".tento-table-container > .overflow-x-auto")?.GetAttribute("tabindex").Should().Be("0");

        var demoCards = cut.FindAll(".tento-demo-card");
        demoCards.Should().HaveCount(4);
        demoCards.Should().OnlyContain(card => !card.TextContent.Contains("Modify Code") && card.TextContent.Contains("Show Code"));
    }

    [Fact]
    public void IntroductionAndShowcasePages_RenderUpdatedMetricsAndAllFourApps()
    {
        var homeCut = Render<TentoUI.Docs.Pages.Index>();
        homeCut.Markup.Should().Contain("140 accessible Blazor components");
        homeCut.Markup.Should().Contain("Interactive Component Studio");
        homeCut.FindAll(".tento-segmented-item").Should().HaveCount(4);

        var hubCut = Render<ShowcaseHub>();
        hubCut.Markup.Should().Contain("2,506");
        hubCut.Markup.Should().Contain("0 External JS");
        hubCut.Markup.Should().NotContain("0 JS Bloat");
        hubCut.Markup.Should().NotContain("65+");
        hubCut.Markup.Should().Contain("AI Developer Studio");

        var dashCut = Render<DashboardShowcase>();
        dashCut.Markup.Should().Contain("Cloud Operations Dashboard");
        dashCut.Markup.Should().Contain("NVMe Cluster Storage");

        var crmCut = Render<CrmShowcase>();
        crmCut.Markup.Should().Contain("CRM");
        crmCut.Markup.Should().NotContain("BentoUI");

        var settingsCut = Render<SettingsShowcase>();
        settingsCut.Markup.Should().Contain("Settings");
        settingsCut.Markup.Should().Contain("Security");

        var workspaceCut = Render<WorkspaceShowcase>();
        workspaceCut.Markup.Should().Contain("AI Developer Studio");
        workspaceCut.Markup.Should().Contain("Repository Tree");
    }
}

