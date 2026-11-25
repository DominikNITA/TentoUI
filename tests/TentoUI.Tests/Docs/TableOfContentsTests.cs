using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using TentoUI.Docs.Components;

namespace TentoUI.Tests.Docs;

public class TableOfContentsTests : BunitContext
{
    public TableOfContentsTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddTentoUI();
    }

    private sealed record TocSetup(
        JSRuntimeInvocationHandler<List<TableOfContents.TocItem>> ScanCall,
        JSRuntimeInvocationHandler ScrollToCall,
        JSRuntimeInvocationHandler DisposeCall);

    private TocSetup SetupTocModule()
    {
        var handle = JSInterop.SetupModule(inv => inv.Identifier == "tentoToc.create");

        var scanCall = handle.Setup<List<TableOfContents.TocItem>>("scan", _ => true);
        scanCall.SetResult(new List<TableOfContents.TocItem>
        {
            new("playground-id", "Interactive Playground", "playground"),
            new("example-id", "Basic Usage", "example"),
            new("api-id", "Parameters", "api"),
            new("other-id", "Notes", "other")
        });

        var scrollToCall = handle.SetupVoid("scrollTo", _ => true);
        scrollToCall.SetVoidResult();

        var disposeCall = handle.SetupVoid("dispose");
        disposeCall.SetVoidResult();

        return new TocSetup(scanCall, scrollToCall, disposeCall);
    }

    [Fact]
    public void TableOfContents_RendersGroupedSections()
    {
        SetupTocModule();

        var cut = Render<TableOfContents>();

        cut.Markup.Should().Contain("Playground");
        cut.Markup.Should().Contain("Examples (1)");
        cut.Markup.Should().Contain("API Reference");
        cut.Markup.Should().Contain("Sections");

        cut.FindAll("button.tento-toc-item").Should().HaveCount(4);
    }

    [Fact]
    public async Task TableOfContents_OnActiveSectionChanged_HighlightsMatchingItem()
    {
        SetupTocModule();

        var cut = Render<TableOfContents>();

        await cut.InvokeAsync(() => cut.Instance.OnActiveSectionChanged("api-id"));

        var activeBtn = cut.Find("button.tento-toc-item[data-target-id=\"api-id\"]");
        activeBtn.ClassList.Should().Contain("border-primary-500");
    }

    [Fact]
    public void TableOfContents_ClickItem_InvokesScrollTo()
    {
        var setup = SetupTocModule();

        var cut = Render<TableOfContents>();

        cut.Find("button.tento-toc-item[data-target-id=\"api-id\"]").Click();

        setup.ScrollToCall.Invocations.Should().HaveCount(1);
        setup.ScrollToCall.Invocations.Single().Arguments[0].Should().Be("api-id");
    }

    [Fact]
    public async Task TableOfContents_DisposeAsync_DisposesTocHandle()
    {
        var setup = SetupTocModule();

        var cut = Render<TableOfContents>();

        var act = async () => await ((IAsyncDisposable)cut.Instance).DisposeAsync();
        await act.Should().NotThrowAsync();

        setup.DisposeCall.Invocations.Should().HaveCount(1);
    }
}
