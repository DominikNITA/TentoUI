# Roadmap: TentoUI

## Overview

TentoUI will harden its foundational reliability before expanding theming and component parity. Phases 1–4 eliminate JS interop leaks and silent exception swallowing, decompose the monolithic `Table` and `TentoMarkupRenderer` implementations into pure testable units, tighten Tailwind class extraction and NuGet/XML-doc quality gates, and lock down real-browser behavior with a Playwright E2E CI gate. On that verified baseline, Phases 5–6 upgrade `DesignTokensParser` to `YamlDotNet`, expand semantic/density/dark-mode/component CSS tokens, and ship targeted Ant Design v5 sub-component and form-variant parity.

## Phases

**Phase Numbering:**
- Integer phases (1, 2, 3): Planned milestone work
- Decimal phases (2.1, 2.2): Urgent insertions (marked with INSERTED)

Decimal phases appear between their surrounding integers in numeric order.

- [x] **Phase 1: JS Interop Hardening & Bug Remediation** - Convert `tentoui.js` to an ES module with per-instance `{ dispose }` handles, standardize `TentoJsModule` disposal, throttle audio callbacks, and eliminate silent empty `catch` blocks and `async void` leaks. (completed 2026-11-25)
- [x] **Phase 2: Monolithic Component Refactoring** - Split `Table.razor` into `TableState<TItem>` + `Table.razor.cs` + markup, and decompose `TentoMarkupRenderer.cs` into `MarkupParser`, `MarkupComponentRegistry`, `MarkupDemoDefaults`, and a slim renderer with unit tests. (completed 2026-11-25)
- [x] **Phase 3: Build Pipeline, Security & Quality Gates** - Scope `generate-tentoui-classes.ps1` to real Tailwind candidates, bound `FileDropzone` thumbnail memory/concurrency, remove `NU1902`/`NU1903` suppressions, and enforce `CS1591` XML docs on public APIs. (completed 2026-11-25)
- [x] **Phase 4: CI & Playwright E2E Testing** - Add `TentoUI.E2E.Tests` with an in-process Kestrel host and `data-tento-ready` marker, add bUnit tests for `TentoUI.Docs` interactive components, and gate `.github/workflows/deploy-docs.yml` on `dotnet test`. (completed 2026-11-25)
- [ ] **Phase 5: Theming & Design Token System** - Replace hand-rolled YAML parsing with trim-safe `YamlDotNet`, expand `@theme inline` semantic/scale tokens with fallbacks, and add `ThemeMode` (`Light`/`Dark`/`System`), nested providers, `DensityMode`, and `ComponentTokens`.
- [ ] **Phase 6: Ant Design Parity & Sub-Components** - Implement and document `Space.Compact`, `InputVariant` across 9 form inputs, `Statistic.Countdown`, `Card.Meta`, `Badge.Ribbon`, `Tag.CheckableTag`, `PageHeader`, `TentoLocale`, and `Masonry`.

## Phase Details

### Phase 1: JS Interop Hardening & Bug Remediation
**Goal:** JS interop modules, focus traps, tours, command palettes, audio players, and error handlers operate reliably without leaks, overwrites, or silent failures.
**Mode:** mvp
**Depends on:** Nothing (first phase)
**Requirements:** JSINT-01, JSINT-02, JSINT-03, JSINT-04, JSINT-05, JSINT-06, JSINT-07, JSINT-08
**Success Criteria** (what must be TRUE):
  1. Consumers can use `Modal`, `Tour`, `AudioPlayer`, `CommandPalette`, and `TableOfContents` without a manual `<script>` tag, while classic `<script>` tag consumers continue working via `window.*` bindings.
  2. Opening and closing multiple `<Tour>` instances or disposing an unopened `<Modal>` does not overwrite sibling tour state, invoke unguarded focus-trap releases, or throw unhandled disposal errors.
  3. Navigating between pages in `TentoUI.Docs` disposes `TableOfContents` scroll-spy and `MainLayout` command-palette callbacks cleanly without stale `DotNetObjectReference` invocations or `async void` crashes.
  4. Playing media in `AudioPlayer` updates playback state smoothly with throttled `timeupdate` callbacks rather than flooding Blazor with per-frame re-renders.
  5. Disconnected circuits, canceled tasks, or invalid clipboard/DOM operations in feedback services and typography/upload components surface structured fallback or logging instead of silent empty `catch` blocks.
**Plans:** 3/3 plans complete

