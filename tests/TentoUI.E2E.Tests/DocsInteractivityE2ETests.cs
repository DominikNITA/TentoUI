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
}
