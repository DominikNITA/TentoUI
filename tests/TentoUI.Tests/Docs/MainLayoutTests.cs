using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using TentoUI.Docs.Layout;
using TentoUI.Docs.Services;

namespace TentoUI.Tests.Docs;

public class MainLayoutTests : BunitContext
{
    public MainLayoutTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddTentoUI();
        Services.AddSingleton<VersionService>();
    }

    private IRenderedComponent<MainLayout> RenderLayout() =>
        Render<MainLayout>(p => p
            .Add(x => x.Body, (RenderFragment)(builder => builder.AddContent(0, "Body content"))));

    [Fact]
    public void MainLayout_AfterFirstRender_SetsDataTentoReadyAttribute()
    {
        var cut = RenderLayout();

        var readyRoot = cut.Find("[data-tento-ready=\"true\"]");
        readyRoot.Should().NotBeNull();
    }

    [Fact]
    public async Task MainLayout_ToggleCommandPalette_OpensCommandPalette()
    {
        var cut = RenderLayout();

        cut.FindAll(".tento-command-palette-root").Should().BeEmpty();

        await cut.InvokeAsync(() => cut.Instance.ToggleCommandPalette());
        cut.FindAll(".tento-command-palette-root").Should().HaveCount(1);

        // Ctrl+K toggles it closed, then Ctrl+K opens it again
        var rootDiv = cut.Find("[data-tento-ready=\"true\"]");
        rootDiv.KeyDown(new KeyboardEventArgs { Key = "k", CtrlKey = true });
        cut.FindAll(".tento-command-palette-root").Should().BeEmpty();

        rootDiv.KeyDown(new KeyboardEventArgs { Key = "k", CtrlKey = true });
        cut.FindAll(".tento-command-palette-root").Should().HaveCount(1);
    }

    [Fact]
    public void MainLayout_ToggleColorMode_InvokesTentoThemeSync()
    {
        var syncCall = JSInterop.SetupVoid("tentoTheme.sync", _ => true);
        syncCall.SetVoidResult();

        var cut = RenderLayout();

        cut.Find("button[aria-label=\"Toggle color mode\"]").Click();

        syncCall.Invocations.Should().HaveCount(1);
        syncCall.Invocations.Single().Arguments[0].Should().Be(true);
    }

    [Fact]
    public async Task MainLayout_DisposeAsync_DisposesHandleGracefully()
    {
        var paletteHandle = JSInterop.SetupModule(inv => inv.Identifier == "tentoCommandPalette.registerCallback");
        var disposeCall = paletteHandle.SetupVoid("dispose");
        disposeCall.SetException(new JSDisconnectedException("Circuit disconnected"));

        var cut = RenderLayout();

        var act = async () => await ((IAsyncDisposable)cut.Instance).DisposeAsync();
        await act.Should().NotThrowAsync();

        disposeCall.Invocations.Should().HaveCount(1);
    }

    [Fact]
    public void MainLayout_ThemeCustomizerDrawer_TogglesThemeModeAndDensityMode()
    {
        var cut = RenderLayout();

        cut.Find("button[aria-label=\"Open theme customizer\"]").Click();

        var compactButton = cut.FindAll("button").First(b => b.TextContent.Trim() == "Compact");
        compactButton.Click();

        var provider = cut.Find(".tento-config-provider");
        provider.GetAttribute("data-density").Should().Be("compact");

        var darkModeButton = cut.FindAll("button").First(b => b.TextContent.Trim() == "Dark");
        darkModeButton.Click();

        provider = cut.Find(".tento-config-provider");
        provider.GetAttribute("data-theme").Should().Be("dark");
    }
}
