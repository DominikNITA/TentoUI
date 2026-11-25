---
phase: 01-js-interop-hardening-bug-remediation
plan: 02
subsystem: ui
tags: [blazor, js-interop, es-modules, bunit, tentoui]

# Dependency graph
requires:
  - phase: 01-js-interop-hardening-bug-remediation
    provides: "TentoJsModule helper and per-instance tentoTour.startTracking / tentoToc.create handles in tentoui.js (01-01)"
provides:
  - "Per-instance _trackerHandle lifecycle and TentoJsModule integration in Tour.razor"
  - "IAsyncDisposable command-palette handle cleanup and safe dark-mode sync in MainLayout.razor"
  - "CancellationTokenSource-backed HandleLocationChangedAsync and per-instance tentoToc handle cleanup in TableOfContents.razor"
  - "bUnit test coverage for multi-Tour isolation, MainLayout disposal, and TableOfContents navigation cancellation"
affects: [01-03, phase-4-e2e]

# Actuals (#2632)
actuals:
  tokens: 6490
  tasks: 3
  commits: 3
plan_head_before: 5e2274264c300f86c607e61463cb242b85b7505e
plan_head_after: d6a757b44d9f9b54e41ed4be3cae557a35c89608

# Tech tracking
tech-stack:
  added: []
  patterns:
    - "Per-instance IJSObjectReference handle disposal before DotNetObjectReference.Dispose(), followed by TentoJsModule.DisposeAsync()"
    - "Synchronous LocationChanged event handler canceling a prior CancellationTokenSource and delegating to Task-returning async handler"

key-files:
  created: []
  modified:
    - src/TentoUI/Components/Feedback/Tour/Tour.razor
    - src/TentoUI.Docs/Layout/MainLayout.razor
    - src/TentoUI.Docs/Components/TableOfContents.razor
    - tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs

key-decisions:
  - "In bUnit, test IJSObjectReference-returning JS interop calls (tentoTour.startTracking, tentoCommandPalette.registerCallback, tentoToc.create) via JSInterop.SetupModule(...) rather than Setup<IJSObjectReference>(...)"

patterns-established:
  - "Cancel and dispose superseded CancellationTokenSource instances in synchronous LocationChanged handlers to eliminate async void crashes"

requirements-completed: [JSINT-04, JSINT-05, JSINT-06]

coverage:
  - id: D1
    description: "Tour.razor isolates concurrent Tour instances with per-instance _trackerHandle, disposes handle on empty TargetSelector or close, and uses TentoJsModule"
    requirement: "JSINT-04"
    verification:
      - kind: unit
        ref: "tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs#Tour_ConcurrentInstances_IsolateTrackerHandles_AndNeverCallStopTracking"
        status: pass
      - kind: unit
        ref: "tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs#Tour_SteppingToEmptyTargetSelector_DisposesTrackerHandleAndClearsTargetRect"
        status: pass
    human_judgment: false
  - id: D2
    description: "MainLayout.razor implements IAsyncDisposable, stores _commandPaletteHandle, disposes it before _dotNetRef.Dispose(), and eliminates bare catch blocks"
    requirement: "JSINT-05"
    verification:
      - kind: unit
        ref: "tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs#MainLayout_DisposeAsync_DisposesCommandPaletteHandle_EvenOnJSDisconnectedException"
        status: pass
    human_judgment: false
  - id: D3
    description: "TableOfContents.razor replaces async void OnLocationChanged with CancellationTokenSource-backed HandleLocationChangedAsync and disposes per-instance _tocHandle before _dotNetRef"
    requirement: "JSINT-06"
    verification:
      - kind: unit
        ref: "tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs#TableOfContents_RapidNavigationAndDisposal_CancelsPendingScansAndDisposesHandle"
        status: pass
      - kind: unit
        ref: "dotnet test --no-restore --verbosity minimal (319/319 passed)"
        status: pass
    human_judgment: false

duration: 5min
completed: 2026-11-25
status: complete
---

# Phase 1 Plan 2: Per-Instance Tour, MainLayout & TableOfContents Lifecycle Hardening Summary

**Per-instance `IJSObjectReference` handle lifecycles for `Tour.razor` (`_trackerHandle`), `MainLayout.razor` (`_commandPaletteHandle` + `IAsyncDisposable`), and `TableOfContents.razor` (`_tocHandle` + `CancellationTokenSource`-guarded navigation)**

