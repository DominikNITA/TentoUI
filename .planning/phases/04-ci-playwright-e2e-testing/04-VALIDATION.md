---
phase: "04"
slug: "ci-playwright-e2e-testing"
status: draft
nyquist_compliant: false
wave_0_complete: false
created: "2026-11-25"
---

# Phase 04 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | xUnit `2.9.2` + bUnit `2.15.2` + `Microsoft.Playwright.Xunit` `1.65.1` |
| **Config file** | `tests/TentoUI.Tests/TentoUI.Tests.csproj` & `tests/TentoUI.E2E.Tests/TentoUI.E2E.Tests.csproj` |
| **Quick run command** | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --verbosity minimal` |
| **Full suite command** | `dotnet test TentoUI.slnx -c Release --verbosity minimal` |
| **Estimated runtime** | ~45 seconds |

---

## Sampling Rate

- **After every task commit:** Run `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --verbosity minimal`
- **After every plan wave:** Run `dotnet test TentoUI.slnx -c Release --verbosity minimal`
- **Before `/gsd-verify-work`:** Full suite (379+ bUnit tests + all Playwright E2E tests) must be green
- **Max feedback latency:** 60 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| 04-01-01 | 01 | 1 | E2E-01 | T-04-01 | Loopback-only Kestrel binding (`127.0.0.1:0`) with `PhysicalFileProvider` confinement | E2E | `dotnet test tests/TentoUI.E2E.Tests/TentoUI.E2E.Tests.csproj` | ❌ W0 | ⬜ pending |
| 04-01-02 | 01 | 1 | E2E-02 | T-04-02 | Zero `console.error` and `pageerror` across Modal, Tour, CommandPalette, AudioPlayer, TOC | E2E | `dotnet test tests/TentoUI.E2E.Tests/TentoUI.E2E.Tests.csproj` | ❌ W0 | ⬜ pending |
| 04-02-01 | 02 | 1 | E2E-03 | — | Direct bUnit coverage for `DesignConverter`, `TableOfContents`, `MainLayout` | unit | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj` | ❌ W0 | ⬜ pending |
| 04-03-01 | 03 | 2 | E2E-04 | — | `deploy-docs.yml` gates GitHub Pages deployment on `dotnet test` | CI | `gh workflow` / YAML validation | ✅ (needs update) | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `tests/TentoUI.E2E.Tests/TentoUI.E2E.Tests.csproj` + `DocsE2EFixture.cs` — covers E2E-01
- [ ] `tests/TentoUI.E2E.Tests/DocsInteractivityE2ETests.cs` — covers E2E-02
- [ ] `tests/TentoUI.Tests/Docs/DesignConverterTests.cs`, `TableOfContentsTests.cs`, `MainLayoutTests.cs` — covers E2E-03

---

## Manual-Only Verifications

| Behavior | Requirement | Why Manual | Test Instructions |
|----------|-------------|------------|-------------------|
| GitHub Actions `deploy-docs.yml` end-to-end execution | E2E-04 | Requires GitHub Actions runner on push/PR | Trigger or inspect workflow run on GitHub Actions |

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 60s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
