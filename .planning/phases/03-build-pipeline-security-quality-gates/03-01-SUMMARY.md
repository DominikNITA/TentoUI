---
phase: 03-build-pipeline-security-quality-gates
plan: 01
subsystem: infra
tags: [powershell, tailwindcss, msbuild, build-pipeline]

# Dependency graph
requires: []
provides:
  - Scoped PowerShell 5.1+ Tailwind class extraction script (scripts/generate-tentoui-classes.ps1)
  - Noise-free Tailwind @source class manifest (src/TentoUI/tailwind/tentoui.classes.txt)
affects: [03-build-pipeline-security-quality-gates, nuget-packaging, docs-css-build]

# Actuals
actuals:
  tokens: 108745
  tasks: 2
  commits: 1
plan_head_before: b808e7f998eae4e5e58aaf1ec96a2be4bbd0c4df
plan_head_after: 60e5e380b82735d98ab9d8c12f97e801cf888ecd
commits: 1

# Tech tracking
tech-stack:
  added: []
  patterns:
    - "Single-pass comment/string lexer in PowerShell 5.1+ for extracting Tailwind classes without C# or XML-doc noise"
    - "Differential @tailwindcss/cli parity check (manifest-only @source vs source-direct @source)"

key-files:
  created: []
  modified:
    - scripts/generate-tentoui-classes.ps1
    - src/TentoUI/tailwind/tentoui.classes.txt
    - src/TentoUI.Docs/wwwroot/css/tailwind.min.css

key-decisions:
  - "Used a single-pass regex lexer for comments (@*...*@, /*...*/, //...) and string literals (@\"...\", $\"...\", \"...\") so /* inside MIME strings like image/* is preserved while comments are skipped"
  - "Filtered candidate tokens with case-sensitive lowercase/[@-/[ /2xl: start, balanced brackets/parens, and '=' rejection outside [...] arbitrary selectors"

patterns-established:
  - "Manifest-only Tailwind v4 @source verification: always diff against a temporary source-direct compile since app.tailwind.css scans .razor/.cs directly"

requirements-completed: [QUAL-01]

coverage:
  - id: D1
    description: "Scoped scripts/generate-tentoui-classes.ps1 to Razor class/*Class attributes and C# string literals, reducing tentoui.classes.txt from 9,889 to 2,224 lines with zero C# noise"
    requirement: QUAL-01
    verification:
      - kind: integration
        ref: "powershell -ExecutionPolicy Bypass -File scripts/generate-tentoui-classes.ps1"
        status: pass
      - kind: unit
        ref: "powershell token noise and count check (< 3500 lines, no Contains(/!=)"
        status: pass
    human_judgment: false
  - id: D2
    description: "Verified manifest-only Tailwind v4 compile parity against source-direct compile (1,164/1,164 selectors, 0 missing) and rebuilt TentoUI.Docs tailwind.min.css"
    requirement: QUAL-01
    verification:
      - kind: integration
        ref: "tailwindcss.cmd differential compile (_tmp_manifest.css vs _tmp_source.css) + npm --prefix src/TentoUI.Docs run css:build"
        status: pass
    human_judgment: false

# Metrics
duration: 2min
completed: 2026-11-25
status: complete
---

# Phase 03 Plan 01: Scoped Tailwind Class Extraction Summary

**Scoped `scripts/generate-tentoui-classes.ps1` to Razor `class`/`*Class` attributes and C# string literals, cutting `tentoui.classes.txt` from 9,889 to 2,224 lines with 0 dropped Tailwind selectors (1,164/1,164).**

## Performance

- **Duration:** 2 min
- **Started:** 2026-11-25T12:45:22Z
- **Completed:** 2026-11-25T12:47:07Z
- **Tasks:** 2
- **Files modified:** 3

## Accomplishments
- Replaced raw-file regex scanning in `scripts/generate-tentoui-classes.ps1` with a PowerShell 5.1+-compatible single-pass comment/string lexer, Razor `class`/`*Class` attribute extractor (handling `@(...)` balanced parens), and `$"..."` interpolation handler.
- Reduced `src/TentoUI/tailwind/tentoui.classes.txt` from 9,889 lines to 2,224 lines (2,223 candidate tokens + header) with zero C# identifier, operator (`!=`, `!_columns.Contains(column))`), or XML-doc noise.
- Verified 100% Tailwind v4 compile parity via differential `@tailwindcss/cli` build (`1,164` selectors in source-direct compile, `1,164` selectors in manifest-only compile, `0` missing) and rebuilt `src/TentoUI.Docs/wwwroot/css/tailwind.min.css` (`137,685` bytes).

## Task Commits

Each task was committed atomically:

1. **Task 1: Scope generate-tentoui-classes.ps1 to Razor class attributes and C# string literals** - `60e5e38` (build)
2. **Task 2: Verify manifest-only Tailwind v4 compile parity against source-direct baseline** - Verified with zero changes needed (`0` missing selectors out of `1,164`)

## Files Created/Modified
- `scripts/generate-tentoui-classes.ps1` - Scoped two-stage Razor `class`/`*Class` + C# string literal extractor with Tailwind token validation
- `src/TentoUI/tailwind/tentoui.classes.txt` - Regenerated noise-free Tailwind `@source` manifest (2,223 tokens)
- `src/TentoUI.Docs/wwwroot/css/tailwind.min.css` - Rebuilt minified docs CSS via `npm --prefix src/TentoUI.Docs run css:build`

## Decisions Made
- Used a single-pass regex lexer for comments and string literals so `/*` inside MIME strings (e.g. `image/*`) is never misinterpreted as a block comment start.
- Restricted token validation to lowercase/`!`/`@`/`-`/`[`/`2xl:` starts, balanced `[]`/`()`, and `=` allowed only inside `[...]` arbitrary selectors, eliminating UI prose and C# expressions without losing any arbitrary Tailwind variants.

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered
- Local machine has Windows PowerShell 5.1 (`powershell`) and does not have `pwsh` (PowerShell 7+) installed; script uses pure PowerShell 5.1+ / .NET BCL APIs (`[regex]::new`, `HashSet<string>`, `Set-Content -Encoding utf8`) compatible with both PowerShell 5.1 and `pwsh`.
- `npx --prefix src/TentoUI.Docs @tailwindcss/cli` did not resolve `tailwindcss` in PATH on Windows; invoked `src/TentoUI.Docs/node_modules/.bin/tailwindcss.cmd` directly for the differential parity check.

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness
- `QUAL-01` is complete and verified; ready for remaining Phase 03 plans (`03-02` FileDropzone thumbnail bounding, `03-03` AngleSharp vulnerability pin, `03-04` CS1591 XML docs).

---
*Phase: 03-build-pipeline-security-quality-gates*
*Completed: 2026-11-25*

## Self-Check: PASSED
