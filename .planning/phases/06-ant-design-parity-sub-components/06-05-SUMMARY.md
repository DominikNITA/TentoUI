---
phase: 06-ant-design-parity-sub-components
plan: 05
subsystem: ui
tags: [blazor, localization, i18n, tento-locale, config-provider]

# Dependency graph
requires:
  - phase: 06-01
    provides: Extended TentoConfigContext and TentoConfigProvider explicit-tracking cascade
provides:
  - Strongly-typed TentoLocaleOptions and per-component locale models (TableLocale, PaginationLocale, DatePickerLocale, EmptyLocale, PopconfirmLocale, ModalLocale)
  - Standalone <TentoLocale> cascading wrapper with EnUS, DeDE, FrFR, EsES presets and CustomStrings
  - Strict Explicit parameter > TentoLocale > Built-in English default precedence across Table, Pagination, DatePicker, Empty, Popconfirm, and Modal
affects: [docs, theming, localization]

actuals:
  tokens: 10635
  tasks: 2
  commits: 2
  plan_head_before: 20de549b8e88fa56ed3ac05d68825cbad69a047c
  plan_head_after: def01e4aed8526a62fe2741ed2e0c31bb73ac942

# Tech tracking
tech-stack:
  added: []
  patterns:
    - "Cascading localization via TentoLocale / TentoConfigProvider.Locale with MergeOnto inheritance"
    - "Nullable explicit parameter precedence (Explicit ?? ConfigContext?.Locale?.Component.Key ?? Default) preserving empty-string semantics"

key-files:
  created:
    - src/TentoUI/Configuration/TentoLocaleOptions.cs
    - src/TentoUI/Configuration/TentoLocale.razor
    - tests/TentoUI.Tests/Theming/TentoLocaleTests.cs
  modified:
    - src/TentoUI/Configuration/TentoConfigContext.cs
    - src/TentoUI/Configuration/TentoConfigProvider.razor
    - src/TentoUI/Components/DataDisplay/Empty.razor
    - src/TentoUI/Components/DataDisplay/Table/Table.razor
    - src/TentoUI/Components/DataDisplay/Table/Table.razor.cs
    - src/TentoUI/Components/Navigation/Pagination/Pagination.razor
    - src/TentoUI/Components/DataEntry/DatePicker.razor
    - src/TentoUI/Components/Feedback/Popconfirm.razor
    - src/TentoUI/Components/Feedback/Modal.razor

key-decisions:
  - "Placed TentoLocale.razor in @namespace TentoUI to avoid type collision with TentoLocaleOptions in TentoUI.Configuration"
  - "Preserved backward-compatible English defaults when no TentoLocale is cascaded while using TentoLocale.{Component} when cascaded"
  - "Rendered all locale strings and CustomStrings via standard Razor @(...) HTML encoding (never MarkupString)"

patterns-established:
  - "Nullable string parameters for localizable component copy so null falls through to TentoLocale while empty string (e.g. Modal OkText=\"\") remains an explicit override"

requirements-completed: [COMP-05]

coverage:
  - id: D1
    description: "TentoLocaleOptions, <TentoLocale> wrapper with EnUS/DeDE/FrFR/EsES presets, CustomStrings, and TentoConfigProvider.Locale cascade"
    requirement: "COMP-05"
    verification:
      - kind: unit
        ref: "tests/TentoUI.Tests/Theming/TentoLocaleTests.cs#BuiltInPresets_EnUS_DeDE_FrFR_EsES_AreAllPopulated"
        status: pass
      - kind: unit
        ref: "tests/TentoUI.Tests/Theming/TentoLocaleTests.cs#TentoLocale_CustomStrings_ArePreservedAndMergedInNestedProviders"
        status: pass
    human_judgment: false
  - id: D2
    description: "Table, Pagination, DatePicker, Empty, Popconfirm, and Modal resolve strings via Explicit > TentoLocale > English default"
    requirement: "COMP-05"
    verification:
      - kind: unit
        ref: "tests/TentoUI.Tests/Theming/TentoLocaleTests.cs"
        status: pass
    human_judgment: false

# Metrics
duration: 3min
completed: 2026-11-25
status: complete
---

# Phase 06 Plan 05: TentoLocale Localization Foundation Summary

**Cascading `TentoLocale` localization dictionaries (`EnUS`, `DeDE`, `FrFR`, `EsES`, and `CustomStrings`) wired into `TentoConfigProvider`, `<TentoLocale>`, `Table`, `Pagination`, `DatePicker`, `Empty`, `Popconfirm`, and `Modal`**

