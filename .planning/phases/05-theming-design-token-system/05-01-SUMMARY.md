---
phase: 05-theming-design-token-system
plan: 01
subsystem: theming
tags: [yaml, yamldotnet, design-tokens, parser, blazor, bunit, validation]
status: complete
requires: []
provides:
  - Trim-safe YamlDotNet YamlStream YAML frontmatter parser in DesignTokensParser
  - DesignTokensParser.TryParse(string, out DesignTokens, out string?) validation API
  - Empty-state notice and accessible role="alert" YAML error banner in DesignConverter.razor
affects:
  - 05-02
  - 05-03
  - 05-04
tech-stack:
  added:
    - YamlDotNet 18.1.0
  patterns:
    - Trim-safe YamlStream/YamlMappingNode AST traversal without reflection or DeserializerBuilder
    - TryParse non-throwing error reporting with last-valid preview preservation in Blazor
key-files:
  created: []
  modified:
    - src/TentoUI/TentoUI.csproj
    - src/TentoUI/Configuration/DesignTokensParser.cs
    - src/TentoUI.Docs/Pages/Overview/DesignConverter.razor
    - tests/TentoUI.Tests/Theming/DesignTokensParserTests.cs
    - tests/TentoUI.Tests/Docs/DesignConverterTests.cs
decisions:
  - Used YamlDotNet.RepresentationModel.YamlStream and YamlMappingNode traversal instead of DeserializerBuilder to preserve Blazor WASM trim safety and prevent arbitrary type instantiation (T-05-01)
  - Preserved last-valid or default _tokens/_theme in DesignConverter.razor on TryParse failure so the live preview never crashes while displaying the inline role="alert" banner (T-05-02)
metrics:
  duration: 4min
  completed_date: "2026-11-25"
commits: 2
plan_head_before: d60f1aa9217d71c867b52f47bc6cf1661a5bcd25
plan_head_after: ec87fdab6109e731ea89ec6aae20a320e6794628
actuals:
  tokens: 7078
  tasks: 2
  commits: 2
---

# Phase 05 Plan 01: Spec-Compliant YAML Frontmatter Parser & DesignConverter Validation Summary

**Replaced the hand-rolled line/indentation parser in `DesignTokensParser` with trim-safe `YamlDotNet` `18.1.0` `YamlStream`/`YamlMappingNode` traversal and wired `TryParse` empty and inline `role="alert"` error states into `DesignConverter.razor`.**

## Performance

- **Duration:** ~4 min
- **Started:** 2026-11-25T15:32:40Z
- **Completed:** 2026-11-25T15:36:10Z
- **Tasks:** 2/2
- **Files modified:** 5

## Accomplishments

- Added `YamlDotNet` `18.1.0` to `src/TentoUI/TentoUI.csproj` and verified zero vulnerable packages (`dotnet list package --vulnerable --include-transitive`).
- Rewrote `DesignTokensParser` in `src/TentoUI/Configuration/DesignTokensParser.cs` using `YamlStream` and `YamlMappingNode` AST traversal (zero `DeserializerBuilder` reflection), exposing `TryParse(string markdownOrYaml, out DesignTokens tokens, out string? error)` and delegating `Parse` to `TryParse`.
- Wired `DesignTokensParser.TryParse` into `src/TentoUI.Docs/Pages/Overview/DesignConverter.razor` with `No Design.md input provided` empty-state guidance, accessible `role="alert"` `Invalid YAML frontmatter:` error banner with `leading-relaxed` wrapping, and `break-words` header wrapping.
- Added edge-case YAML tests (inline comments, quoted values, flow mappings, anchors/aliases, numeric/boolean scalars, malformed YAML, empty inputs) in `tests/TentoUI.Tests/Theming/DesignTokensParserTests.cs` and bUnit empty/error/recovery tests in `tests/TentoUI.Tests/Docs/DesignConverterTests.cs` — 18/18 tests passing.

## Task Commits

1. **Task 1: Replace hand-rolled YAML parser with trim-safe YamlDotNet YamlStream and TryParse** - `76f7e09` (feat)
2. **Task 2: Wire TryParse empty and error states into DesignConverter.razor with bUnit tests** - `ec87fda` (feat)

## Deviations from Plan

None - plan executed as written.

## Verification Results

- `dotnet build src/TentoUI/TentoUI.csproj --no-restore`: 0 warnings (including 0 `CS1591`), 0 errors.
- `dotnet list src/TentoUI/TentoUI.csproj package --vulnerable --include-transitive`: 0 vulnerable packages.
- `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore --filter "FullyQualifiedName~DesignTokensParserTests|FullyQualifiedName~DesignConverterTests" --verbosity minimal`: 18 passed, 0 failed, 0 skipped.

## Self-Check: PASSED

- Verified modified files exist on disk (`src/TentoUI/TentoUI.csproj`, `src/TentoUI/Configuration/DesignTokensParser.cs`, `src/TentoUI.Docs/Pages/Overview/DesignConverter.razor`, `tests/TentoUI.Tests/Theming/DesignTokensParserTests.cs`, `tests/TentoUI.Tests/Docs/DesignConverterTests.cs`).
- Verified commits `76f7e09` and `ec87fda` are ancestors of `HEAD`.
