---
phase: 04-ci-playwright-e2e-testing
plan: 01
subsystem: testing
tags: [playwright, kestrel, blazor-wasm, e2e, xunit]

requires:
  - phase: 01-js-interop-bug-fixes
    provides: Hardened tentoui.js ES module handles (tentoModal, tentoTour, tentoCommandPalette, tentoAudio, tentoToc)
provides:
  - In-process Kestrel static-file server bound to 127.0.0.1:0 with Blazor WASM MIME types and SPA fallback
  - Deterministic data-tento-ready="true" hydration marker on MainLayout.razor
  - Headless Chromium Playwright E2E test suite verifying Modal, Tour, CommandPalette, AudioPlayer, and TableOfContents
affects: [04-03-ci-gate]

actuals:
  tokens: 4575
  tasks: 2
  commits: 2

plan_head_before: 1f6e8de4e366dfd442338cc4ea60bdaf15158e0e
plan_head_after: 539e4dff432dc65372bf6f5dbbac50d8f56acdcc
commits: 2

tech-stack:
  added: [Microsoft.Playwright.Xunit 1.65.1, Microsoft.AspNetCore.App]
  patterns:
    - "ICollectionFixture<DocsE2EFixture> sharing a single Kestrel 127.0.0.1:0 host and headless Chromium IBrowser with per-test IBrowserContext (1440x900)"
    - "Deterministic [data-tento-ready='true'] hydration wait in MainLayout.OnAfterRenderAsync(firstRender: true)"
    - "Per-page Console and PageError listeners asserting zero console.error and zero pageerror events"

key-files:
  created:
    - tests/TentoUI.E2E.Tests/TentoUI.E2E.Tests.csproj
    - tests/TentoUI.E2E.Tests/Usings.cs
    - tests/TentoUI.E2E.Tests/DocsE2EFixture.cs
    - tests/TentoUI.E2E.Tests/DocsInteractivityE2ETests.cs
  modified:
    - src/TentoUI.Docs/Layout/MainLayout.razor
    - TentoUI.slnx

key-decisions:
  - "Resolved published TentoUI.Docs wwwroot via TENTO_E2E_WWWROOT env var, repo output/wwwroot/wwwroot, or on-demand dotnet publish to temp dir"
  - "Used 1440x900 viewport in DocsE2EFixture so xl:block TableOfContents and desktop header controls are visible"

patterns-established:
  - "E2E fixture pattern: shared Kestrel 127.0.0.1:0 + Chromium IBrowser with isolated IBrowserContext per test"

requirements-completed: [E2E-01, E2E-02]

coverage:
  - id: D1
    description: "In-process Kestrel static-file server (127.0.0.1:0 with SPA fallback) and deterministic [data-tento-ready='true'] hydration marker on MainLayout.razor"
    requirement: "E2E-01"
    verification:
      - kind: e2e
        ref: "tests/TentoUI.E2E.Tests/DocsInteractivityE2ETests.cs#Modal_FocusTrapAndEscapeDismissal_WorksWithoutErrors"
        status: pass
    human_judgment: false
  - id: D2
    description: "Playwright E2E tests for Modal, Tour, CommandPalette, AudioPlayer, and TableOfContents in headless Chromium with zero console.error or pageerror events"
    requirement: "E2E-02"
    verification:
      - kind: e2e
        ref: "tests/TentoUI.E2E.Tests/DocsInteractivityE2ETests.cs#Modal_FocusTrapAndEscapeDismissal_WorksWithoutErrors"
        status: pass
      - kind: e2e
        ref: "tests/TentoUI.E2E.Tests/DocsInteractivityE2ETests.cs#Tour_SpotlightPositioning_TracksTargetElementWithoutErrors"
        status: pass
      - kind: e2e
        ref: "tests/TentoUI.E2E.Tests/DocsInteractivityE2ETests.cs#CommandPalette_CtrlKShortcut_OpensFocusesAndDismissesWithoutErrors"
        status: pass
      - kind: e2e
        ref: "tests/TentoUI.E2E.Tests/DocsInteractivityE2ETests.cs#AudioPlayer_PlayAndPause_TogglesPlaybackStateWithoutErrors"
        status: pass
      - kind: e2e
        ref: "tests/TentoUI.E2E.Tests/DocsInteractivityE2ETests.cs#TableOfContents_ScrollSpy_UpdatesActiveSectionWithoutErrors"
        status: pass
    human_judgment: false