Plans:
**Wave 1**
- [x] 01-01-PLAN.md — Core JS interop foundation (`TentoJsModule`, `Modal` focus-trap guard, `tentoui.js` ES module + throttled audio + per-instance handles, `AudioPlayer`/`Voiceform`/`CommandPalette`)

**Wave 2** *(blocked on Wave 1 completion)*
- [x] 01-02-PLAN.md — Per-instance JS handle lifecycle (`Tour`, `MainLayout`, `TableOfContents` navigation cancellation)
- [x] 01-03-PLAN.md — Empty `catch` elimination & structured fallback/logging (`IMessageService`, `INotificationService`, `FileDropzone`, `TentoConfigProvider`, `Text`, `Paragraph`)
**UI hint:** yes

### Phase 2: Monolithic Component Refactoring
**Goal:** `Table<TItem>` and `TentoMarkupRenderer` are decomposed into pure, unit-tested C# subsystems with identical rendering and interaction behavior.
**Mode:** mvp
**Depends on:** Phase 1
**Requirements:** REFAC-01, REFAC-02, REFAC-03, REFAC-04
**Success Criteria** (what must be TRUE):
  1. `Table<TItem>` preserves sorting, filtering, pagination, row selection, row expansion, `@key` row identity, and `CascadingValue` column registration while delegating state transitions to `TableState<TItem>`.
  2. Pure xUnit unit tests verify `TableState<TItem>` filtering, sorting, pagination resets, row selection, and expansion transitions without instantiating a Blazor renderer.
  3. `TentoUI.Docs` renders interactive component examples identically through the separated `MarkupParser`, `MarkupComponentRegistry`, `MarkupDemoDefaults`, and slim `TentoMarkupRenderer` pipeline.
  4. Unit tests for `MarkupParser` and `MarkupComponentRegistry` verify AST parsing, attribute coercion, and closed-generic component resolution independently of `RenderTreeBuilder`.
**Plans:** 2/2 plans complete

Plans:
**Wave 1**
- [x] 02-01-PLAN.md — `Table<TItem>` decomposition (`ITableColumnDescriptor<TItem>`, `TableState<TItem>`, `Table.razor.cs`, declarative `Table.razor` with `@key`, `TableStateTests.cs`)
- [x] 02-02-PLAN.md — `TentoMarkupRenderer` decomposition (`MarkupParser`, `MarkupComponentRegistry`, `MarkupDemoDefaults`, slim `TentoMarkupRenderer`, `MarkupParserTests.cs`, `MarkupComponentRegistryTests.cs`)
**UI hint:** yes

### Phase 3: Build Pipeline, Security & Quality Gates
**Goal:** Tailwind class extraction is noise-free and baseline-verified, thumbnail generation is resource-bounded, and NuGet audit and XML documentation gates pass cleanly.
**Mode:** mvp
**Depends on:** Phase 2
**Requirements:** QUAL-01, QUAL-02, QUAL-03, QUAL-04
**Success Criteria** (what must be TRUE):
  1. Running `scripts/generate-tentoui-classes.ps1` emits only valid Tailwind CSS class candidates from Razor `class` attributes and C# `CssBuilder`/class-literal strings, producing a clean `npm run css:build` output with no dropped utility classes compared to baseline.
  2. Dropping multiple large images into `FileDropzone` generates previews with bounded concurrency and memory allocation without freezing the browser tab.
  3. `dotnet list package --vulnerable --include-transitive` passes cleanly across the solution with `NU1902` and `NU1903` warning suppressions removed from `TentoUI.Tests.csproj`.
  4. Building `TentoUI.csproj` enforces XML documentation on public components, parameters, and services without global `CS1591` suppression.
**Plans:** 11/11 plans complete

Plans:
**Wave 1**
- [x] 03-01-PLAN.md — Scoped Tailwind class extraction (`scripts/generate-tentoui-classes.ps1` + manifest-only CSS parity check)
- [x] 03-03-PLAN.md — NuGet vulnerability remediation (`AngleSharp 1.11.0` pin + `NU1902;NU1903` removal)

**Wave 2** *(blocked on Wave 1 completion)*
- [x] 03-02-PLAN.md — Bounded `FileDropzone` thumbnail generation (`SemaphoreSlim(2, 2)`, `512 KB` cap, `IAsyncDisposable`, `FileDropzoneTests.cs`)

