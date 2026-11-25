---
phase: "06"
slug: "ant-design-parity-sub-components"
status: draft
nyquist_compliant: false
wave_0_complete: false
created: "2026-11-25"
---

# Phase 06 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | xUnit `2.9.2` + bUnit `2.15.2` + FluentAssertions `6.12.2` |
| **Config file** | `tests/TentoUI.Tests/TentoUI.Tests.csproj` |
| **Quick run command** | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --filter "FullyQualifiedName~{TestClass}" --verbosity minimal` |
| **Full suite command** | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --verbosity minimal` |
| **Estimated runtime** | ~15 seconds |

---

## Sampling Rate

- **After every task commit:** Run `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --filter "FullyQualifiedName~{RelevantTest}" --verbosity minimal`
- **After every plan wave:** Run `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --verbosity minimal`
- **Before `/gsd-verify-work`:** Full `TentoUI.Tests` suite green + `npm --prefix src/TentoUI.Docs run css:build` clean
- **Max feedback latency:** 20 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| 06-01-01 | 01 | 1 | COMP-02 | — | Standard Razor `@` encoding | unit (bUnit) | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --filter "FullyQualifiedName~InputVariantTests"` | ❌ W0 | ⬜ pending |
| 06-02-01 | 02 | 1 | COMP-01 | — | Standard Razor `@` encoding | unit (bUnit) | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --filter "FullyQualifiedName~SpaceCompactTests"` | ❌ W0 | ⬜ pending |
| 06-03-01 | 03 | 1 | COMP-05 | T-06-01 | `CustomStrings` & locale text rendered via Razor `@(...)`, never `MarkupString` | unit (bUnit) | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --filter "FullyQualifiedName~TentoLocaleTests"` | ❌ W0 | ⬜ pending |
| 06-04-01 | 04 | 2 | COMP-03 | — | `PeriodicTimer` disposed via `IAsyncDisposable`/`IDisposable` | unit (bUnit) | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --filter "FullyQualifiedName~StatisticCountdownTests"` | ❌ W0 | ⬜ pending |
| 06-04-02 | 04 | 2 | COMP-04 | T-06-01 | Titles/subtitles rendered via Razor `@(...)`, never `MarkupString` | unit (bUnit) | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --filter "FullyQualifiedName~ParityComponentsTests"` | ❌ W0 | ⬜ pending |
| 06-05-01 | 05 | 2 | COMP-06 | — | Safe CSS column/gutter styling | unit (bUnit) | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --filter "FullyQualifiedName~MasonryTests"` | ❌ W0 | ⬜ pending |
| 06-06-01 | 06 | 3 | COMP-07 | — | ARIA roles & attributes validated | unit (bUnit/xUnit) | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --filter "FullyQualifiedName~A11yContractTests\|MarkupComponentRegistry"` | ✅ (extend) | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `tests/TentoUI.Tests/DataEntry/InputVariantTests.cs` — stubs for COMP-02
- [ ] `tests/TentoUI.Tests/Layout/SpaceCompactTests.cs` — stubs for COMP-01
- [ ] `tests/TentoUI.Tests/Configuration/TentoLocaleTests.cs` — stubs for COMP-05
- [ ] `tests/TentoUI.Tests/DataDisplay/StatisticCountdownTests.cs` — stubs for COMP-03
- [ ] `tests/TentoUI.Tests/DataDisplay/ParityComponentsTests.cs` — stubs for COMP-04
- [ ] `tests/TentoUI.Tests/Layout/MasonryTests.cs` — stubs for COMP-06

---

## Manual-Only Verifications

| Behavior | Requirement | Why Manual | Test Instructions |
|----------|-------------|------------|-------------------|
| Visual border-radius collapse and focus z-index overlap in `Space.Compact` | COMP-01 | CSS `:focus-within` / `-1px` border geometry | Open `/components/space` in `TentoUI.Docs` and tab through grouped inputs/buttons |
| Responsive `Masonry` column reflow at breakpoints | COMP-06 | Viewport resize layout | Open `/components/masonry` in `TentoUI.Docs` and resize viewport across breakpoints |

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 20s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
