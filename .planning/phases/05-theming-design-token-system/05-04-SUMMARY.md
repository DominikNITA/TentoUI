---
phase: 05-theming-design-token-system
plan: 04
subsystem: theming
tags: [theming, component-tokens, css-variables, tailwind, bunit, playwright]
requires:
  - 05-02
  - 05-03
provides:
  - "ComponentTokensOptions, ButtonTokenOptions, InputTokenOptions, TableTokenOptions, CardTokenOptions, ModalTokenOptions with CustomTokens escape hatches"
  - "Non-null --tento-{component}-* CSS variable emission in TentoTheme.ToCssStyle and MergeOnto support"
  - "Component-level token consumption in Button, Input, Table, Card, and Modal with chained global fallbacks"
  - "Regenerated tentoui.classes.txt (2280 candidate tokens) and minified Tailwind v4 CSS bundle"
  - "ComponentTokensTests unit and bUnit test suite covering THEME-05"
affects:
  - src/TentoUI/Configuration/ComponentTokens.cs
  - src/TentoUI/Configuration/TentoTheme.cs
  - src/TentoUI/Components/General/Button/Button.razor
  - src/TentoUI/Components/DataEntry/Input.razor
  - src/TentoUI/Components/DataDisplay/Table/Table.razor
  - src/TentoUI/Components/DataDisplay/Table/Table.razor.cs
  - src/TentoUI/Components/DataDisplay/Card.razor
  - src/TentoUI/Components/Feedback/Modal.razor
  - src/TentoUI/tailwind/tentoui.classes.txt
  - src/TentoUI.Docs/wwwroot/css/tailwind.min.css
  - tests/TentoUI.Tests/Theming/ComponentTokensTests.cs
tech-stack:
  added: []
  patterns:
    - "Non-null/non-whitespace CSS variable emission in ComponentTokensOptions so unset component tokens fall back to global --tento-* tokens"
    - "Chained CSS var(--tento-{component}-*, var(--tento-*, literal)) fallbacks in Tailwind arbitrary classes and conditional inline styles"
key-files:
  created:
    - src/TentoUI/Configuration/ComponentTokens.cs
    - tests/TentoUI.Tests/Theming/ComponentTokensTests.cs
  modified:
    - src/TentoUI/Configuration/TentoTheme.cs
    - src/TentoUI/Components/General/Button/Button.razor
    - src/TentoUI/Components/DataEntry/Input.razor
    - src/TentoUI/Components/DataDisplay/Table/Table.razor
    - src/TentoUI/Components/DataDisplay/Table/Table.razor.cs
    - src/TentoUI/Components/DataDisplay/Card.razor
    - src/TentoUI/Components/Feedback/Modal.razor
    - src/TentoUI/tailwind/tentoui.classes.txt
    - src/TentoUI.Docs/wwwroot/css/tailwind.min.css
decisions:
  - "Kept existing Button padding/typography utility classes alongside arbitrary CSS-var classes so existing ButtonTests assertions remain intact"
  - "Applied Button BackgroundColor/TextColor/BorderColor via conditional ComputedStyle inline styles when explicitly overridden so Primary/Dashed/Text/Link variants are unaffected by default"
metrics:
  duration: 5min
  completed: 2026-11-25
status: complete
commits: 3
plan_head_before: a8238ce49f657056aad90456de6e4b36b1f6f665
plan_head_after: 329e754c987bba68b03f535e5a7bf5fb1cc1c6d8
actuals:
  tokens: 9200
  tasks: 3
  commits: 3
---

# Phase 05 Plan 04: ComponentTokens & Core Component Token Consumption Summary

Implemented strongly-typed `ComponentTokens` (`Button`, `Input`, `Table`, `Card`, `Modal`, each with `CustomTokens`) on `TentoTheme`, wired non-null `--tento-{component}-*` emission into `ToCssStyle()` and `MergeOnto()`, updated all 5 core components to consume their component-level tokens with global `--tento-*` fallbacks, rebuilt Tailwind assets, and verified the full bUnit + Playwright E2E suites.

## Tasks Completed

| Task | Name | Commit | Files |
| ---- | ---- | ------ | ----- |
| 1 | Create ComponentTokensOptions and wire non-null CSS emission into TentoTheme | `2ef17c7` | `ComponentTokens.cs`, `TentoTheme.cs` |
| 2 | Consume --tento-{component}-* tokens in Button, Input, Table, Card, and Modal and rebuild Tailwind assets | `9103895` | `Button.razor`, `Input.razor`, `Table.razor`, `Table.razor.cs`, `Card.razor`, `Modal.razor`, `tentoui.classes.txt`, `tailwind.min.css` |
| 3 | Create ComponentTokensTests and run full solution + Playwright E2E regression | `329e754` | `ComponentTokensTests.cs` |

## Verification

- `dotnet build src/TentoUI/TentoUI.csproj --no-restore`: Build succeeded, 0 warnings, 0 errors.
- `powershell -ExecutionPolicy Bypass -File scripts/generate-tentoui-classes.ps1`: Wrote 2280 candidate tokens to `tentoui.classes.txt`.
- `npm --prefix src/TentoUI.Docs run css:build`: Tailwind CSS v4.3.3 compiled `tailwind.min.css` in 142ms.
- `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --filter "FullyQualifiedName~ComponentTokensTests" --verbosity minimal`: 5 passed, 0 failed.
- `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --verbosity minimal`: 415 passed, 0 failed, 0 skipped.
- `dotnet test TentoUI.slnx -c Release --verbosity minimal`: `TentoUI.Tests` 415 passed, 0 failed; `TentoUI.E2E.Tests` 5 passed, 0 failed.

## Deviations from Plan

None - plan executed as written (note: `Table.razor.cs` was also updated alongside `Table.razor` since `Table` class builders reside in the partial code-behind, and `powershell` was used in place of `pwsh` on Windows).

## Self-Check: PASSED