duration: 7min
completed: 2026-11-25
status: complete
---

# Phase 04 Plan 01: Playwright E2E Test Infrastructure & Real-Browser Interactivity Suite Summary

**In-process Kestrel `127.0.0.1:0` static host, `data-tento-ready` hydration marker in `MainLayout.razor`, and 5 passing headless Chromium E2E tests covering `Modal`, `Tour`, `CommandPalette`, `AudioPlayer`, and `TableOfContents` with zero console or page errors.**

## Performance

- **Duration:** 7 min
- **Started:** 2026-11-25T13:40:12Z
- **Completed:** 2026-11-25T13:47:10Z
- **Tasks:** 2
- **Files modified:** 6

## Accomplishments
- Added `data-tento-ready="true"` readiness marker to `src/TentoUI.Docs/Layout/MainLayout.razor` after `OnAfterRenderAsync(firstRender: true)` completes `tentoCommandPalette.registerCallback`.
- Created `tests/TentoUI.E2E.Tests` (`Microsoft.Playwright.Xunit` `1.65.1`, `FluentAssertions` `6.12.2`, `Microsoft.AspNetCore.App`) registered in `TentoUI.slnx` with `DocsE2EFixture` hosting `TentoUI.Docs` via Kestrel on `127.0.0.1:0` with WASM MIME types and SPA fallback.
- Verified all five `tentoui.js` behaviors (`Modal` focus trap + Escape, `Tour` spotlight positioning, `CommandPalette` `Ctrl+K` shortcut, `AudioPlayer` play/pause events, `TableOfContents` scroll spy) in headless Chromium (5/5 passed, 0 `console.error`, 0 `pageerror`) while all 379 bUnit tests in `TentoUI.Tests` remain green.

## Task Commits

Each task was committed atomically:

1. **Task 1: End-to-end Playwright E2E tracer — Kestrel host, hydration marker, and Modal E2E test** - `81211c2` (test)
2. **Task 2: Expand Playwright E2E coverage for Tour, CommandPalette, AudioPlayer, and TableOfContents** - `539e4df` (test)

## Files Created/Modified
- `src/TentoUI.Docs/Layout/MainLayout.razor` - Added `_isReady` and `data-tento-ready` attribute after `tentoCommandPalette.registerCallback`
- `TentoUI.slnx` - Registered `tests/TentoUI.E2E.Tests/TentoUI.E2E.Tests.csproj` under `/tests/`
- `tests/TentoUI.E2E.Tests/TentoUI.E2E.Tests.csproj` - Playwright E2E test project targeting `net10.0`
- `tests/TentoUI.E2E.Tests/Usings.cs` - Global usings for `Xunit`, `FluentAssertions`, and `Microsoft.Playwright`
- `tests/TentoUI.E2E.Tests/DocsE2EFixture.cs` - Shared Kestrel `127.0.0.1:0` static-file server, on-demand `dotnet publish` fallback, and Chromium `IBrowser` fixture
- `tests/TentoUI.E2E.Tests/DocsInteractivityE2ETests.cs` - Real-browser E2E tests for `Modal`, `Tour`, `CommandPalette`, `AudioPlayer`, and `TableOfContents`

## Decisions Made
- Resolved published `TentoUI.Docs` `wwwroot` via `TENTO_E2E_WWWROOT` env var, repo `output/wwwroot/wwwroot`, or on-demand `dotnet publish` into a temp directory cleaned up on fixture disposal.
- Configured `1440x900` viewport in `DocsE2EFixture.CreatePageContextAsync()` so `xl:block` `TableOfContents` and desktop header controls are visible.

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered
- Initial run of `Tour_SpotlightPositioning_TracksTargetElementWithoutErrors` read the spotlight `BoundingBoxAsync()` immediately after `.tento-tour-card` text updated, before the spotlight's `transition-all duration-200` and `tentoTour.getRect("#tour-action")` completed. Resolved by awaiting `page.WaitForFunctionAsync(...)` until the spotlight `left` aligns with `#tour-action`.

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness
- `TentoUI.E2E.Tests` is ready for `04-02` (`TentoUI.Docs` bUnit tests) and `04-03` (`deploy-docs.yml` CI gate using `TENTO_E2E_WWWROOT`).

---
*Phase: 04-ci-playwright-e2e-testing*
*Completed: 2026-11-25*

## Self-Check: PASSED
