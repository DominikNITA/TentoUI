---
phase: 06-ant-design-parity-sub-components
plan: 01
subsystem: ui
tags: [blazor, tailwind, input-variant, config-provider, data-entry, bunit]

# Dependency graph
requires:
  - phase: 05-theming-design-token-system
    provides: TentoConfigProvider explicit-tracking cascade and zero-hex CSS variable architecture
provides:
  - InputVariant enum (Outlined, Filled, Borderless, Underlined)
  - TentoConfigContext and TentoConfigProvider InputVariant cascading default
  - TentoInputBase.Variant, ResolvedVariant, and GetVariantClass(bool useFocusWithin)
  - Variant-faithful styling and data-variant attributes across all 9 form entry components
affects: [06-ant-design-parity-sub-components, docs, theming]

actuals:
  tokens: 8814
  tasks: 2
  commits: 2
plan_head_before: 2c3e55d45c99b6ad0976b1f91b49990e54d32987
plan_head_after: e3ddd44dc16305ba0cd1bee89edf3488e3673bb1

tech-stack:
  added: []
  patterns:
    - "InputVariant exhaustive switch in TentoInputBase.GetVariantClass(useFocusWithin) with zero hardcoded hex colors"
    - "tento-variant-{variant} class and data-variant attribute emitted on form entry controls"

key-files:
  created:
    - src/TentoUI/Configuration/InputVariant.cs
    - tests/TentoUI.Tests/DataEntry/InputVariantTests.cs
  modified:
    - src/TentoUI/Configuration/TentoConfigContext.cs
    - src/TentoUI/Configuration/TentoConfigProvider.razor
    - src/TentoUI/Extensibility/TentoInputBase.cs
    - src/TentoUI/Components/DataEntry/Input.razor
    - src/TentoUI/Components/DataEntry/TextArea.razor
    - src/TentoUI/Components/DataEntry/InputNumber.razor
    - src/TentoUI/Components/DataEntry/Select.razor
    - src/TentoUI/Components/DataEntry/AutoComplete.razor
    - src/TentoUI/Components/DataEntry/DatePicker.razor
    - src/TentoUI/Components/DataEntry/TimePicker.razor
    - src/TentoUI/Components/DataEntry/Cascader/Cascader.razor
    - src/TentoUI/Components/DataEntry/TreeSelect/TreeSelect.razor

key-decisions:
  - "Emit both tento-variant-{variant} class via GetVariantClass() and data-variant attribute on each control for deterministic styling and testability"
  - "Suppress outer box ring on Select._isOpen when ResolvedVariant is Borderless or Underlined so open state stays variant-faithful"

patterns-established:
  - "Form entry components inherit Variant from TentoInputBase<TValue> and delegate border/background/focus/status classes to GetVariantClass(useFocusWithin)"

requirements-completed: [COMP-02]

coverage:
  - id: D1
    description: "InputVariant enum and TentoConfigProvider/TentoConfigContext cascading default with nested inheritance"
    requirement: COMP-02
    verification:
      - kind: unit
        ref: "tests/TentoUI.Tests/DataEntry/InputVariantTests.cs"
        status: pass
    human_judgment: false
  - id: D2
    description: "All 9 form entry components render Outlined, Filled, Borderless, and Underlined variants with variant-faithful Error/Warning states"
    requirement: COMP-02
    verification:
      - kind: unit
        ref: "tests/TentoUI.Tests/DataEntry/InputVariantTests.cs"
        status: pass
    human_judgment: false

duration: 3min
completed: 2026-11-25
status: complete
---

# Phase 06 Plan 01: InputVariant System Summary

**`InputVariant` (`Outlined`, `Filled`, `Borderless`, `Underlined`) cascading via `TentoConfigProvider` and `TentoInputBase.GetVariantClass()` across all 9 form entry controls**

## Performance

- **Duration:** 3 min
- **Started:** 2026-11-25T18:55:57Z
- **Completed:** 2026-11-25T18:58:45Z
- **Tasks:** 2
- **Files modified:** 14

