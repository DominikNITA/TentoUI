---
phase: 03-build-pipeline-security-quality-gates
plan: 03
subsystem: testing
tags: [nuget, angleshaarp, bunit, security, vulnerability-scan]

# Dependency graph
requires: []
provides:
  - "AngleSharp 1.11.0 pinned explicitly in TentoUI.Tests.csproj without GHSA-pgww-w46g-26qg"
  - "NU1902;NU1903 suppressions removed from TentoUI.Tests.csproj"
  - "bunit upgraded from 1.38.5 to 2.15.2 with all 26 test files migrated to bUnit 2.x API"
affects: [ci-gates, testing]

# Actuals (#2632)
actuals:
  tokens: 33690
  tasks: 1
  commits: 1
plan_head_before: 90fb51af85d6cef105129a3722c5e85b2d42d36b
plan_head_after: e4c622177fea31b41771d853a3717f2a7c6bd5a0

# Tech tracking
tech-stack:
  added: ["AngleSharp 1.11.0", "bunit 2.15.2"]
  patterns: ["bUnit 2.x BunitContext and Render<T> / cut.Render(...) test API"]

key-files:
  created: []
  modified:
    - tests/TentoUI.Tests/TentoUI.Tests.csproj
    - tests/TentoUI.Tests/Accessibility/A11yContractTests.cs
    - tests/TentoUI.Tests/Accessibility/AccessibilityChallengeTests.cs
    - tests/TentoUI.Tests/Accessibility/InteractionAccessibilityStressTests.cs
    - tests/TentoUI.Tests/Components/AuditRemediationTests.cs
    - tests/TentoUI.Tests/Components/EnterpriseComponentsTests.cs
    - tests/TentoUI.Tests/Components/ExceptionHardeningTests.cs
    - tests/TentoUI.Tests/Components/HighValueComponentsTests.cs
    - tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs
    - tests/TentoUI.Tests/Components/NewComponentsTests.cs
    - tests/TentoUI.Tests/Components/TentoMarkupRendererTests.cs
    - tests/TentoUI.Tests/Components/V103ComponentsTests.cs
    - tests/TentoUI.Tests/Components/V11ComponentsAndDocsTests.cs
    - tests/TentoUI.Tests/DataDisplay/DataDisplayTests.cs
    - tests/TentoUI.Tests/DataDisplay/QRCodeTests.cs
    - tests/TentoUI.Tests/DataDisplay/TableCustomizationTests.cs
    - tests/TentoUI.Tests/DataEntry/FormAndInputTests.cs
    - tests/TentoUI.Tests/DataEntry/SelectionControlsTests.cs
    - tests/TentoUI.Tests/Feedback/FeedbackTests.cs
    - tests/TentoUI.Tests/General/ButtonTests.cs
    - tests/TentoUI.Tests/General/IconAndDividerTests.cs
    - tests/TentoUI.Tests/General/TypographyTests.cs
    - tests/TentoUI.Tests/Layout/LayoutTests.cs
    - tests/TentoUI.Tests/Navigation/NavigationTests.cs
    - tests/TentoUI.Tests/Stress/AdversarialStressTests.cs
    - tests/TentoUI.Tests/Stress/EmpiricalStressTests.cs
    - tests/TentoUI.Tests/Theming/ThemeTests.cs

key-decisions:
  - "Upgraded bunit from 1.38.5 to 2.15.2 (user decision option-b) because bunit 1.38.5 and 1.40.0 both threw TypeLoadException (missing add_BeforeToggle on HtmlAnchorElementWrapper) against AngleSharp 1.11.0"
  - "Migrated 26 test files from TestContext/RenderComponent/SetParametersAndRender to bUnit 2.x BunitContext/Render"

patterns-established:
  - "Use BunitContext, Render<T>(...), and cut.Render(...) across TentoUI.Tests"

requirements-completed:
  - QUAL-03

coverage:
  - id: D1
    description: "Removed NU1902;NU1903 suppressions, pinned AngleSharp 1.11.0, upgraded bunit to 2.15.2, and verified zero vulnerable packages and 373 passing tests"
    requirement: "QUAL-03"
    verification:
      - kind: unit
        ref: "dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --verbosity minimal"
        status: pass
      - kind: other
        ref: "dotnet list package --vulnerable --include-transitive"
        status: pass
    human_judgment: false

# Metrics
duration: 2min
completed: 2026-11-25
status: complete
---