## Performance

- **Duration:** 3 min
- **Started:** 2026-11-25T18:14:55Z
- **Completed:** 2026-11-25T18:17:53Z
- **Tasks:** 2
- **Files modified:** 12

## Accomplishments
- Created `TentoLocaleOptions` with strongly-typed `TableLocale`, `PaginationLocale`, `DatePickerLocale`, `EmptyLocale`, `PopconfirmLocale`, `ModalLocale`, `CustomStrings`, and `MergeOnto` inheritance for nested providers.
- Created standalone `<TentoLocale>` cascading component with `EnUS`, `DeDE`, `FrFR`, and `EsES` static presets and integrated `Locale` into `TentoConfigContext` and `TentoConfigProvider`.
- Wired `Empty`, `Modal`, `Popconfirm`, `DatePicker`, `Pagination`, and `Table` to resolve UI copy in `Explicit parameter > TentoLocale > English default` order, preserving `Modal.OkText=""` button hiding and XSS-safe Razor `@(...)` encoding.
- Added 11 bUnit tests in `TentoLocaleTests.cs` covering all 6 components, all 4 built-in presets, `TentoConfigProvider.Locale`, `<TentoLocale>`, `CustomStrings` merging, and explicit parameter overrides.

## Task Commits

Each task was committed atomically:

1. **Task 1: End-to-end TentoLocale configuration foundation with Empty tracer slice** - `91245b3` (feat)
2. **Task 2: Wire TentoLocale across Table, Pagination, DatePicker, Popconfirm, and Modal** - `def01e4` (feat)

## Files Created/Modified
- `src/TentoUI/Configuration/TentoLocaleOptions.cs` - Strongly-typed locale models and `MergeOnto` inheritance
- `src/TentoUI/Configuration/TentoLocale.razor` - Standalone `<TentoLocale>` cascading component and `EnUS`/`DeDE`/`FrFR`/`EsES` presets
- `src/TentoUI/Configuration/TentoConfigContext.cs` - Appended `TentoLocaleOptions? Locale = null` parameter
- `src/TentoUI/Configuration/TentoConfigProvider.razor` - Added `Locale` parameter with explicit-tracking and nested merge
- `src/TentoUI/Components/DataDisplay/Empty.razor` - Wired `Description` to `ConfigContext?.Locale?.Empty.Description`
- `src/TentoUI/Components/DataDisplay/Table/Table.razor` - Wired `EmptyText`, `SelectAllText`, and table pagination labels
- `src/TentoUI/Components/DataDisplay/Table/Table.razor.cs` - Made `EmptyText` nullable (`string?`)
- `src/TentoUI/Components/Navigation/Pagination/Pagination.razor` - Wired `TotalText`, `ItemsPerPageText`, and `JumpToText`
- `src/TentoUI/Components/DataEntry/DatePicker.razor` - Wired `Placeholder`, `TodayText`, and `ClearText`
- `src/TentoUI/Components/Feedback/Popconfirm.razor` - Wired `Title`, `OkText`, and `CancelText`
- `src/TentoUI/Components/Feedback/Modal.razor` - Wired `OkText` and `CancelText` while preserving empty-string button hiding
- `tests/TentoUI.Tests/Theming/TentoLocaleTests.cs` - 11 bUnit tests for `TentoLocale` and all 6 localized components

## Decisions Made
- Placed `TentoLocale.razor` in `@namespace TentoUI` so the component name does not collide with `TentoLocaleOptions` in `TentoUI.Configuration`.
- Kept `Table` and `Pagination` default English strings unchanged when no `TentoLocale` is cascaded so existing tests remain unaffected, while applying `TentoLocale` values whenever a locale is cascaded.
- Rendered all locale strings and `CustomStrings` via standard Razor `@(...)` expressions rather than `MarkupString`.

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered

None.

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness
- Phase 06 Plan 05 (`COMP-05`) is complete and verified with 11 passing bUnit tests and 0 build warnings.

## Self-Check: PASSED
- `src/TentoUI/Configuration/TentoLocaleOptions.cs`: FOUND
- `src/TentoUI/Configuration/TentoLocale.razor`: FOUND
- `tests/TentoUI.Tests/Theming/TentoLocaleTests.cs`: FOUND
- Commit `91245b3`: FOUND
- Commit `def01e4`: FOUND

---
*Phase: 06-ant-design-parity-sub-components*
*Completed: 2026-11-25*
