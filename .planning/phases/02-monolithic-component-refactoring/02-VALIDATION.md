---
phase: "2"
slug: "monolithic-component-refactoring"
status: draft
nyquist_compliant: false
wave_0_complete: false
created: "2026-11-25"
---

# Phase 2 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | xUnit `2.9.2` + bUnit `1.38.5` + FluentAssertions `6.12.2` |
| **Config file** | `tests/TentoUI.Tests/TentoUI.Tests.csproj` |
| **Quick run command** | `dotnet test tests/TentoUI.Tests --no-restore --filter "FullyQualifiedName~Table\|FullyQualifiedName~Markup"` |
| **Full suite command** | `dotnet test --no-restore --verbosity minimal` |
| **Estimated runtime** | ~1 second |

---

## Sampling Rate

- **After every task commit:** Run `dotnet test tests/TentoUI.Tests --no-restore --filter "FullyQualifiedName~Table|FullyQualifiedName~Markup"`
- **After every plan wave:** Run `dotnet test --no-restore --verbosity minimal`
- **Before `/gsd-verify-work`:** Full suite must be green (325+ tests)
- **Max feedback latency:** 5 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| 02-01-01 | 01 | 1 | REFAC-01, REFAC-02 | T-02-01 | Clamped `PageSize >= 1` and `PageIndex` within `1..TotalPages` | unit | `dotnet test tests/TentoUI.Tests --no-restore --filter "FullyQualifiedName~TableStateTests"` | ❌ W0 | ⬜ pending |
| 02-01-02 | 01 | 1 | REFAC-01 | T-02-01 | `@key` row identity and `TableState<TItem>` delegation | bUnit | `dotnet test tests/TentoUI.Tests --no-restore --filter "FullyQualifiedName~TableCustomizationTests\|FullyQualifiedName~DataDisplayTests"` | ✅ | ⬜ pending |
| 02-02-01 | 02 | 1 | REFAC-03, REFAC-04 | T-02-02 | Bounded AST slicing on malformed/unclosed tags | unit | `dotnet test tests/TentoUI.Tests --no-restore --filter "FullyQualifiedName~MarkupParserTests\|FullyQualifiedName~MarkupComponentRegistryTests"` | ❌ W0 | ⬜ pending |
| 02-02-02 | 02 | 1 | REFAC-03 | T-02-03 | Allowlisted `ResolveAction` without arbitrary code execution | bUnit | `dotnet test tests/TentoUI.Tests --no-restore --filter "FullyQualifiedName~TentoMarkupRendererTests"` | ✅ | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `tests/TentoUI.Tests/DataDisplay/TableStateTests.cs` — pure xUnit stubs for REFAC-02 (no `TestContext`)
- [ ] `tests/TentoUI.Tests/Components/MarkupParserTests.cs` — pure xUnit stubs for REFAC-04 AST parsing & attribute normalization
- [ ] `tests/TentoUI.Tests/Components/MarkupComponentRegistryTests.cs` — pure xUnit stubs for REFAC-04 closed-generic resolution & attribute coercion

---

## Manual-Only Verifications

*All phase behaviors have automated verification.*

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 5s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