**Wave 3** *(blocked on Wave 1–2 completion)*
- [x] 03-04-PLAN.md — Core `Configuration`, `DependencyInjection`, and `Extensibility` XML documentation (`14` files)
- [x] 03-05-PLAN.md — `Feedback` service interfaces, `Table.razor.cs`, and `Icons` registry XML documentation (`6` files)
- [x] 03-06-PLAN.md — `DataDisplay` enum XML documentation (`14` files: `AvatarEnums.cs`–`TreeEnums.cs`)
- [x] 03-07-PLAN.md — `Table` models and core `DataEntry` XML documentation (`11` files: `TableEnums.cs`, `TableState.cs`, `AutoCompleteEnums.cs`–`RangePickerEnums.cs`)
- [x] 03-08-PLAN.md — Remaining `DataEntry` enum XML documentation (`9` files: `SelectEnums.cs`–`TransferEnums.cs`)
- [x] 03-09-PLAN.md — `Feedback` and `General` enum XML documentation (`10` files)
- [x] 03-10-PLAN.md — `Layout` and `Navigation` XML documentation (`11` files)

**Wave 4** *(blocked on Wave 3 completion)*
- [x] 03-11-PLAN.md — Enable `CS1591` compiler gate in `TentoUI.csproj` and verify full solution build & tests
**UI hint:** yes

### Phase 4: CI & Playwright E2E Testing
**Goal:** Real-browser Playwright E2E tests and `TentoUI.Docs` bUnit tests verify JS interop and interactive docs pages automatically before GitHub Pages deployment.
**Mode:** mvp
**Depends on:** Phase 1, Phase 3
**Requirements:** E2E-01, E2E-02, E2E-03, E2E-04
**Success Criteria** (what must be TRUE):
  1. Running `dotnet test tests/TentoUI.E2E.Tests` launches an in-process Kestrel static-file server (`127.0.0.1:0` with SPA fallback) for `TentoUI.Docs` and waits deterministically on `data-tento-ready` before executing browser assertions.
  2. Playwright E2E tests verify `Modal` focus trap and Escape dismissal, `Tour` spotlight positioning, `CommandPalette` `Ctrl+K` shortcut, `AudioPlayer` playback events, and `TableOfContents` scroll spy in Chromium with zero `console.error` or `pageerror` events.
  3. `TentoUI.Docs` interactive components (`DesignConverter.razor`, `TableOfContents.razor`, `MainLayout.razor`) have passing bUnit test coverage.
  4. `.github/workflows/deploy-docs.yml` runs `dotnet test` (bUnit + Playwright E2E) as a mandatory gate before deploying to GitHub Pages.
**Plans:** 3/3 plans complete

Plans:
**Wave 1**
- [x] 04-01-PLAN.md — Playwright E2E project (`TentoUI.E2E.Tests`), Kestrel `127.0.0.1:0` SPA host, `data-tento-ready` hydration marker, and `Modal`/`Tour`/`CommandPalette`/`AudioPlayer`/`TableOfContents` E2E tests

**Wave 2** *(blocked on Wave 1 completion)*
- [x] 04-02-PLAN.md — Direct bUnit test coverage for `TentoUI.Docs` interactive components (`DesignConverter`, `TableOfContents`, `MainLayout`)

**Wave 3** *(blocked on Wave 1–2 completion)*
- [x] 04-03-PLAN.md — Gate `.github/workflows/deploy-docs.yml` on `dotnet test` (bUnit + Playwright E2E) before GitHub Pages deployment
**UI hint:** yes

### Phase 5: Theming & Design Token System
**Goal:** `DesignTokensParser` is spec-compliant and trim-safe, and `TentoConfigProvider` / `TentoTheme` support expanded semantic/scale tokens, system dark mode, nested overrides, compact density, and component-level tokens.
**Mode:** mvp
**Depends on:** Phase 1, Phase 4
**Requirements:** THEME-01, THEME-02, THEME-03, THEME-04, THEME-05
**Success Criteria** (what must be TRUE):
  1. `DesignTokensParser` parses valid and edge-case `Design.md` YAML frontmatter cleanly using trim-safe `YamlDotNet` and passes expanded `DesignTokensParserTests`.
  2. Consumers who omit `<TentoConfigProvider>` still see properly styled components via explicit fallback values in `tentoui.theme.css` `@theme inline` tokens, while wrapped apps receive expanded surface, border, text, radius, shadow, height, font-size, and motion CSS variables.
  3. Switching `TentoConfigProvider` `ThemeMode` between `Light`, `Dark`, and `System` updates the active theme dynamically (including responding to OS `prefers-color-scheme` changes), and nested `<TentoConfigProvider>` instances inherit and override parent tokens.
  4. Toggling `DensityMode` between `Default` and `Compact` scales control heights and spacing consistently via CSS variables.
  5. Setting `ComponentTokens` on `TentoTheme` overrides `--tento-{component}-*` variables for `Button`, `Input`, `Table`, `Card`, and `Modal` without affecting unrelated components.
