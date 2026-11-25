---
phase: "1"
slug: "js-interop-hardening-bug-remediation"
status: draft
nyquist_compliant: false
wave_0_complete: false
created: "2026-11-25"
---

# Phase 1 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | xUnit 2.9.2 + bUnit 1.38.5 + FluentAssertions 6.12.2 |
| **Config file** | `tests/TentoUI.Tests/TentoUI.Tests.csproj` |
| **Quick run command** | `dotnet test --no-restore --filter "FullyQualifiedName~JsInteropHardeningTests"` |
| **Full suite command** | `dotnet test --no-restore --verbosity minimal` |
| **Estimated runtime** | ~3 seconds |

---

## Sampling Rate

- **After every task commit:** Run `dotnet test --no-restore --verbosity minimal`
- **After every plan wave:** Run `dotnet test --no-restore --verbosity minimal` + `dotnet build src/TentoUI.Docs/TentoUI.Docs.csproj --no-restore`
- **Before `/gsd-verify-work`:** Full suite must be green + Node ES module/throttle smoke check
- **Max feedback latency:** 5 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| 1-01-01 | 01 | 1 | JSINT-01, JSINT-07 | — | ES module exports + `window.*` bindings + throttled `timeupdate` | unit (Node) | `node --input-type=module -e "import * as m from './src/TentoUI/wwwroot/tentoui.js'; ..."` | ❌ W0 | ⬜ pending |
| 1-01-02 | 01 | 1 | JSINT-02 | — | `TentoJsModule` dual-path interop + safe `DisposeAsync` | unit (bUnit) | `dotnet test --no-restore --filter "FullyQualifiedName~JsInteropHardeningTests"` | ❌ W0 | ⬜ pending |
| 1-02-01 | 02 | 2 | JSINT-03 | — | `Modal` skips `ReleaseFocusTrapAsync` if unopened | unit (bUnit) | `dotnet test --no-restore --filter "FullyQualifiedName~Modal"` | ✅ | ⬜ pending |
| 1-02-02 | 02 | 2 | JSINT-04 | — | Multiple `<Tour>` instances use isolated JS handles | unit (bUnit) | `dotnet test --no-restore --filter "FullyQualifiedName~JsInteropHardeningTests"` | ❌ W0 | ⬜ pending |
| 1-02-03 | 02 | 2 | JSINT-05, JSINT-06 | — | `MainLayout` & `TableOfContents` dispose handles & cancel pending scans | unit (bUnit) | `dotnet test --no-restore --filter "FullyQualifiedName~JsInteropHardeningTests"` | ❌ W0 | ⬜ pending |
| 1-03-01 | 03 | 2 | JSINT-08 | — | Specific exception handling & fallback/logging in services & components | unit (xUnit/bUnit) | `dotnet test --no-restore --filter "FullyQualifiedName~JsInteropHardeningTests"` | ❌ W0 | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs` — covers `TentoJsModule`, `Modal` unopened disposal, multi-`Tour` handle isolation, `MainLayout` `DisposeAsync`, `TableOfContents` navigation cancellation/cleanup, `IMessageService`/`INotificationService` timer disposal, and `Text`/`Paragraph` clipboard error handling.

---

## Manual-Only Verifications

| Behavior | Requirement | Why Manual | Test Instructions |
|----------|-------------|------------|-------------------|
| Real browser ES module loading without `<script>` tag & audio playback smoothness | JSINT-01, JSINT-07 | Real DOM/HTMLAudioElement & browser module loader behavior | Verified in Phase 4 live browser UAT (`TentoUI.Docs` in Chrome DevTools) |

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 5s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
