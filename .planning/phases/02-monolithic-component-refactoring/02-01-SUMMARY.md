---
phase: 02-monolithic-component-refactoring
plan: 01
subsystem: DataDisplay/Table
tags: [blazor, table, refactoring, unit-testing, state-engine]
requires:
  - phase: 01-js-interop-hardening-and-bug-remediation
    provides: Baseline passing test suite and hardened Blazor component lifecycle
provides:
  - ITableColumnDescriptor<TItem> and pure Blazor-independent TableState<TItem> engine
  - ColumnBase<TItem> implementing ITableColumnDescriptor<TItem>
  - Partial Table.razor.cs code-behind delegating state transitions to TableState<TItem>
  - Declarative Table.razor template with CascadingValue column registration and @key row identity
  - Pure xUnit unit tests in TableStateTests.cs (no bUnit TestContext)
affects: [02-02, DataDisplay, Table]
tech-stack:
  added: []
  patterns: [pure-state-engine, partial-razor-code-behind, keyed-row-diffing]
key-files:
  created:
    - src/TentoUI/Components/DataDisplay/Table/TableState.cs
    - src/TentoUI/Components/DataDisplay/Table/Table.razor.cs
    - tests/TentoUI.Tests/DataDisplay/TableStateTests.cs
  modified:
    - src/TentoUI/Components/DataDisplay/Table/TableEnums.cs
    - src/TentoUI/Components/DataDisplay/Table/Table.razor
decisions:
  - "Kept RenderColumnFilterControl and RenderPaginationBar RenderFragment markup helpers in Table.razor @code block while moving all parameters, state, lifecycle, handlers, and CSS/style builders into Table.razor.cs."
  - "Guarded OnParametersSet in Table.razor.cs with _lastPageIndex and _lastPageSize tracking so parent re-renders never overwrite internal PageIndex/PageSize resets triggered by filtering or SetPageSize."
requirements-completed: [REFAC-01, REFAC-02]
status: complete
commits: 2
plan_head_before: b99b6d90cc627bf6e1e05d067de1af165d91e9f6
plan_head_after: d96a85770bb6800dcefa8da1df8ce509532c578f
actuals:
  tasks: 2
  commits: 2
completed: 2026-11-25
---

# Phase 2 Plan 1: Table Decomposition Summary

**Decomposed `Table<TItem>` into a pure Blazor-independent `TableState<TItem>` engine, `Table.razor.cs` partial code-behind, and declarative `Table.razor` with `@key` row identity and pure xUnit coverage.**

## Accomplishments

- **Task 1 (Tracer, TDD) — `ITableColumnDescriptor<TItem>`, `TableState<TItem>`, & `TableStateTests` (`4037e66`):**
  - Created `src/TentoUI/Components/DataDisplay/Table/TableState.cs` with zero `Microsoft.AspNetCore.Components` dependencies, encapsulating column registration, per-column and global search filtering, property/`CustomSorter` sorting, clamped pagination (`EffectivePageSize >= 1`, `PageIndex` within `1..TotalPages`, server-side `TotalCount` passthrough), `Single`/`Multiple` row selection, row expansion, and `BuildQueryState()`.
  - Updated `ColumnBase<TItem>` in `src/TentoUI/Components/DataDisplay/Table/TableEnums.cs` to implement `ITableColumnDescriptor<TItem>` without breaking its public API.
  - Added 6 pure xUnit tests in `tests/TentoUI.Tests/DataDisplay/TableStateTests.cs` using a POCO `TestColumnDescriptor<TItem>` (no `bunit.TestContext`).
- **Task 2 — `Table.razor.cs` & Declarative `Table.razor` (`d96a857`):**
  - Extracted `src/TentoUI/Components/DataDisplay/Table/Table.razor.cs` as `public partial class Table<TItem> : TentoComponentBase`, delegating state transitions to `_state` (`TableState<TItem>`) and guarding `OnParametersSet` against clobbering internal `PageIndex`/`PageSize` resets.
  - Slimmed `src/TentoUI/Components/DataDisplay/Table/Table.razor` to declarative markup preserving `<CascadingValue Value="@this" IsFixed="true">` column registration, `@key="item"` on primary data `<tr>` elements (both `<Virtualize>` and `@foreach`), and `@key="@((item, "expanded"))"` on expanded detail `<tr>` elements.

## Verification

- `dotnet test tests/TentoUI.Tests --no-restore --filter "FullyQualifiedName~TableStateTests" --verbosity minimal` — Passed (6/6).
- `dotnet test tests/TentoUI.Tests --no-restore --filter "FullyQualifiedName~TableStateTests|FullyQualifiedName~TableCustomizationTests|FullyQualifiedName~DataDisplayTests" --verbosity minimal` — Passed (16/16).
- `dotnet test --no-restore --verbosity minimal` — Passed (331/331).

## Deviations from Plan

None - plan executed exactly as written.

## Self-Check: PASSED

- Created/modified files verified on disk (`TableState.cs`, `TableEnums.cs`, `Table.razor.cs`, `Table.razor`, `TableStateTests.cs`).
- Task commits verified in git history (`4037e66`, `d96a857`).
