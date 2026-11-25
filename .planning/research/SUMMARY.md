# Project Research Summary

**Project:** TentoUI (.NET 10 Blazor RCL + Tailwind CSS v4 Component Library & WASM Docs)
**Domain:** Ant Design v5-inspired Blazor Razor Class Library, Design-Token Theming Engine, and Live WASM Documentation Host
**Researched:** 2026-11-25
**Confidence:** HIGH (Architecture, Features, Pitfalls grounded in direct codebase inspection; Stack is MEDIUM-HIGH with NuGet/docs verification)

## Executive Summary

TentoUI is an established `.NET 10` Blazor Razor Class Library (`src/TentoUI`, 133 `.razor` files across 6 categories) paired with a standalone Blazor WebAssembly documentation host (`src/TentoUI.Docs`) and a zero-hex Tailwind CSS v4 (`4.3.3`) theming engine. Codebase and ecosystem research shows that TentoUI already achieves ~100% top-level component parity with Ant Design v5 plus 15+ enterprise/AI extensions, so the next milestone should not reinvent core rendering or replace the stack. Instead, it should harden four fragile architectural seams—JS interop lifecycle, monolithic components (`Table.razor`, `TentoMarkupRenderer.cs`), the Tailwind class-extraction/CI pipeline, and `DesignTokensParser.cs`—before expanding runtime theming and closing targeted Ant Design v5 sub-component and form-variant gaps.

The recommended approach sequences foundational stability ahead of feature expansion: first convert `tentoui.js` into a true ES module with per-instance `{ dispose() }` handles (eliminating global singleton overwrites and `DotNetObjectReference` leaks), then split `Table<TItem>` and `TentoMarkupRenderer` into pure testable C# subsystems (`TableState<TItem>`, `MarkupParser`, `MarkupComponentRegistry`), tighten `generate-tentoui-classes.ps1` and NuGet audit/XML doc gates, and establish real-browser verification via `Microsoft.Playwright.Xunit` (`1.65.1`) against an in-process Kestrel static-file host. On that verified baseline, replace the hand-rolled YAML frontmatter parser with `YamlDotNet` (`18.1.0`, trim-safe `YamlStream` or `[YamlStaticContext]`), expand semantic/density/system-dark-mode CSS variables using Tailwind v4 `@theme inline` with explicit fallbacks, and ship high-value P1 Ant Design parity items (`Space.Compact`, `InputVariant`, `Statistic.Countdown`, `Card.Meta`, `Badge.Ribbon`, `Tag.CheckableTag`, `PageHeader`).

The primary risks are silent regressions across RCL boundaries: breaking classic `<script>` vs. ES module `import()` consumers during JS interop migration, dropping dynamic/interpolated Tailwind classes if `generate-tentoui-classes.ps1` is over-tightened, flaky Playwright tests racing Blazor WASM hydration in CI, and breaking consumers who omit `<TentoConfigProvider>` if `@theme inline` CSS variables lack fallback values. Every phase below pairs a concrete verification gate (bUnit `SetupModule` checks, `TableState` unit tests, `tentoui.classes.txt` + `css:build` diffing, and `data-tento-ready` Playwright assertions) to catch these failures before shipping.

## Key Findings

### Recommended Stack

TentoUI's core stack (`.NET 10`, `Microsoft.AspNetCore.Components.Web` `10.0.11`, `Tailwind CSS` `4.3.3`, `bUnit` `1.38.5`, `xUnit` `2.9.2`, `QRCoder` `1.8.1`, `FluentAssertions` `6.12.2` pinned for MIT/Apache licensing) remains unchanged. Three targeted additions and CI tooling upgrades close all identified gaps (see [STACK.md](file:///C:/Users/domin/source/repos/TentoUI/.planning/research/STACK.md)):

