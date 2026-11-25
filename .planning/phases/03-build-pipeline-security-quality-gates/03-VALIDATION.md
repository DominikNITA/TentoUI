---
phase: "3"
slug: "build-pipeline-security-quality-gates"
status: draft
nyquist_compliant: false
wave_0_complete: false
created: "2026-11-25"
---

# Phase 3 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | xUnit 2.9.2 + bUnit 1.38.5 + FluentAssertions 6.12.2 |
| **Config file** | `tests/TentoUI.Tests/TentoUI.Tests.csproj` |
| **Quick run command** | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore` |
| **Full suite command** | `dotnet test TentoUI.slnx` |
| **Estimated runtime** | ~15 seconds |

---

## Sampling Rate

- **After every task commit:** Run `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore`
- **After every plan wave:** Run `dotnet build src/TentoUI/TentoUI.csproj --no-incremental`, `dotnet list package --vulnerable --include-transitive`, and `dotnet test TentoUI.slnx`
- **Before `/gsd-verify-work`:** Full suite must be green and all 4 quality gates (`QUAL-01`..`QUAL-04`) verified
- **Max feedback latency:** 30 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| 03-01-01 | 01 | 1 | QUAL-01 | — | Clean Tailwind candidate extraction with zero C# expression noise and zero dropped utility classes | script + css diff | `pwsh -File scripts/generate-tentoui-classes.ps1; npm --prefix src/TentoUI.Docs run css:build` | ✅ | ⬜ pending |
| 03-02-01 | 02 | 1 | QUAL-02 | T-03-01 | `FileDropzone` thumbnail generation bounded to `SemaphoreSlim(2, 2)` and `512 KB` stream cap with cancellation on clear/dispose | bUnit unit | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --filter "FullyQualifiedName~FileDropzoneTests"` | ❌ W0 | ⬜ pending |
| 03-03-01 | 03 | 1 | QUAL-03 | T-03-02 | `AngleSharp` pinned to `1.11.0`, `NU1902;NU1903` removed, zero vulnerable transitive packages | NuGet audit | `dotnet list package --vulnerable --include-transitive` | ✅ | ⬜ pending |
| 03-04-01 | 04 | 2 | QUAL-04 | — | `CS1591` removed from `TentoUI.csproj` and all public types/parameters/services documented with zero `CS1591` warnings | compiler gate | `dotnet build src/TentoUI/TentoUI.csproj --no-incremental` | ✅ | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `tests/TentoUI.Tests/FileDropzoneTests.cs` — stubs and unit tests for `QUAL-02` (`FileDropzone` rendering, `IBrowserFile` mock thumbnail generation, concurrency bound <= 2, oversized thumbnail stream rejection, and cancellation on `ClearAllFilesAsync` / `DisposeAsync`).

---

## Manual-Only Verifications

*All phase behaviors have automated verification.*

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 30s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