**Plans:** 4/4 plans complete

Plans:
**Wave 1**
- [x] 05-01-PLAN.md — Trim-safe `YamlDotNet` `DesignTokensParser` + `DesignConverter` `TryParse` validation (`THEME-01`)
- [x] 05-02-PLAN.md — Expanded `TentoTheme` / `DarkThemeOptions` scale & semantic tokens + `tentoui.theme.css` `@theme inline` fallbacks & nested light isolation (`THEME-02`)

**Wave 2** *(blocked on Wave 1 completion)*
- [x] 05-03-PLAN.md — `ThemeMode` (`Light`/`Dark`/`System`), nested `TentoConfigProvider` inheritance/`MergeOnto`, `DensityMode` (`Default`/`Compact`), and Docs customizer controls (`THEME-03`, `THEME-04`)

**Wave 3** *(blocked on Wave 1–2 completion)*
- [x] 05-04-PLAN.md — Strongly-typed `ComponentTokens` (`Button`, `Input`, `Table`, `Card`, `Modal`), component consumption, Tailwind asset rebuild, and full regression (`THEME-05`)
**UI hint:** yes

### Phase 6: Ant Design Parity & Sub-Components
**Goal:** High-value Ant Design v5 sub-components, form input variants, localization, and responsive layouts are implemented, accessible, tested, and documented in `TentoUI.Docs`.
**Mode:** mvp
**Depends on:** Phase 2, Phase 5
**Requirements:** COMP-01, COMP-02, COMP-03, COMP-04, COMP-05, COMP-06, COMP-07
**Success Criteria** (what must be TRUE):
  1. Developers can group inputs, selects, and buttons inside `<Space.Compact>` with attached borders, shared corner radii, and proper focus z-index layering.
  2. All 9 form entry components (`Input`, `TextArea`, `InputNumber`, `Select`, `AutoComplete`, `DatePicker`, `TimePicker`, `Cascader`, `TreeSelect`) render `Outlined`, `Filled`, `Borderless`, and `Underlined` variants and inherit defaults from `TentoConfigProvider`.
  3. Developers can render `Statistic.Countdown` with live formatted timers and `OnFinish` callbacks, as well as `Card.Meta`, `Badge.Ribbon`, `Tag.CheckableTag`, `PageHeader`, and responsive `Masonry` layouts.
  4. Wrapping sections in `TentoLocale` overrides built-in UI strings across `Table`, `Pagination`, `DatePicker`, `Empty`, `Popconfirm`, and `Modal`.
  5. Every new component ships with passing bUnit tests, `A11yContractTests` coverage, `MarkupComponentRegistry` registration, and interactive `TentoUI.Docs` pages.
**Plans:** 4 plans

Plans:
**Wave 1**
- [x] 05-01-PLAN.md — Trim-safe `YamlDotNet` `DesignTokensParser` + `DesignConverter` `TryParse` validation (`THEME-01`)
- [ ] 05-02-PLAN.md — Expanded `TentoTheme` / `DarkThemeOptions` scale & semantic tokens + `tentoui.theme.css` `@theme inline` fallbacks & nested light isolation (`THEME-02`)

**Wave 2** *(blocked on Wave 1 completion)*
- [ ] 05-03-PLAN.md — `ThemeMode` (`Light`/`Dark`/`System`), nested `TentoConfigProvider` inheritance/`MergeOnto`, `DensityMode` (`Default`/`Compact`), and Docs customizer controls (`THEME-03`, `THEME-04`)

**Wave 3** *(blocked on Wave 1–2 completion)*
- [ ] 05-04-PLAN.md — Strongly-typed `ComponentTokens` (`Button`, `Input`, `Table`, `Card`, `Modal`), component consumption, Tailwind asset rebuild, and full regression (`THEME-05`)
**UI hint:** yes

## Progress

**Execution Order:**
Phases execute in numeric order: 1 → 2 → 3 → 4 → 5 → 6

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. JS Interop Hardening & Bug Remediation | 3/3 | Complete    | 2026-11-25 |
| 2. Monolithic Component Refactoring | 2/2 | Complete    | 2026-11-25 |
| 3. Build Pipeline, Security & Quality Gates | 11/11 | Complete    | 2026-11-25 |
| 4. CI & Playwright E2E Testing | 3/3 | Complete    | 2026-11-25 |
| 5. Theming & Design Token System | 4/4 | Complete    | 2026-11-25 |
| 6. Ant Design Parity & Sub-Components | 0/TBD | Not started | - |
