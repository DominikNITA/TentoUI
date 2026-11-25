---
phase: 05-theming-design-token-system
plan: 02
subsystem: theming
tags: [theming, design-tokens, css-variables, tailwind-v4, dark-mode]
requires: []
provides:
  - "Expanded TentoTheme and DarkThemeOptions scale and semantic properties"
  - "Expanded @theme inline var(--tento-*, <fallback>) defaults in tentoui.theme.css"
  - "Nested [data-theme=\"light\"] dark-variant isolation in tentoui.theme.css"
affects:
  - src/TentoUI/Configuration/TentoTheme.cs
  - src/TentoUI/tailwind/tentoui.theme.css
  - src/TentoUI.Docs/wwwroot/css/tailwind.min.css
  - tests/TentoUI.Tests/Theming/ThemeTests.cs
tech-stack:
  added: []
  patterns:
    - "Zero-hex CSS custom property emission with var(--tento-*, <fallback>) defaults"
    - "Scoped @custom-variant dark with :not([data-theme=\"light\"]) subtree isolation"
key-files:
  created: []
  modified:
    - src/TentoUI/Configuration/TentoTheme.cs
    - src/TentoUI/tailwind/tentoui.theme.css
    - src/TentoUI.Docs/wwwroot/css/tailwind.min.css
    - tests/TentoUI.Tests/Theming/ThemeTests.cs
decisions:
  - "Preserved all 13 original --tento-* tokens and exact dark --tento-text-inverse (#111827) behavior while adding scale/semantic tokens"
  - "Used AppendIfPresent helper in TentoTheme.ToCssStyle() for uniform non-empty CSS variable emission"
  - "Added color-scheme: light/dark rules on .tento-config-provider[data-theme] to isolate native browser controls alongside Tailwind dark: utilities"
metrics:
  duration: 3min
  completed: 2026-11-25
status: complete
commits: 2
plan_head_before: b5968a600bd4b9ba0f2c61fafcc83d338665c0d8
plan_head_after: 9fdcd23b803b98d783c7d9203dcead7a80c2d8a0
actuals:
  tokens: 3500
  tasks: 2
  commits: 2
---

# Phase 05 Plan 02: Expanded Theme Tokens & Nested Light Isolation Summary

Expanded `TentoTheme`, `DarkThemeOptions`, and `tentoui.theme.css` `@theme inline` with semantic surface/border/text, radius, shadow, control height/padding, font-size, and motion tokens with explicit CSS fallbacks and nested `[data-theme="light"]` dark-variant isolation.

## Tasks Completed

| Task | Name | Commit | Key Files |
|------|------|--------|-----------|
| 1 | Expand TentoTheme and DarkThemeOptions with scale and semantic tokens | `a261c6e` | `src/TentoUI/Configuration/TentoTheme.cs`, `tests/TentoUI.Tests/Theming/ThemeTests.cs` |
| 2 | Expand tentoui.theme.css @theme inline fallbacks and isolate nested light @custom-variant dark | `9fdcd23` | `src/TentoUI/tailwind/tentoui.theme.css`, `src/TentoUI.Docs/wwwroot/css/tailwind.min.css` |

## Verification

- `dotnet build src/TentoUI/TentoUI.csproj --no-restore` — 0 warnings (0 `CS1591`), 0 errors.
- `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --filter "FullyQualifiedName~ThemeTests" --verbosity minimal` — 12/12 passed (10 existing + 2 new tests covering expanded scale/semantic tokens and dark overrides/fallbacks).
- `npm --prefix src/TentoUI.Docs run css:build` — exited 0 (`tailwindcss v4.3.3` compiled `wwwroot/css/tailwind.min.css`).

## Deviations from Plan

None - plan executed exactly as written.

## Known Stubs

None.

## Self-Check: PASSED

- `src/TentoUI/Configuration/TentoTheme.cs` — verified on disk and committed (`a261c6e`).
- `tests/TentoUI.Tests/Theming/ThemeTests.cs` — verified on disk and committed (`a261c6e`).
- `src/TentoUI/tailwind/tentoui.theme.css` — verified on disk and committed (`9fdcd23`).
- `src/TentoUI.Docs/wwwroot/css/tailwind.min.css` — verified on disk and committed (`9fdcd23`).
