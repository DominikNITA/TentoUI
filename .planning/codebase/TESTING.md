---
last_mapped_commit: 3c18e3eca954113d394150878c6817cb987fa765
last_mapped_at: 2026-11-25
---
# Testing Patterns

**Analysis Date:** 2026-11-25

## Test Framework

**Runner:**
- xUnit `2.9.2` (`xunit`, `xunit.runner.visualstudio` `2.8.2`, `Microsoft.NET.Test.Sdk` `17.12.0`)
- Component test host: bUnit `1.38.5` (`bunit`)
- Target framework: `net10.0` (`tests/TentoUI.Tests/TentoUI.Tests.csproj`)
- Config: No separate `xunit.runner.json` or `.runsettings` file; configured via `tests/TentoUI.Tests/TentoUI.Tests.csproj` and `tests/TentoUI.Tests/Usings.cs`.

**Assertion Library:**
- FluentAssertions `6.12.2` (`FluentAssertions`)

**Run Commands:**
```bash
dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj -c Release   # Run all tests (CI command)
dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj              # Run all tests (Debug)
dotnet watch --project tests/TentoUI.Tests test                   # Watch mode
dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --collect:"XPlat Code Coverage"  # Coverage
```

## Test File Organization

**Location:**
- Separate test project at `tests/TentoUI.Tests/`, mirroring the component categories of `src/TentoUI/Components/` plus cross-cutting `Accessibility/`, `Components/`, `Stress/`, and `Theming/` folders.

**Naming:**
- Test files end with `Tests.cs` (`ButtonTests.cs`, `ThemeTests.cs`, `A11yContractTests.cs`, `AdversarialStressTests.cs`).
- Test methods follow `{Subject}_{Scenario}_{ExpectedBehavior}` (e.g., `Button_WhenLoadingIsTrue_IncludesSpinnerAndAriaBusy`, `DatePicker_MinValue_OpenAndClickFirstDay_SelectsCorrectDateWithoutCrashing`).

**Structure:**
```text
tests/TentoUI.Tests/
├── Usings.cs
├── TentoUI.Tests.csproj
├── Accessibility/
│   ├── A11yContractTests.cs
│   ├── AccessibilityChallengeTests.cs
│   └── InteractionAccessibilityStressTests.cs
├── Components/
│   ├── AuditRemediationTests.cs
│   ├── EnterpriseComponentsTests.cs
│   ├── HighValueComponentsTests.cs
│   ├── NewComponentsTests.cs
│   ├── TentoMarkupRendererTests.cs
│   ├── V103ComponentsTests.cs
│   └── V11ComponentsAndDocsTests.cs
├── DataDisplay/
│   ├── DataDisplayTests.cs
│   ├── QRCodeTests.cs
│   └── TableCustomizationTests.cs
├── DataEntry/
│   ├── FormAndInputTests.cs
│   └── SelectionControlsTests.cs
├── Feedback/
│   └── FeedbackTests.cs
├── General/
│   ├── ButtonTests.cs
│   ├── IconAndDividerTests.cs
│   └── TypographyTests.cs
├── Layout/
│   └── LayoutTests.cs
├── Navigation/
│   └── NavigationTests.cs
├── Stress/
│   ├── AdversarialStressTests.cs
│   └── EmpiricalStressTests.cs
└── Theming/
    ├── DesignTokensParserTests.cs
    └── ThemeTests.cs
```

## Test Structure

**Suite Organization:**
Test classes inherit from bUnit's `TestContext` and configure `JSInterop.Mode` and `Services.AddTentoUI()` in the constructor when needed (`tests/TentoUI.Tests/Feedback/FeedbackTests.cs`, `tests/TentoUI.Tests/General/ButtonTests.cs`):

```csharp
namespace TentoUI.Tests.Feedback;

public class FeedbackTests : TestContext
{
    public FeedbackTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddTentoUI();
    }

    [Fact]
    public void Modal_WhenVisible_RendersBackdropAndDialog()
    {
        var cut = RenderComponent<Modal>(parameters => parameters
            .Add(p => p.Visible, true)
            .Add(p => p.Title, "Confirm Action")
            .AddChildContent("Modal Body Content"));

        var dialog = cut.Find("[role='dialog']");
        dialog.GetAttribute("aria-modal").Should().Be("true");
        cut.Find(".tento-modal-backdrop").Should().NotBeNull();
        dialog.TextContent.Should().Contain("Confirm Action");
        dialog.TextContent.Should().Contain("Modal Body Content");
    }
}
```

**Patterns:**
- Use `[Theory]` with `[InlineData(...)]` for enum/variant/size/layout matrices (`ButtonTests.cs`, `FormAndInputTests.cs`).
- Render nested child components using `RenderFragment` builder lambdas when testing compound components like `Tabs`/`TabPane`, `Menu`/`MenuItem`, and `FormItem`/`Input` (`tests/TentoUI.Tests/Accessibility/A11yContractTests.cs`).
- Query rendered DOM via `cut.Find(...)`, `cut.FindAll(...)`, `cut.Markup`, and trigger events with `.Click()`, `.Input(...)`, or `cut.SetParametersAndRender(...)`.
- Assert using FluentAssertions (`Should().Be(...)`, `Should().Contain(...)`, `Should().BeTrue()`, `Should().NotThrow()`).

