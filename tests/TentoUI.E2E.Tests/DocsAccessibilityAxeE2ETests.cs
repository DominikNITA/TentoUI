using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;

namespace TentoUI.E2E.Tests;

[Collection("DocsE2E")]
[Trait("Category", "E2E")]
[Trait("Category", "Accessibility")]
public sealed class DocsAccessibilityAxeE2ETests(DocsE2EFixture fixture)
{
    private static readonly AxeRunOptions Wcag21AAOptions = new()
    {
        RunOnly = new RunOnlyOptions
        {
            Type = "tag",
            Values = ["wcag2a", "wcag2aa", "wcag21a", "wcag21aa"]
        }
    };

    public static IEnumerable<object[]> AuditedRoutes =>
    [
        [""],
        ["components/button"],
        ["components/typography"],
        ["components/grid"],
        ["components/menu"],
        ["components/breadcrumb"],
        ["components/dropdown"],
        ["components/splitter"],
        ["components/steps"],
        ["components/tabs"],
        ["components/autocomplete"],
        ["components/date-picker"],
        ["components/select"],
        ["components/checkbox"],
        ["components/textarea"],
        ["components/transfer"],
        ["components/filter-builder"],
        ["components/stepper-form"],
        ["components/badge"],
        ["components/tag"],
        ["components/calendar"],
        ["components/chat"],
        ["components/table"],
        ["components/tree"],
        ["components/timeline"],
        ["components/kanban"],
        ["components/code-block"],
        ["components/audio-player"],
        ["components/voiceform"],
        ["components/modal"],
        ["showcase"],
        ["showcase/dashboard"],
        ["showcase/crm"],
        ["showcase/settings"],
        ["showcase/workspace"]
    ];

    [Fact]
    public async Task DocsHome_VersionSelector_DisplaysLatestVersionFromManifest()
    {
        await using var session = await fixture.CreatePageContextAsync();
        var page = session.Page;

        await page.GotoAsync(fixture.BaseUrl + "/", new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.Locator("[data-tento-ready='true']").WaitForAsync(new LocatorWaitForOptions { Timeout = 30_000 });

        var versionButton = page.Locator("button[aria-haspopup='true']").First;
        await versionButton.WaitForAsync(new LocatorWaitForOptions { Timeout = 10_000 });
        var label = (await versionButton.InnerTextAsync()).Trim();

        label.Should().Contain("v1.0.16", "Docs VersionSelector must load and select the latest version from versions.json rather than staying stuck on an older fallback");
        label.Should().NotContain("v1.0.11");

        session.AssertNoErrors();
    }

    [Theory]
    [MemberData(nameof(AuditedRoutes))]
    public async Task DocsRoute_PassesAxeCoreWcag21AA_InLightAndDarkModes(string route)
    {
        await using var session = await fixture.CreatePageContextAsync();
        var page = session.Page;

        var target = string.IsNullOrEmpty(route)
            ? fixture.BaseUrl + "/"
            : $"{fixture.BaseUrl}/{route.TrimStart('/')}";

        await page.GotoAsync(target, new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.Locator("[data-tento-ready='true']").WaitForAsync(new LocatorWaitForOptions { Timeout = 30_000 });

        // 1. Light mode audit
        var lightResults = await page.RunAxe(Wcag21AAOptions);
        var lightFailures = FormatBlockingViolations(lightResults, $"{route} [Light]");
        lightFailures.Should().BeEmpty($"route '{route}' in Light mode must have zero Critical/Serious WCAG 2.1 AA violations");

        // 2. Toggle Dark mode via the real MainLayout color mode toggle button
        var darkToggle = page.Locator("button[aria-label='Toggle color mode'], button[aria-label*='dark' i], button[aria-label*='theme' i], button[title*='dark' i]").First;
        if (await darkToggle.CountAsync() > 0 && await darkToggle.IsVisibleAsync())
        {
            await darkToggle.ClickAsync();
            await page.WaitForTimeoutAsync(200);
        }
        else
        {
            await page.EvaluateAsync("() => { document.documentElement.classList.add('dark'); document.documentElement.setAttribute('data-theme', 'dark'); }");
            await page.WaitForTimeoutAsync(100);
        }

        var darkResults = await page.RunAxe(Wcag21AAOptions);
        var darkFailures = FormatBlockingViolations(darkResults, $"{route} [Dark]");
        darkFailures.Should().BeEmpty($"route '{route}' in Dark mode must have zero Critical/Serious WCAG 2.1 AA violations");

        session.AssertNoErrors();
    }

    private static List<string> FormatBlockingViolations(AxeResult results, string label)
    {
        return results.Violations
            .Where(v => string.Equals(v.Impact, "critical", StringComparison.OrdinalIgnoreCase)
                     || string.Equals(v.Impact, "serious", StringComparison.OrdinalIgnoreCase))
            .Select(v => $"[{label}] ({v.Impact}) {v.Id}: {v.Help} -> {string.Join(", ", v.Nodes.Select(n => n.Target?.ToString()))}")
            .ToList();
    }
}