## Performance

- **Duration:** ~5 min
- **Started:** 2026-11-25T11:43:48Z
- **Completed:** 2026-11-25T11:48:30Z
- **Tasks:** 3
- **Files modified:** 4

## Accomplishments
- Migrated `Tour.razor` (`src/TentoUI/Components/Feedback/Tour/Tour.razor`) to `TentoJsModule` and per-instance `_trackerHandle` (`tentoTour.startTracking` / `updateSelector` / `dispose`), removing global `tentoTour.stopTracking` calls and empty `catch { }` blocks.
- Migrated `MainLayout.razor` (`src/TentoUI.Docs/Layout/MainLayout.razor`) from `IDisposable` to `IAsyncDisposable`, storing the `IJSObjectReference` returned by `tentoCommandPalette.registerCallback` and disposing it before `_dotNetRef?.Dispose()`, and migrated `ToggleDarkModeAsync` to `tentoTheme.sync` via `TentoJsModule`.
- Replaced `async void OnLocationChanged` in `TableOfContents.razor` (`src/TentoUI.Docs/Components/TableOfContents.razor`) with a synchronous handler canceling/replacing `_navCts` and delegating to `HandleLocationChangedAsync(CancellationToken)`, migrated `tentoToc` calls to a per-instance `_tocHandle`, and ordered `DisposeAsync` cleanup (`_navCts` -> `_tocHandle` -> `_dotNetRef` -> `_jsModule`).
- Added 4 bUnit tests in `tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs` covering concurrent `Tour` isolation, empty-selector `Tour` cleanup, `MainLayout` `DisposeAsync` under `JSDisconnectedException`, and `TableOfContents` rapid navigation cancellation; all 319 tests pass and `TentoUI.Docs` builds with 0 warnings/errors.

## Task Commits

Each task was committed atomically:

1. **Task 1: Migrate Tour.razor to per-instance _trackerHandle and TentoJsModule** - `2216956` (fix)
2. **Task 2: Implement IAsyncDisposable and command-palette handle cleanup in MainLayout.razor** - `23ca94b` (fix)
3. **Task 3: Replace async void OnLocationChanged and use per-instance tentoToc handle in TableOfContents.razor** - `d6a757b` (fix)

## Files Created/Modified
- `src/TentoUI/Components/Feedback/Tour/Tour.razor` - Per-instance `_trackerHandle` lifecycle, `TentoJsModule` integration, and ordered `DisposeAsync`
- `src/TentoUI.Docs/Layout/MainLayout.razor` - `IAsyncDisposable`, `_commandPaletteHandle` cleanup, and `TentoJsModule` dark-mode sync
- `src/TentoUI.Docs/Components/TableOfContents.razor` - `CancellationTokenSource`-backed `HandleLocationChangedAsync` and per-instance `_tocHandle` lifecycle
- `tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs` - Added 4 bUnit tests for `Tour`, `MainLayout`, and `TableOfContents`

## Decisions Made
- Used bUnit's `JSInterop.SetupModule(...)` for mocking `tentoTour.startTracking`, `tentoCommandPalette.registerCallback`, and `tentoToc.create` because bUnit forbids `Setup<IJSObjectReference>(...)` in favor of `SetupModule`.

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered
- Initial `Tour` test setup used `JSInterop.Setup<IJSObjectReference>(...)`, which bUnit rejects with `ArgumentException` directing callers to `SetupModule()`. Switched to `JSInterop.SetupModule(...)` and verified all 319 tests pass.

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness
- Per-instance handle lifecycles for `Tour`, `MainLayout`, and `TableOfContents` are complete and tested; ready for Plan `01-03` (empty `catch` block remediation in `FileDropzone`, `IMessageService`, `INotificationService`, `TentoConfigProvider`, `Text`, and `Paragraph`).

## Self-Check: PASSED
- `src/TentoUI/Components/Feedback/Tour/Tour.razor`: FOUND
- `src/TentoUI.Docs/Layout/MainLayout.razor`: FOUND
- `src/TentoUI.Docs/Components/TableOfContents.razor`: FOUND
- `tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs`: FOUND
- Commits `2216956`, `23ca94b`, `d6a757b`: FOUND in `git log`

---
*Phase: 01-js-interop-hardening-bug-remediation*
*Completed: 2026-11-25*
