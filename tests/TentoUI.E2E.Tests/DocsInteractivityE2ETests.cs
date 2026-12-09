namespace TentoUI.E2E.Tests;

[Collection("DocsE2E")]
[Trait("Category", "E2E")]
public sealed class DocsInteractivityE2ETests(DocsE2EFixture fixture)
{
    private async Task NavigateAndWaitReadyAsync(IPage page, string relativePath)
    {
        var target = string.IsNullOrEmpty(relativePath)
            ? fixture.BaseUrl + "/"
            : $"{fixture.BaseUrl}/{relativePath.TrimStart('/')}";

        await page.GotoAsync(target, new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.Locator("[data-tento-ready='true']").WaitForAsync(new LocatorWaitForOptions
        {
            Timeout = 30_000
        });
    }

    [Fact]
    public async Task Modal_FocusTrapAndEscapeDismissal_WorksWithoutErrors()
    {
        await using var session = await fixture.CreatePageContextAsync();
        var page = session.Page;

        await NavigateAndWaitReadyAsync(page, "components/modal");

        await page.Locator("button:has-text('Edit Member Details')").ClickAsync();

        var dialog = page.Locator("[role='dialog'][aria-modal='true']");
        await Assertions.Expect(dialog).ToBeVisibleAsync();

        await Assertions.Expect(page.Locator("[role='dialog']")).ToBeVisibleAsync();
        var focusInsideDialog = await page.EvaluateAsync<bool>(
            "() => { const d = document.querySelector('[role=\"dialog\"]'); return d !== null && d.contains(document.activeElement); }");
        focusInsideDialog.Should().BeTrue("tentoModal.open should trap focus inside the modal dialog");

        await page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(dialog).ToBeHiddenAsync();

        session.AssertNoErrors();
    }

    [Fact]
    public async Task Tour_SpotlightPositioning_TracksTargetElementWithoutErrors()
    {
        await using var session = await fixture.CreatePageContextAsync();
        var page = session.Page;

        await NavigateAndWaitReadyAsync(page, "components/tour");

        await page.Locator("button:has-text('Start Guided Tour')").ClickAsync();

        var spotlight = page.Locator("div.fixed.pointer-events-none.z-40.rounded-lg.border-2.border-primary-500");
        await Assertions.Expect(spotlight).ToBeVisibleAsync();

        var firstBox = await spotlight.BoundingBoxAsync();
        firstBox.Should().NotBeNull();
        firstBox!.Width.Should().BeGreaterThan(0);
        firstBox.Height.Should().BeGreaterThan(0);

        var searchBox = await page.Locator("#tour-search").BoundingBoxAsync();
        searchBox.Should().NotBeNull();
        firstBox.X.Should().BeLessThanOrEqualTo(searchBox!.X + 2);
        firstBox.Width.Should().BeGreaterThanOrEqualTo(searchBox.Width);

        await page.Locator(".tento-tour-card button:has-text('Next')").ClickAsync();
        await Assertions.Expect(page.Locator(".tento-tour-card")).ToContainTextAsync("#tour-action");

        await page.WaitForFunctionAsync(
            "() => { const s = document.querySelector('div.fixed.pointer-events-none.z-40.border-primary-500'); const t = document.querySelector('#tour-action'); if (!s || !t) return false; const sr = s.getBoundingClientRect(); const tr = t.getBoundingClientRect(); return Math.abs(sr.left - (tr.left - 6)) < 4; }");

        var secondBox = await spotlight.BoundingBoxAsync();
        secondBox.Should().NotBeNull();
        secondBox!.Width.Should().BeGreaterThan(0);
        secondBox.X.Should().NotBe(firstBox.X);

        await page.Locator("button[aria-label='Close tour']").ClickAsync();
        await Assertions.Expect(spotlight).ToBeHiddenAsync();

        session.AssertNoErrors();
    }

    [Fact]
    public async Task CommandPalette_CtrlKShortcut_OpensFocusesAndDismissesWithoutErrors()
    {
        await using var session = await fixture.CreatePageContextAsync();
        var page = session.Page;

        await NavigateAndWaitReadyAsync(page, "");

        await page.Keyboard.PressAsync("ControlOrMeta+k");

        var paletteRoot = page.Locator(".tento-command-palette-root");
        var paletteInput = page.Locator(".tento-command-palette-input");
        await Assertions.Expect(paletteRoot).ToBeVisibleAsync();
        await Assertions.Expect(paletteInput).ToBeFocusedAsync();

        await paletteInput.FillAsync("Modal");
        var modalOption = paletteRoot.Locator("[role='option']:has-text('Modal')").First;
        await Assertions.Expect(modalOption).ToBeVisibleAsync();

        await page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(paletteRoot).ToBeHiddenAsync();

        session.AssertNoErrors();
    }

    [Fact]
    public async Task AudioPlayer_PlayAndPause_TogglesPlaybackStateWithoutErrors()
    {
        await using var session = await fixture.CreatePageContextAsync();
        var page = session.Page;

        await NavigateAndWaitReadyAsync(page, "components/audio-player");

        var firstPlayButton = page.Locator("button[aria-label='Play']").First;
        await Assertions.Expect(firstPlayButton).ToBeVisibleAsync();
        await firstPlayButton.ClickAsync();

        var firstPauseButton = page.Locator("button[aria-label='Pause']").First;
        await Assertions.Expect(firstPauseButton).ToBeVisibleAsync();

        await firstPauseButton.ClickAsync();
        await Assertions.Expect(firstPlayButton).ToBeVisibleAsync();

        session.AssertNoErrors();
    }

    [Fact]
    public async Task TableOfContents_ScrollSpy_UpdatesActiveSectionWithoutErrors()
    {
        await using var session = await fixture.CreatePageContextAsync();
        var page = session.Page;

        await NavigateAndWaitReadyAsync(page, "components/modal");

        var tocItems = page.Locator(".tento-toc-item");
        await Assertions.Expect(tocItems.First).ToBeVisibleAsync();

        var apiTable = page.Locator(".tento-api-table").First;
        await apiTable.ScrollIntoViewIfNeededAsync();

        var apiTocItem = page.Locator("button.tento-toc-item:has-text('Modal Properties')");
        await Assertions.Expect(apiTocItem).ToHaveClassAsync(new System.Text.RegularExpressions.Regex("border-primary-500"));

        session.AssertNoErrors();
    }

    [Fact]
    public async Task RateDoc_LiveModifyCode_EditsDecimalValueWithoutErrors()
    {
        await using var session = await fixture.CreatePageContextAsync();
        var page = session.Page;

        await NavigateAndWaitReadyAsync(page, "components/rate");

        var thirdDemo = page.Locator(".tento-demo-card").Nth(2);
        await thirdDemo.Locator("button:has-text('Modify Code')").ClickAsync();
        var editor = thirdDemo.Locator("textarea");
        await Assertions.Expect(editor).ToBeVisibleAsync();

        await editor.FillAsync("<Rate Value=\"3.5\" AllowHalf=\"true\" ReadOnly=\"true\" />");
        await Assertions.Expect(thirdDemo.Locator(".tento-rate-star")).ToHaveCountAsync(5);

        session.AssertNoErrors();
    }

    [Fact]
    public async Task PaginationAndPlaygroundSwitches_RenderRealTotalsAndAccessibleNames()
    {
        await using var session = await fixture.CreatePageContextAsync();
        var page = session.Page;

        await NavigateAndWaitReadyAsync(page, "components/pagination");

        await Assertions.Expect(page.Locator(".tento-props-playground")).ToContainTextAsync("Showing 1 to 10 of 120");
        await Assertions.Expect(page.Locator(".tento-demo-card").First).ToContainTextAsync("Showing 1 to 10 of 50");

        var switches = page.Locator(".tento-props-playground button[role='switch']");
        var count = await switches.CountAsync();
        count.Should().BeGreaterThan(0);
        for (var i = 0; i < count; i++)
        {
            var label = await switches.Nth(i).GetAttributeAsync("aria-label");
            label.Should().NotBeNullOrWhiteSpace();
            label.Should().NotBe("Toggle switch");
        }

        session.AssertNoErrors();
    }

    [Fact]
    public async Task MessageAndNotificationPlaygrounds_DispatchLiveFeedbackWithoutErrors()
    {
        await using var session = await fixture.CreatePageContextAsync();
        var page = session.Page;

        await NavigateAndWaitReadyAsync(page, "components/message");
        await page.Locator(".tento-props-playground button:has-text('Show Success Message')").ClickAsync();
        await Assertions.Expect(page.Locator("body")).ToContainTextAsync("Operation completed successfully!");

        await NavigateAndWaitReadyAsync(page, "components/notification");
        await page.Locator(".tento-props-playground button:has-text('Show Success Notification')").ClickAsync();
        await Assertions.Expect(page.Locator("body")).ToContainTextAsync("Deployment Finished");

        session.AssertNoErrors();
    }
}