**Core technologies (additions):**
- `Microsoft.Playwright.Xunit` `1.65.1`: Real-browser E2E testing for `tentoui.js` interop, focus traps, `Tour`, `AudioPlayer`, `CommandPalette`, and `TableOfContents` — native `dotnet test` execution with Blazor WASM auto-waiting, kept in a separate `tests/TentoUI.E2E.Tests` project with an in-process Kestrel static-file host (`127.0.0.1:0`).
- `YamlDotNet` `18.1.0` (optionally with `Vecc.YamlDotNet.Analyzers.StaticGenerator` `18.1.0`): Spec-compliant YAML 1.1/1.2 parsing for `Design.md` frontmatter in `DesignTokensParser` — replaces the fragile line-by-line parser using trim-safe `YamlStream`/`YamlMappingNode` traversal (or `[YamlStaticContext]`) without Blazor WASM reflection issues.
- Native CSS `color-mix()`, `light-dark()`, and Tailwind v4 `@theme inline`: Runtime palette shade derivation, `prefers-color-scheme` dark mode, and semantic token mapping in `tentoui.theme.css` without rebuilding CSS or emitting redundant inline variables.
- .NET 10 `NuGetAudit` & `CS1591` enforcement: Remove global `NU1902`/`NU1903` suppressions from `TentoUI.Tests.csproj`, gate CI on `dotnet list package --vulnerable --include-transitive`, and incrementally enable `CS1591` XML docs in `TentoUI.csproj`.

**Explicitly avoid:** `FluentAssertions` `8.x+` (commercial license), reflection-only `YamlDotNet` deserialization without `StaticContext`/`YamlStream` (breaks WASM trimming), non-`inline` `@theme` (breaks runtime `--tento-*` overrides), and `Selenium.WebDriver`.

### Expected Features

