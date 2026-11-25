---
phase: 04-ci-playwright-e2e-testing
plan: 02
subsystem: testing
tags: [bunit, xunit, docs, jsinterop, unit-testing]

requires:
  - phase: 04-ci-playwright-e2e-testing
    provides: MainLayout data-tento-ready attribute and Docs test baseline
provides:
  - Direct bUnit coverage for DesignConverter.razor (presets, dark mode toggle, output tabs, clipboard copy)
  - Direct bUnit coverage for TableOfContents.razor (grouped sections, active highlight, click-to-scroll, disposal)
  - Direct bUnit coverage for MainLayout.razor (data-tento-ready, CommandPalette Ctrl+K toggle, dark mode sync, disposal)
affects: [04-03-ci-gate]

actuals:
  tokens: 2058
  tasks: 2
  commits: 2

plan_head_before: 0ae8e65879976e7914e26a9e69a3d07038a233f8
plan_head_after: 7c4e17121294dff2974c7b851fec2723c5b6b976
commits: 2

tech-stack:
  added: []
  patterns:
    - "Docs bUnit tests inheriting BunitContext with JSRuntimeMode.Loose, Services.AddTentoUI(), and targeted JSInterop.SetupModule/SetupVoid assertions"

key-files:
  created:
    - tests/TentoUI.Tests/Docs/DesignConverterTests.cs
    - tests/TentoUI.Tests/Docs/TableOfContentsTests.cs
    - tests/TentoUI.Tests/Docs/MainLayoutTests.cs
  modified: []

key-decisions:
  - "Asserted DesignConverter C# and JSON output snippets against actual DesignTokens generator output (AddTentoUI and \"TentoTheme\")"

patterns-established:
  - "TentoUI.Tests/Docs namespace for direct BunitContext tests of interactive TentoUI.Docs components"

requirements-completed: [E2E-03]

coverage:
  - id: D3
    description: "Direct bUnit test coverage for DesignConverter.razor, TableOfContents.razor, and MainLayout.razor"
    requirement: "E2E-03"
    verification:
      - kind: unit
        ref: "tests/TentoUI.Tests/Docs/DesignConverterTests.cs"
        status: pass
      - kind: unit
        ref: "tests/TentoUI.Tests/Docs/TableOfContentsTests.cs"
        status: pass
      - kind: unit
        ref: "tests/TentoUI.Tests/Docs/MainLayoutTests.cs"
        status: pass
    human_judgment: false

duration: 3min
completed: 2026-11-25
status: complete
---

# Phase 04 Plan 02: Interactive Docs bUnit Test Coverage Summary

**Direct `BunitContext` test suites for `DesignConverter.razor`, `TableOfContents.razor`, and `MainLayout.razor` (13 new tests, 392/392 total passing in `TentoUI.Tests`).**

## Performance

- **Duration:** 3 min
- **Started:** 2026-11-25T13:48:19Z
- **Completed:** 2026-11-25T13:51:18Z
- **Tasks:** 2
- **Files modified:** 3

## Accomplishments
- Added `DesignConverterTests.cs` (5 tests) covering initial Duolingo preset and Light Variant badge, Modern SaaS & Cyberpunk preset switching, Blazor Razor / CSS Variables / `appsettings.json` tab switching, preview dark mode switch, and `navigator.clipboard.writeText` invocation.
- Added `TableOfContentsTests.cs` (4 tests) covering grouped sections (`Playground`, `Examples (1)`, `API Reference`, `Sections`), `OnActiveSectionChanged` highlight (`border-primary-500`), item click `scrollTo`, and `DisposeAsync` handle cleanup.
- Added `MainLayoutTests.cs` (4 tests) covering `data-tento-ready="true"` after first render, `ToggleCommandPalette` and `Ctrl+K` keyboard toggle for `.tento-command-palette-root`, `tentoTheme.sync` on color mode toggle, and `DisposeAsync` resilience against `JSDisconnectedException`.
- Full `TentoUI.Tests` suite passed: 392/392 tests green, zero regressions.

## Task Commits

Each task was committed atomically:

1. **Task 1: Add bUnit tests for DesignConverter.razor** - `65ca61f` (test)
2. **Task 2: Add bUnit tests for TableOfContents.razor and MainLayout.razor** - `7c4e171` (test)

## Files Created/Modified
- `tests/TentoUI.Tests/Docs/DesignConverterTests.cs` - bUnit tests for `DesignConverter.razor`
- `tests/TentoUI.Tests/Docs/TableOfContentsTests.cs` - bUnit tests for `TableOfContents.razor`
- `tests/TentoUI.Tests/Docs/MainLayoutTests.cs` - bUnit tests for `MainLayout.razor`

## Decisions Made
- Asserted `DesignConverter` C# and JSON output snippets against the actual `DesignTokens.ToCSharpCode()` (`AddTentoUI`) and `DesignTokens.ToJsonConfig()` (`"TentoTheme"`) output.

## Deviations from Plan

None - plan executed as written (minor assertion string adjustment in `DesignConverterTests` to match actual `DesignTokens` output).

## Issues Encountered
- Initial compilation of `DesignConverterTests` and `TableOfContentsTests` hit bUnit 2.15.2 API type differences (`Invocations.Single().Arguments[0]` and `JSRuntimeInvocationHandler` instead of `VoidJSRuntimeInvocationHandler`), resolved immediately before running tests.

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness
- `TentoUI.Tests` (392 tests) is ready to be wired into `.github/workflows/deploy-docs.yml` alongside `TentoUI.E2E.Tests` in `04-03`.

---
*Phase: 04-ci-playwright-e2e-testing*
*Completed: 2026-11-25*

## Self-Check: PASSED
- FOUND: `tests/TentoUI.Tests/Docs/DesignConverterTests.cs`
- FOUND: `tests/TentoUI.Tests/Docs/TableOfContentsTests.cs`
- FOUND: `tests/TentoUI.Tests/Docs/MainLayoutTests.cs`
- FOUND: `65ca61f`
- FOUND: `7c4e171`