## Mocking

**Framework:** None (no Moq, NSubstitute, or FakeItEasy). bUnit's built-in `JSInterop` (`BunitJSInterop`) handles JavaScript interop verification and stubbing.

**Patterns:**
- Default to `JSInterop.Mode = JSRuntimeMode.Loose;` in the test class constructor for components that call `IJSRuntime` (`A11yContractTests.cs`, `FeedbackTests.cs`, `AdversarialStressTests.cs`).
- Use `JSInterop.SetupVoid(...)` when asserting exact JS interop invocations (`tests/TentoUI.Tests/Components/AuditRemediationTests.cs:242-258`):
```csharp
var plannedOpen = JSInterop.SetupVoid("tentoModal.open", _ => true);
var plannedClose = JSInterop.SetupVoid("tentoModal.close", _ => true);

var cut = RenderComponent<Modal>(p => p
    .Add(x => x.Visible, true)
    .Add(x => x.Title, "Accessible Modal")
    .AddChildContent("<p>Modal content</p>"));

plannedOpen.Invocations.Should().HaveCount(1);

cut.SetParametersAndRender(p => p.Add(x => x.Visible, false));
plannedClose.Invocations.Should().HaveCount(1);
```

**What to Mock:**
- `IJSRuntime` calls via bUnit `JSInterop` (`Loose` mode or `SetupVoid` / `Setup<T>`).
- Remote search/async data providers via inline lambdas returning `Task.FromResult(...)` (`FormAndInputTests.cs:206-214`).

**What NOT to Mock:**
- TentoUI components, `TentoTheme`, `TentoConfigProvider`, `MessageService`, `NotificationService`, `ModalService`, or `CssBuilder`/`DesignTokensParser`—instantiate or register them directly with `Services.AddTentoUI()`.

## Fixtures and Factories

**Test Data:**
- Define small private/nested record or model classes directly inside the test class (`private class TestModel` in `tests/TentoUI.Tests/DataEntry/FormAndInputTests.cs`, `public record StressItem(int Id, string? Name, decimal Value);` in `tests/TentoUI.Tests/Stress/AdversarialStressTests.cs`).
- Construct test data inline within each test method using object initializers and collection expressions.

**Location:**
- Co-located inside individual test files; no shared fixtures directory or external test data files.

## Coverage

**Requirements:** None enforced in `.csproj` or CI (`.github/workflows/release-nuget.yml` runs `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj -c Release` without coverage thresholds).

**View Coverage:**
```bash
dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --collect:"XPlat Code Coverage"
```

## Test Types

**Component & Unit Tests:**
- Render individual and compound Blazor components in bUnit `TestContext`, verify DOM structure, CSS classes, two-way `@bind-Value` callbacks, parameter updates, and pure C# utilities (`DesignTokensParserTests.cs`, `ThemeTests.cs`, `ButtonTests.cs`).

**Accessibility Contract Tests:**
- Dedicated suite in `tests/TentoUI.Tests/Accessibility/` (`A11yContractTests.cs`, `AccessibilityChallengeTests.cs`, `InteractionAccessibilityStressTests.cs`) verifying `role`, `aria-*` attributes, `<label for=...>`, and keyboard interaction contracts across components.

**Stress & Concurrency Tests:**
- Dedicated suite in `tests/TentoUI.Tests/Stress/` (`AdversarialStressTests.cs`, `EmpiricalStressTests.cs`) testing boundary values (`DateTime.MinValue`, `DateTime.MaxValue`), rapid re-renders, and multi-threaded `MessageService` contention using `Task.Run` and `ConcurrentBag<Exception>`.

**E2E Tests:**
- Not used (no Playwright/Selenium/browser E2E project in the repository).

## Common Patterns

**Async Testing:**
```csharp
[Fact]
public async Task AutoComplete_WithSearchProvider_FetchesRemoteResults()
{
    var cut = RenderComponent<AutoComplete>(parameters => parameters
        .Add(p => p.DebounceMs, 0)
        .Add(p => p.SearchProvider, (query, ct) =>
        {
            var list = new List<AutoCompleteOption>
            {
                new("result-1", "First Match"),
                new("result-2", "Second Match")
            };
            return Task.FromResult<IEnumerable<AutoCompleteOption>>(list);
        }));

    var input = cut.Find("input");
    input.Input("match");

    await Task.Delay(50);
    cut.Render();

    var options = cut.FindAll("[role='option']");
    options.Should().HaveCount(2);
}
```
(From `tests/TentoUI.Tests/DataEntry/FormAndInputTests.cs:201-226`)

**Exception / Resilience Testing:**
```csharp
Action actSelect = () => dayCells[0].Click();
actSelect.Should().NotThrow();
```
(From `tests/TentoUI.Tests/Stress/AdversarialStressTests.cs:59-60`)

---

*Testing analysis: 2026-11-25*
