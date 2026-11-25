---
phase: 04-ci-playwright-e2e-testing
plan: 03
subsystem: ci
tags: [github-actions, ci, playwright, bunit, deploy-docs]

requires:
  - phase: 04-ci-playwright-e2e-testing
    provides: In-process Kestrel Playwright E2E suite (04-01) and Docs bUnit suite (04-02)
provides:
  - Mandatory bUnit and Playwright E2E test gate in .github/workflows/deploy-docs.yml before GitHub Pages assembly and deployment
  - Failure artifact upload for Playwright E2E test results (TestResults/E2E)
affects: [deploy-docs, github-pages]

actuals:
  tokens: 355
  tasks: 1
  commits: 1

plan_head_before: 30b299ec89978e2de3eed6fa68896f73fb22bfc9
plan_head_after: b52b2039276100f4e418a35fc0d0557a8b7724ad
commits: 1

tech-stack:
  added: [actions/upload-artifact@v4]
  patterns:
    - "Publish-once reuse: pass TENTO_E2E_WWWROOT=${{ github.workspace }}/output/wwwroot/wwwroot to TentoUI.E2E.Tests so CI skips redundant dotnet publish"
    - "Sequential test gate before Assemble Multi-Version Site Structure and deploy-pages"

key-files:
  created: []
  modified:
    - .github/workflows/deploy-docs.yml

key-decisions:
  - "Gate deploy-docs.yml sequentially after Publish Blazor WASM Docs and before Assemble Multi-Version Site Structure, reusing output/wwwroot/wwwroot via TENTO_E2E_WWWROOT"
  - "Scope failure artifact upload strictly to TestResults/E2E under if: failure()"

patterns-established:
  - "CI E2E asset reuse: publish Blazor WASM once and pass TENTO_E2E_WWWROOT to Playwright E2E tests"

requirements-completed: [E2E-04]

coverage:
  - id: D4
    description: "CI workflow gate running TentoUI.Tests (bUnit) and TentoUI.E2E.Tests (Playwright Chromium) before GitHub Pages deployment"
    requirement: "E2E-04"
    verification:
      - kind: e2e
        ref: ".github/workflows/deploy-docs.yml"
        status: pass
      - kind: unit
        ref: "TentoUI.slnx"
        status: pass
    human_judgment: false

duration: 2min
completed: 2026-11-25
status: complete
---

# Phase 04 Plan 03: CI Gate for bUnit & Playwright E2E Testing Summary

**Gated `.github/workflows/deploy-docs.yml` on `TentoUI.Tests` (392 bUnit tests) and `TentoUI.E2E.Tests` (5 Playwright Chromium tests against `TENTO_E2E_WWWROOT`) with `TestResults/E2E` failure artifact upload before GitHub Pages assembly.**

## Performance

- **Duration:** 2 min
- **Started:** 2026-11-25T13:51:54Z
- **Completed:** 2026-11-25T13:53:43Z
- **Tasks:** 1
- **Files modified:** 1

## Accomplishments
- Inserted `Run Unit & bUnit Tests`, `Build E2E Tests & Install Playwright Chromium` (`playwright.ps1 install chromium --with-deps`), `Run Playwright E2E Tests` (with `TENTO_E2E_WWWROOT=${{ github.workspace }}/output/wwwroot/wwwroot` and `--results-directory TestResults/E2E`), and `Upload Playwright E2E Artifacts on Failure` (`actions/upload-artifact@v4`, `if: failure()`) into `.github/workflows/deploy-docs.yml` before `Assemble Multi-Version Site Structure`.
- Verified `.github/workflows/deploy-docs.yml` structure and ran the full solution test suite locally (`dotnet test TentoUI.slnx -c Release -m:1 --verbosity minimal`): 392/392 `TentoUI.Tests` passed and 5/5 `TentoUI.E2E.Tests` passed.

## Task Commits

Each task was committed atomically:

1. **Task 1: Gate deploy-docs.yml on bUnit and Playwright E2E tests** - `b52b203` (ci)

## Files Created/Modified
- `.github/workflows/deploy-docs.yml` - Added bUnit test run, Playwright Chromium installation, E2E test run with `TENTO_E2E_WWWROOT`, and failure artifact upload prior to site assembly and GitHub Pages deploy

## Decisions Made
- Placed `TentoUI.Tests` and `TentoUI.E2E.Tests` sequentially after `Publish Blazor WASM Docs` and before `Assemble Multi-Version Site Structure`, reusing `output/wwwroot/wwwroot` via `TENTO_E2E_WWWROOT` to avoid redundant `dotnet publish` work.
- Scoped `actions/upload-artifact@v4` strictly to `path: TestResults/E2E` under `if: failure()`.

## Deviations from Plan

None - plan executed as written.

## Issues Encountered
- Running `dotnet test TentoUI.slnx -c Release --verbosity minimal` with default parallel MSBuild nodes triggered a `CS2012` file lock on `src/TentoUI.Docs/obj/Release/net10.0/TentoUI.Docs.dll` because `TentoUI.E2E.Tests` started its on-demand `dotnet publish` fallback (when `output/wwwroot/wwwroot` is absent) concurrently with `TentoUI.Tests` building `TentoUI.Docs`. Running sequentially (`-m:1`) or setting `TENTO_E2E_WWWROOT` after publishing (as configured in `deploy-docs.yml`) avoids this contention; all 392 bUnit tests and 5 E2E tests passed.

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness
- Phase 4 (`04-ci-playwright-e2e-testing`) is complete across all 3 plans (`04-01`, `04-02`, `04-03`) and ready for phase verification.

---
*Phase: 04-ci-playwright-e2e-testing*
*Completed: 2026-11-25*

## Self-Check: PASSED
- FOUND: `.github/workflows/deploy-docs.yml`
- FOUND: `b52b203`