## Accomplishments
- Added `InputVariant` enum with full XML documentation and extended `TentoConfigContext` / `TentoConfigProvider` with explicit-assignment inheritance tracking (`EffectiveInputVariant`).
- Implemented `Variant`, `ResolvedVariant`, and exhaustive-switch `GetVariantClass(bool useFocusWithin = false)` on `TentoInputBase<TValue>` with variant-faithful `Error`/`Warning`/`Success` styling and zero hardcoded hex colors.
- Rolled out `GetVariantClass(...)` and `data-variant` across all 9 form entry components (`Input`, `TextArea`, `InputNumber`, `Select`, `AutoComplete`, `DatePicker`, `TimePicker`, `Cascader`, `TreeSelect`) and verified with 13 new bUnit tests (`428/428` total tests passing).

## Task Commits

Each task was committed atomically:

1. **Task 1: End-to-end InputVariant configuration foundation with Input tracer slice** - `597a84d` (feat)
2. **Task 2: Roll out InputVariant across remaining 8 form entry components** - `e3ddd44` (feat)

## Files Created/Modified
- `src/TentoUI/Configuration/InputVariant.cs` - `InputVariant` enum (`Outlined`, `Filled`, `Borderless`, `Underlined`)
- `src/TentoUI/Configuration/TentoConfigContext.cs` - Added `InputVariant = InputVariant.Outlined` trailing record parameter
- `src/TentoUI/Configuration/TentoConfigProvider.razor` - Added `InputVariant` parameter with `_hasExplicitInputVariant` cascade tracking
- `src/TentoUI/Extensibility/TentoInputBase.cs` - Added `Variant`, `ResolvedVariant`, and `GetVariantClass(bool useFocusWithin = false)`
- `src/TentoUI/Components/DataEntry/Input.razor` - Wired `GetVariantClass(useFocusWithin: true)` and `data-variant`
- `src/TentoUI/Components/DataEntry/TextArea.razor` - Wired `GetVariantClass()` and `data-variant`
- `src/TentoUI/Components/DataEntry/InputNumber.razor` - Wired `GetVariantClass(useFocusWithin: true)` and `data-variant`
- `src/TentoUI/Components/DataEntry/Select.razor` - Wired `GetVariantClass(useFocusWithin: true)` and `data-variant`
- `src/TentoUI/Components/DataEntry/AutoComplete.razor` - Wired `GetVariantClass()` and `data-variant`
- `src/TentoUI/Components/DataEntry/DatePicker.razor` - Wired `GetVariantClass(useFocusWithin: true)` and `data-variant`
- `src/TentoUI/Components/DataEntry/TimePicker.razor` - Wired `GetVariantClass()` and `data-variant`
- `src/TentoUI/Components/DataEntry/Cascader/Cascader.razor` - Wired `GetVariantClass()` and `data-variant`
- `src/TentoUI/Components/DataEntry/TreeSelect/TreeSelect.razor` - Wired `GetVariantClass()` and `data-variant`
- `tests/TentoUI.Tests/DataEntry/InputVariantTests.cs` - Added 13 bUnit tests covering all 9 controls, provider cascade, and status variants

## Decisions Made
- Emit both `tento-variant-{variant}` class via `GetVariantClass()` and `data-variant` attribute on each control for deterministic styling and testability.
- Suppress the outer box `ring-2` on `Select` when `_isOpen` and `ResolvedVariant` is `Borderless` or `Underlined` so open state stays variant-faithful.

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered

None.

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness
- `InputVariant` foundation and all 9 form entry controls are ready for Phase 06 remaining plans (`06-02` through `06-05`).

## Self-Check: PASSED
- Created files verified on disk: `src/TentoUI/Configuration/InputVariant.cs`, `tests/TentoUI.Tests/DataEntry/InputVariantTests.cs`.
- Commits verified in git history: `597a84d`, `e3ddd44`.
- `dotnet build src/TentoUI/TentoUI.csproj --no-restore`: 0 warnings, 0 errors.
- `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-build`: 428 passed, 0 failed, 0 skipped.

---
*Phase: 06-ant-design-parity-sub-components*
*Completed: 2026-11-25*
