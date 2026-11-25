using Microsoft.Extensions.DependencyInjection;
using TentoUI.Docs.Pages.Overview;

namespace TentoUI.Tests.Docs;

public class DesignConverterTests : BunitContext
{
    public DesignConverterTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddTentoUI();
    }

    [Fact]
    public void DesignConverter_InitialRender_ShowsDuolingoPresetAndLightPreview()
    {
        var cut = Render<DesignConverter>();

        var code = cut.Find("pre code").TextContent;
        code.Should().Contain("AddTentoUI");
        code.Should().Contain("#58cc02");

        cut.Markup.Should().Contain("Light Variant");
    }

    [Fact]
    public void DesignConverter_SwitchingPresets_UpdatesGeneratedCode()
    {
        var cut = Render<DesignConverter>();

        var modernSaasBtn = cut.FindAll("button")
            .First(b => b.TextContent.Contains("Modern SaaS"));
        modernSaasBtn.Click();

        cut.Find("pre code").TextContent.Should().Contain("#6366f1");

        var cyberpunkBtn = cut.FindAll("button")
            .First(b => b.TextContent.Contains("Cyberpunk"));
        cyberpunkBtn.Click();

        cut.Find("pre code").TextContent.Should().Contain("#ec4899");
    }

    [Fact]
    public void DesignConverter_SwitchingOutputTabs_UpdatesSnippetFormat()
    {
        var cut = Render<DesignConverter>();

        cut.FindAll("button").First(b => b.TextContent.Contains("Blazor Razor")).Click();
        cut.Find("pre code").TextContent.Should().Contain("<TentoConfigProvider");

        cut.FindAll("button").First(b => b.TextContent.Contains("CSS Variables")).Click();
        cut.Find("pre code").TextContent.Should().Contain("--tento-primary");

        cut.FindAll("button").First(b => b.TextContent.Contains("appsettings.json")).Click();
        cut.Find("pre code").TextContent.Should().Contain("\"TentoTheme\"");
    }

    [Fact]
    public void DesignConverter_TogglePreviewDarkMode_UpdatesVariantBadge()
    {
        var cut = Render<DesignConverter>();

        cut.Markup.Should().Contain("Light Variant");

        cut.Find("button[role='switch']").Click();

        cut.Markup.Should().Contain("Dark Variant");
    }

    [Fact]
    public void DesignConverter_CopyConfig_InvokesClipboardWriteText()
    {
        var copyCall = JSInterop.SetupVoid("navigator.clipboard.writeText", _ => true);
        copyCall.SetVoidResult();

        var cut = Render<DesignConverter>();

        cut.FindAll("button").First(b => b.TextContent.Contains("Copy Config")).Click();

        copyCall.Invocations.Should().HaveCount(1);
        copyCall.Invocations.Single().Arguments[0]?.ToString().Should().NotBeNullOrWhiteSpace();
    }
}