# Phase 03 Plan 03: Eliminate Transitive AngleSharp Vulnerability Summary

**Pinned `AngleSharp 1.11.0`, upgraded `bunit` from `1.38.5` to `2.15.2` (migrating 26 test files to `BunitContext`/`Render`), and removed `NU1902;NU1903` suppressions with 0 warnings and all 373 tests passing**

## Performance

- **Duration:** 2 min
- **Started:** 2026-11-25T12:52:21Z
- **Completed:** 2026-11-25T12:54:23Z
- **Tasks:** 1
- **Files modified:** 27

## Accomplishments
- Removed `<NoWarn>$(NoWarn);NU1902;NU1903</NoWarn>` from `tests/TentoUI.Tests/TentoUI.Tests.csproj`.
- Added explicit `<PackageReference Include="AngleSharp" Version="1.11.0" />` to eliminate transitive `GHSA-pgww-w46g-26qg`.
- Upgraded `bunit` to `2.15.2` and migrated 26 test files to `BunitContext`, `Render<T>(...)`, and `cut.Render(...)`.
- Verified `dotnet build tests/TentoUI.Tests/TentoUI.Tests.csproj --no-incremental` succeeds with 0 warnings and 0 errors, `dotnet test` passes 373/373 tests, and `dotnet list package --vulnerable --include-transitive` reports zero vulnerable packages across `TentoUI`, `TentoUI.Docs`, and `TentoUI.Tests`.

## Task Commits

Each task was committed atomically:

1. **Task 1: Pin AngleSharp 1.11.0 and remove NU1902/NU1903 suppressions from TentoUI.Tests.csproj** - `e4c6221` (fix)

## Files Created/Modified
- `tests/TentoUI.Tests/TentoUI.Tests.csproj` - Removed `NU1902;NU1903` from `NoWarn`, pinned `AngleSharp 1.11.0`, upgraded `bunit` to `2.15.2`.
- `tests/TentoUI.Tests/**/*.cs` (26 files) - Migrated `TestContext` -> `BunitContext`, `RenderComponent<T>` -> `Render<T>`, and `SetParametersAndRender` -> `Render`.

## Decisions Made
- Upgraded `bunit` to `2.15.2` (per user checkpoint decision `option-b`) after verifying that both `1.38.5` and `1.40.0` failed at runtime with `System.TypeLoadException: Method 'add_BeforeToggle' in type 'Bunit.Web.AngleSharp.HtmlAnchorElementWrapper' ... does not have an implementation` when paired with `AngleSharp 1.11.0`.

## Deviations from Plan

### Plan Deviation (User Checkpoint Decision — Rule 4)

**1. [Rule 4 - Library Upgrade] Upgraded `bunit` from `1.38.5` to `2.15.2` and migrated test APIs**
- **Found during:** Task 1
- **Issue:** Pinning `AngleSharp 1.11.0` with `bunit 1.38.5` (and `1.40.0`, which failed 259/373 tests) caused `TypeLoadException` on `HtmlAnchorElementWrapper.add_BeforeToggle`.
- **Fix:** Per user decision `option-b`, upgraded `bunit` to `2.15.2` and migrated 26 test files from `TestContext`/`RenderComponent`/`SetParametersAndRender` to `BunitContext`/`Render`.
- **Files modified:** `tests/TentoUI.Tests/TentoUI.Tests.csproj` and 26 `.cs` files under `tests/TentoUI.Tests/`.
- **Verification:** `dotnet build --no-incremental` (0 warnings, 0 errors), `dotnet test` (373 passed, 0 failed), `dotnet list package --vulnerable --include-transitive` (0 vulnerable packages).
- **Committed in:** `e4c6221` (Task 1 commit)

## Issues Encountered
- `bunit 1.40.0` was tested first as requested and failed 259/373 tests with `add_BeforeToggle` `TypeLoadException`, confirming `bunit 2.15.2` was required.

## User Setup Required
None - no external service configuration required.

## Next Phase Readiness
- `QUAL-03` is complete; solution builds with zero warnings and zero vulnerable packages.

## Self-Check: PASSED
- `tests/TentoUI.Tests/TentoUI.Tests.csproj` exists and contains `AngleSharp` `1.11.0`, `bunit` `2.15.2`, and no `NU1902`/`NU1903`.
- Commit `e4c6221` exists on `master` and is an ancestor of `HEAD`.

---
*Phase: 03-build-pipeline-security-quality-gates*
*Completed: 2026-11-25*