Catalog audit against Ant Design v5 shows full top-level parity, leaving focused sub-component, form-variant, and theming gaps (see [FEATURES.md](file:///C:/Users/domin/source/repos/TentoUI/.planning/research/FEATURES.md)):

**Must have (table stakes / P1):**
- Hardened `DesignTokensParser` + expanded `TentoTheme` semantic/scale CSS variables (radius, shadow, font size, control height, motion)
- System Dark Mode (`ThemeMode`: `Light`/`Dark`/`System` via `prefers-color-scheme`) + nested `<TentoConfigProvider>` token merging
- `Compact` / High-Density Mode (`DensityMode`) via CSS variable scaling
- `Space.Compact` for attached input/select/button groups
- `InputVariant` (`Outlined`, `Filled`, `Borderless`, `Underlined`) cascaded via `TentoConfigProvider` across `Input`, `TextArea`, `InputNumber`, `Select`, `AutoComplete`, `DatePicker`, `TimePicker`, `Cascader`, `TreeSelect`
- High-value sub-components: `Statistic.Countdown`, `Card.Meta`, `Badge.Ribbon`, `Tag.CheckableTag`, and `PageHeader`

**Should have (competitive / P2):**
- Component-level design tokens (`ComponentTokens`, `--tento-{component}-*`) rolled out incrementally (`Button`, `Input`, `Table`, `Card`, `Modal`)
- `TentoLocale` cascading localization dictionary (`Table`, `Pagination`, `DatePicker`, `Empty`, `Popconfirm`, `Modal`)
- `Masonry` responsive variable-height layout component

**Defer (v2+ / Anti-features):**
- Defer `Design.md` round-trip exporter & preset theme gallery and Tailwind `@utility` helpers to v2+.
- Reject runtime CSS-in-JS (`@ant-design/cssinjs` port), full charting suites, WYSIWYG rich-text editors, Less pipelines, and untyped `object` union props.

### Architecture Approach

TentoUI preserves its 4-layer RCL topology (`TentoUI.Docs` / Consumer -> `TentoUI` Configuration & Extensibility -> `TentoUI` Components -> Browser Runtime & Tailwind v4 Assets) while introducing clean internal boundaries in four high-churn subsystems (see [ARCHITECTURE.md](file:///C:/Users/domin/source/repos/TentoUI/.planning/research/ARCHITECTURE.md)):

**Major components:**
1. `TentoJsModule` + `tentoui.js`: Shared lazy `IJSObjectReference` loader (`./_content/TentoUI/tentoui.js`) with ES module exports returning closure-scoped `{ dispose() }` handles (preserving optional `window.*` compatibility) and standardized `DisposeAsync()` exception guards.
2. `TableState<TItem>` + `Table.razor.cs` + `Table.razor`: Splits the 928-line `Table.razor` into a pure C# filter/sort/paginate/select/expand engine (`TableState<TItem>`, zero Blazor/JS dependencies), a partial code-behind for parameters/callbacks, and lean Razor markup.
3. `MarkupParser` + `MarkupComponentRegistry` + `MarkupDemoDefaults` + `TentoMarkupRenderer`: Decomposes the 1,732-line `TentoMarkupRenderer.cs` into a stateless AST parser, a cached `FrozenDictionary` reflection/closed-generic registry, and a slim `RenderTreeBuilder` host.
4. `TentoTheme` <-> `tentoui.theme.css` + `generate-tentoui-classes.ps1`: Additive `--tento-*` tokens mapped via `@theme inline` with fallbacks, fed by a scoped class extractor that ignores C# identifiers and XML comments.

### Critical Pitfalls

Top risks identified in [PITFALLS.md](file:///C:/Users/domin/source/repos/TentoUI/.planning/research/PITFALLS.md) and their mitigations:

1. **Dual-Mode JS Interop & `DotNetObjectReference` Leaks** — Mixing classic `<script>` loading with ES module `export` causes `SyntaxError` or split singleton state. *Avoid:* Standardize on lazy ES module `import()` via `TentoJsModule` (or an IIFE + thin module wrapper if `<script>` compat is required), return per-instance `{ dispose() }` handles, and eliminate bare `catch { }` and unguarded `async void` handlers.
2. **Breaking `Table<TItem>` Identity or State Transitions** — Splitting `Table.razor` can break `CascadingValue` column registration, `@key` row identity across sorts/filters, or pagination resets. *Avoid:* Keep a single partial-class boundary first, extract pure `TableState<TItem>`, preserve `@key="GetRowKey(item)"`, and run `TableCustomizationTests` + `AdversarialStressTests` after each step.
3. **Over-Tightening `generate-tentoui-classes.ps1`** — Narrowing regexes to only static `class="..."` attributes silently drops C# `switch`/ternary Tailwind classes from `tentoui.classes.txt`. *Avoid:* Extract from all Razor `class` attributes and C# string literals (stripping `{...}` interpolations), filter non-CSS noise, and diff `tentoui.classes.txt` + `npm run css:build` output against baseline.
4. **Flaky Playwright WASM E2E in CI** — Clicking DOM before `.wasm` hydration completes or using naive static servers breaks deep links and triggers false timeouts. *Avoid:* Set a deterministic `data-tento-ready="true"` marker in `MainLayout.razor` `OnAfterRenderAsync`, serve published `wwwroot` via in-process Kestrel with SPA fallback, and fail on any `console.error` or `pageerror`.
5. **`@theme inline` Missing Fallbacks & `DesignTokensParser` Regressions** — Unset `--tento-*` variables without fallbacks render transparent backgrounds when `<TentoConfigProvider>` is omitted. *Avoid:* Always write `var(--tento-token, <fallback>)` in `tentoui.theme.css` and write edge-case `DesignTokensParserTests` fixtures before replacing the parser with `YamlDotNet`.

## Implications for Roadmap

Based on dependency chains in [ARCHITECTURE.md](file:///C:/Users/domin/source/repos/TentoUI/.planning/research/ARCHITECTURE.md), [FEATURES.md](file:///C:/Users/domin/source/repos/TentoUI/.planning/research/FEATURES.md), and [PITFALLS.md](file:///C:/Users/domin/source/repos/TentoUI/.planning/research/PITFALLS.md), a **6-phase roadmap** is recommended:

### Phase 1: JS Interop Hardening & Bug Remediation
**Rationale:** Stateful singletons in `tentoui.js`, `Modal.razor`'s broken ES module fallback, `async void` in `TableOfContents.razor`, and silent `catch` blocks affect existing components and block safe addition of `prefers-color-scheme` listeners or new overlay components.
**Delivers:** `TentoJsModule` helper, ES module `tentoui.js` with per-instance `{ dispose() }` handles (`tentoTour`, `tentoCommandPalette`, throttled `tentoAudio`, `tentoModal`, `tentoToc`), and bug fixes across `Modal`, `Tour`, `MainLayout`, `TableOfContents`, and `TentoConfigProvider`.
**Addresses:** JS interop stability prerequisite for System Dark Mode and overlay components.
**Avoids:** Pitfall 1 (dual-mode JS interop errors, `DotNetObjectReference` leaks, unthrottled `timeupdate` interop).

### Phase 2: Monolithic Component Refactoring (`Table` & `TentoMarkupRenderer`)
**Rationale:** `Table.razor` (928 lines) and `TentoMarkupRenderer.cs` (1,732 lines) are the highest-churn files in the repo. Refactoring them into pure testable units before adding new components prevents regressions and makes registering new generic docs examples trivial.
**Delivers:** `TableState<TItem>` + `Table.razor.cs` + slim `Table.razor`; `MarkupParser` + `MarkupComponentRegistry` + `MarkupDemoDefaults` + slim `TentoMarkupRenderer.cs`; pure xUnit tests for `TableState<TItem>` and `MarkupParser`.
**Implements:** Architecture Patterns 2 & 3.
**Avoids:** Pitfall 2 (`@key` identity loss, `CascadingValue` registration bugs, reflection scan per render).

### Phase 3: Build Pipeline, Security & Quality Gates
**Rationale:** Cleaning `tentoui.classes.txt` and enforcing `NuGetAudit` / `CS1591` before building CI E2E and theming ensures faster Tailwind builds and catches dependency/API issues early.
**Delivers:** Scoped `scripts/generate-tentoui-classes.ps1` with baseline-verified `tentoui.classes.txt`, `FileDropzone` thumbnail concurrency/memory guard, removal of `NU1902`/`NU1903` suppressions in `TentoUI.Tests.csproj`, and incremental `CS1591` XML docs in `TentoUI.csproj`.
**Uses:** `.NET 10` `NuGetAudit` (`dotnet list package --vulnerable --include-transitive`).
**Avoids:** Pitfall 3 (dropped dynamic/interpolated Tailwind utility classes).

### Phase 4: CI & Playwright E2E Testing
**Rationale:** Automated real-browser verification must be in place before modifying theming CSS variables and shipping new interactive components, and `deploy-docs.yml` currently deploys without running tests.
**Delivers:** `tests/TentoUI.E2E.Tests` project (`Microsoft.Playwright.Xunit` `1.65.1` + in-process Kestrel static-file host on `127.0.0.1:0`), `data-tento-ready` hydration marker in `TentoUI.Docs`, E2E coverage for `Modal`, `Tour`, `CommandPalette`, `AudioPlayer`, `TableOfContents`, and a mandatory `dotnet test` + Playwright gate in `.github/workflows/deploy-docs.yml`.
**Uses:** `Microsoft.Playwright.Xunit` `1.65.1`, `Microsoft.AspNetCore.App` Kestrel host, Chromium CLI.
**Avoids:** Pitfall 4 (WASM hydration races, `<base href>` mismatches, missing SPA fallback).

### Phase 5: Theming & Design Token System
**Rationale:** Expanded semantic/scale CSS variables (`TentoTheme`) and a hardened `DesignTokensParser` (`YamlDotNet`) are prerequisites for `DensityMode`, nested `TentoConfigProvider` overrides, `InputVariant`, and `ComponentTokens`.
**Delivers:** `YamlDotNet` `18.1.0` in `DesignTokensParser.cs` (with edge-case test suite), expanded `TentoTheme` / `DarkThemeOptions` / `tentoui.theme.css` (`@theme inline` with fallbacks), `ThemeMode` (`Light`/`Dark`/`System` + `prefers-color-scheme`), nested `<TentoConfigProvider>` merging, `DensityMode` (Compact), and foundational `ComponentTokens`.
**Addresses:** All P1 theming features + `ComponentTokens` foundation (P2).
**Avoids:** Pitfall 5 (missing `@theme inline` fallbacks breaking un-wrapped components, YAML parsing regressions).

### Phase 6: Ant Design Parity & Sub-Components
**Rationale:** With JS interop, `TentoMarkupRenderer`, Playwright E2E, class extraction, and expanded theme tokens all hardened, new components can be built rapidly and verified end-to-end with zero rework.
**Delivers:** `Space.Compact`, `InputVariant` (`Outlined`/`Filled`/`Borderless`/`Underlined`) across all 9 form inputs, `Statistic.Countdown`, `Card.Meta`, `Badge.Ribbon`, `Tag.CheckableTag`, `PageHeader`, plus P2 items (`TentoLocale`, `Masonry`, incremental `ComponentTokens`) as capacity allows — each with bUnit tests, `A11yContractTests`, `TentoMarkupRenderer` registration, and docs pages.
**Addresses:** All P1 component parity features (and P2 extensions).
**Avoids:** Pitfall 6 (overlay clipping in modals/tables, missing `TentoInputBase<TValue>` `EditContext` wiring, missing generic docs registrations).

### Phase Ordering Rationale

- **Dependencies:** `ThemeMode.System` depends on Phase 1's `TentoJsModule` lifecycle; `DensityMode`, `InputVariant`, and `ComponentTokens` depend on Phase 5's expanded `TentoTheme` tokens and nested `TentoConfigProvider`; Phase 6 docs examples depend on Phase 2's `MarkupComponentRegistry` and Phase 3's `generate-tentoui-classes.ps1`.
- **Risk reduction:** High-risk refactors (`tentoui.js`, `Table.razor`, `TentoMarkupRenderer.cs`, `generate-tentoui-classes.ps1`) are isolated into Phases 1–3 and locked down by Phase 4's Playwright E2E gate before any new visual/theming surface area is added in Phases 5–6.

### Research Flags

Phases likely needing deeper research during planning (`/gsd-plan-phase --research-phase <N>`):
- **Phase 4 (CI & Playwright E2E):** Validate exact GitHub Actions workflow steps for `dotnet publish` of `TentoUI.Docs` + `<base href>` handling + Chromium caching in `.github/workflows/deploy-docs.yml`.
- **Phase 5 (Theming & Design Token System):** Validate `YamlDotNet` `18.1.0` `YamlStream` vs. `Vecc.YamlDotNet.Analyzers.StaticGenerator` under Blazor WASM IL trimming (`PublishTrimmed=true`), and design the `ComponentTokens` naming convention across 75+ components.

Phases with standard patterns (skip `--research-phase`):
- **Phase 1 (JS Interop):** Standard Blazor RCL `IJSObjectReference` ES module pattern; codebase targets are already mapped.
- **Phase 2 (Monolithic Refactoring):** Pure C# partial-class and pipeline extraction within existing files.
- **Phase 3 (Build Pipeline & Quality Gates):** Standard PowerShell regex scoping and `.csproj` `NuGetAudit`/`CS1591` configuration.
- **Phase 6 (Sub-Components):** Follows established `TentoComponentBase` / `TentoInputBase<TValue>` and `A11yContractTests` patterns.

## Confidence Assessment

| Area | Confidence | Notes |
|------|------------|-------|
| Stack | MEDIUM | Package versions (`Microsoft.Playwright.Xunit` `1.65.1`, `YamlDotNet` `18.1.0`, `.NET 10` `NuGetAudit`) verified via web search; existing `.csproj`/CSS files inspected directly. |
| Features | HIGH | Grounded in direct audit of all 133 `.razor` files in `src/TentoUI/Components/` and `src/TentoUI/Configuration/` against Ant Design v5 and MudBlazor/FluentUI Blazor. |
| Architecture | HIGH | Directly inspected `tentoui.js` (474 lines), `Table.razor` (928 lines), `TentoMarkupRenderer.cs` (1,732 lines), `tentoui.theme.css`, `TentoUI.targets`, and `generate-tentoui-classes.ps1`. |
| Pitfalls | HIGH | Grounded in `.planning/codebase/CONCERNS.md`, `.planning/codebase/TESTING.md`, `deploy-docs.yml`, and direct inspection of failing/fragile code paths. |

**Overall confidence:** HIGH

### Gaps to Address

- **Trimming & AOT verification for `YamlDotNet` `18.1.0`:** Confirm whether `YamlStream`/`YamlMappingNode` or `Vecc.YamlDotNet.Analyzers.StaticGenerator` produces zero trim warnings under `dotnet publish -c Release` for `TentoUI.Docs` (WASM).
- **Backward compatibility of `tentoui.js` loading:** Confirm during Phase 1 planning whether any external NuGet consumers rely on `<script src="_content/TentoUI/tentoui.js">` (requiring an IIFE + ES module wrapper) or if pure ES module `import()` via `TentoJsModule` is acceptable for the target version.
- **NuGet vulnerability baseline:** Run `dotnet list package --vulnerable --include-transitive` after removing `NU1902`/`NU1903` suppressions in Phase 3 to see which transitive packages (if any) trigger advisories.

## Sources

### Primary (HIGH confidence)
- Direct codebase inspection: `src/TentoUI/wwwroot/tentoui.js`, `src/TentoUI/Components/DataDisplay/Table/Table.razor`, `src/TentoUI.Docs/Components/TentoMarkupRenderer.cs`, `src/TentoUI/Configuration/TentoTheme.cs`, `src/TentoUI/Configuration/TentoConfigProvider.razor`, `src/TentoUI/Configuration/DesignTokensParser.cs`, `src/TentoUI/tailwind/tentoui.theme.css`, `src/TentoUI/build/TentoUI.targets`, `scripts/generate-tentoui-classes.ps1`, `.github/workflows/deploy-docs.yml`
- Project planning context: `.planning/PROJECT.md`, `.planning/codebase/ARCHITECTURE.md`, `.planning/codebase/STRUCTURE.md`, `.planning/codebase/CONCERNS.md`, `.planning/codebase/TESTING.md`

### Secondary (MEDIUM confidence)
- NuGet & official docs (via web search in [STACK.md](file:///C:/Users/domin/source/repos/TentoUI/.planning/research/STACK.md)): `Microsoft.Playwright.Xunit` `1.65.1`, `YamlDotNet` `18.1.0`, `Vecc.YamlDotNet.Analyzers.StaticGenerator` `18.1.0`, Tailwind CSS v4 (`@theme inline`, `@custom-variant dark`, `color-mix()`, `light-dark()`), .NET 10 `NuGetAudit`
- Ecosystem comparisons (in [FEATURES.md](file:///C:/Users/domin/source/repos/TentoUI/.planning/research/FEATURES.md)): Ant Design v5 (`ant.design`), Ant Design Blazor (`antblazor.com`), MudBlazor (`mudblazor.com`)

---
*Research completed: 2026-11-25*
*Ready for roadmap: yes*
