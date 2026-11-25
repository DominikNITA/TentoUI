---
phase: 02-monolithic-component-refactoring
plan: 02
subsystem: docs-markup-renderer
tags: [refactoring, parser, reflection-registry, xunit, bunit]
requires: []
provides:
  - Stateless MarkupNode AST and MarkupParser without RenderTreeBuilder/ComponentBase dependencies
  - Reflection-backed MarkupComponentRegistry with 15 closed-generic defaults, parameter cache, and TryCoerceAttributeValue
  - MarkupDemoDefaults with all 54 component interactive sample fallbacks
  - Slim TentoMarkupRenderer delegating parsing, resolution/coercion, and demo defaults
affects: [TentoUI.Docs, TentoUI.Tests]
tech-stack:
  added: []
  patterns: [stateless-ast-parser, reflection-component-registry, pure-xunit-testing]
key-files:
  created:
    - src/TentoUI.Docs/Components/MarkupParser.cs
    - src/TentoUI.Docs/Components/MarkupComponentRegistry.cs
    - src/TentoUI.Docs/Components/MarkupDemoDefaults.cs
    - tests/TentoUI.Tests/Components/MarkupParserTests.cs
    - tests/TentoUI.Tests/Components/MarkupComponentRegistryTests.cs
  modified:
    - src/TentoUI.Docs/Components/TentoMarkupRenderer.cs
decisions:
  - Fixed MarkupParser.ParseNodes to scan for both '<' and '@*' delimiters so Razor comments outside tags are skipped rather than emitted as text nodes.
  - Kept MarkupDemoDefaults.ApplyDefaults internal with optional callback/overlay delegates so TentoMarkupRenderer remains decoupled from the 54 sample fallbacks.
metrics:
  duration: 4m
  completed: 2026-11-25
status: complete
commits: 2
plan_head_before: 6e3f423d568a26f9a37eb2a1542a52e60a70e524
plan_head_after: 68f360c7b0ebfd5fcf8eea2346f6801bfbd9db8b
actuals:
  tokens: 23042
  tasks: 2
  commits: 2
---

# Phase 2 Plan 02: Decompose TentoMarkupRenderer Summary

Decomposed the 1,732-line `TentoMarkupRenderer.cs` monolith into stateless `MarkupParser`, reflection-backed `MarkupComponentRegistry`, 54-component `MarkupDemoDefaults`, and a 367-line `TentoMarkupRenderer`, backed by 42 pure xUnit tests.

## What Was Built

1. **Task 1 (Tracer, TDD) — `MarkupParser` & `MarkupComponentRegistry`** (`efad577`)
   - Extracted `MarkupNode` and `MarkupParser` (`ParseNodes`, `ParseTagHeader`, `FindTagClosingBracket`, `NormalizeAttributeValue`, `NormalizeEnumString`, `IsVoidElement`, `IsInlineTag`) into `src/TentoUI.Docs/Components/MarkupParser.cs` with zero `RenderTreeBuilder` or `ComponentBase` dependencies.
   - Extracted `MarkupComponentRegistry` (`TryResolveComponent`, `GetParameterProperties`, `TryCoerceAttributeValue`, static assembly scan + 15 closed-generic defaults + parameter property cache) into `src/TentoUI.Docs/Components/MarkupComponentRegistry.cs`.
   - Added 42 pure xUnit tests in `tests/TentoUI.Tests/Components/MarkupParserTests.cs` and `tests/TentoUI.Tests/Components/MarkupComponentRegistryTests.cs` (no `bunit.TestContext` or `RenderTreeBuilder`).

2. **Task 2 — `MarkupDemoDefaults` & Slim `TentoMarkupRenderer`** (`68f360c`)
   - Extracted all 54 component sample fallbacks (preserving `builder.AddAttribute(...)` and `node.Children.Add(...)` mutations) into `src/TentoUI.Docs/Components/MarkupDemoDefaults.cs`.
   - Slimmed `src/TentoUI.Docs/Components/TentoMarkupRenderer.cs` from 1,732 lines to 367 lines, delegating AST parsing to `MarkupParser`, type/parameter/coercion resolution to `MarkupComponentRegistry`, and demo defaults to `MarkupDemoDefaults` while preserving `BuildRenderTree`, `RenderNode`, `RenderDynamicComponent`, and allowlisted `ResolveAction` callbacks.

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 1 - Bug] Fixed Razor comment (`@* ... *@`) scanning in `MarkupParser.ParseNodes`**
- **Found during:** Task 1 (`MarkupParserTests`)
- **Issue:** `ParseNodes` only searched for the next `<` delimiter, causing `@* ... *@` Razor comments outside tags to be emitted as plain `TextContent` nodes instead of being skipped.
- **Fix:** Updated `ParseNodes` to find whichever delimiter (`<` or `@*`) appears first and skip `@* ... *@` blocks cleanly (including unclosed `@*`).
- **Files modified:** `src/TentoUI.Docs/Components/MarkupParser.cs`
- **Commit:** `efad577`

## Verification Results

- `dotnet test tests/TentoUI.Tests --no-restore --filter "FullyQualifiedName~MarkupParserTests|FullyQualifiedName~MarkupComponentRegistryTests" --verbosity minimal` — **42/42 passed** (0 failed).
- `dotnet test tests/TentoUI.Tests --no-restore --filter "FullyQualifiedName~MarkupParserTests|FullyQualifiedName~MarkupComponentRegistryTests|FullyQualifiedName~TentoMarkupRendererTests" --verbosity minimal` — **59/59 passed** (0 failed).
- `dotnet test --no-restore --verbosity minimal` — **373/373 passed** (0 failed, 0 skipped).

## Self-Check: PASSED

All 6 created/modified files exist on disk, both task commits (`efad577`, `68f360c`) are ancestors of `HEAD`, and all 373 tests in the solution pass.
