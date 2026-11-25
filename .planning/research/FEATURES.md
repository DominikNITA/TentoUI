# Feature Research

**Domain:** Ant Design v5-inspired Blazor Component Library & Design-Token Theming Engine (.NET 10 + Tailwind CSS v4)
**Researched:** 2026-11-25
**Confidence:** HIGH (grounded in `src/TentoUI/Components/` catalog audit, `src/TentoUI/Configuration/` inspection, and Ant Design v5 / Blazor ecosystem comparison)

---

## Existing Catalog Baseline (Gap Analysis Summary)

An audit of `src/TentoUI/Components/` (133 `.razor` files across 6 categories) against the **Ant Design v5** component catalog shows that TentoUI already achieves **~100% top-level component parity** across all six Ant Design v5 categories, and goes beyond Ant Design v5 with 15+ enterprise/AI extensions (`KanbanBoard`, `ChatBubble`, `PromptInput`, `CodeBlock`, `DiffViewer`, `Gauge`, `MeterGroup`, `Sparkline`, `AudioPlayer`, `Voiceform`, `CronBuilder`, `FilterBuilder`, `FormWizard`, `MarkdownEditor`, `SignaturePad`, `StepperForm`, `CommandPalette`, `ContextMenu`, `DataGridVirtual`, `Kbd`, `HotkeyListener`, `CopyButton`).

However, the gap analysis reveals **three concrete areas** where Ant Design v5 users and Blazor developers still hit missing expectations:
1. **Missing Ant Design v5 Sub-Components & Control Variants** (`Space.Compact`, `Statistic.Countdown`, `Card.Meta`, `Badge.Ribbon`, `Tag.CheckableTag`, `PageHeader`, `Masonry`, and `Input`/`Select`/`DatePicker` `Variant` modes).
2. **Missing Ant Design v5 Design-Token & `ConfigProvider` Capabilities** (component-level token overrides, compact/density algorithm, expanded semantic/elevation/radius/motion CSS variables, system dark-mode detection, cascading `Variant`/`Locale`, and hardened `Design.md` YAML parsing).
3. **Component-Level Polish & Localization** (global i18n/locale dictionary for built-in strings in `Pagination`, `DatePicker`, `Table`, `Empty`, `Popconfirm`).

---

## Feature Landscape

### Table Stakes (Users Expect These)

Features users assume exist in an Ant Design v5-inspired Blazor library. Missing these makes the library feel incomplete when migrating from Ant Design or MudBlazor/FluentUI Blazor.

| Feature | Why Expected | Complexity | Notes |
|---------|--------------|------------|-------|
| **`Space.Compact` (Compact Control Grouping)** | Core Ant Design v5 layout pattern replacing `Input.Group` and `Button.Group`; essential for attached search bars, currency inputs (`Select` + `Input`), and split action buttons. | LOW | Implement as `CompactSpace` or `<Space Compact="true">` that strips inner border-radii and collapses double borders via Tailwind `[&>*:not(:first-child)]:...` selectors. |
| **Input/Select/Picker `Variant` Parameter (`Outlined`, `Filled`, `Borderless`, `Underlined`)** | Standard across Ant Design v5.13+ (`Outlined`, `Filled`, `Borderless`) and v5.24+ (`Underlined`), as well as MudBlazor (`Variant`). Users expect to switch form field appearance globally or per-input. | MEDIUM | Add `InputVariant` enum, cascade default via `TentoConfigProvider`, and apply to `Input`, `TextArea`, `InputNumber`, `Select`, `AutoComplete`, `DatePicker`, `TimePicker`, `Cascader`, `TreeSelect`. |
| **Expanded Semantic & Scale CSS Variables (`TentoTheme`)** | Currently `TentoTheme.cs` only emits ~18 CSS variables (brand/surface colors, `--tento-radius-md`, `--tento-font-family`). Ant Design v5 users expect radius scale (`xs`/`sm`/`md`/`lg`), font sizes, shadows/elevation, control heights (`sm`/`md`/`lg`), and motion durations as CSS variables. | MEDIUM | Expand `TentoTheme.ToCssStyle()` and `src/TentoUI/tailwind/tentoui.theme.css` `@theme inline` mappings while keeping zero-hex runtime theming intact. |
| **System Dark Mode (`prefers-color-scheme`) & `ThemeMode` (`Light` / `Dark` / `System`)** | MudBlazor (`GetSystemDarkModeAsync`) and FluentUI Blazor support OS dark-mode detection out of the box. Currently `TentoConfigProvider` only supports `bool DarkMode` and `SyncBodyTheme`. | LOW | Add `ThemeMode` enum + JS interop listener in `tentoui.js` (`tentoTheme.watchSystem`) with proper disposal. |
| **Hardened `DesignTokensParser` (`Design.md` YAML Frontmatter)** | `DesignTokensParser.cs` is a core differentiator, but currently uses a fragile line-by-line parser with YAML edge cases (quoted strings, comments, nested sections, CRLF/LF, unknown keys). | MEDIUM | Harden parser with clean state machine or lightweight YAML frontmatter handling; support full expanded token set + dark overrides. |
| **`Statistic.Countdown` / `Statistic.Timer`** | Expected sub-component of `Statistic` (already in `DataDisplay/Statistic.razor`) for dashboards, OTP resend timers, and SLA/deadline widgets. | LOW | Add `StatisticCountdown.razor` (or `StatisticTimer.razor`) with `Value` (`DateTimeOffset`/`TimeSpan`), `Format`, `OnFinish`, and `TimerType` (`Countdown`/`Countup`), using `PeriodicTimer` cleanly disposed on unmount. |
| **`Card.Meta` (`CardMeta.razor`)** | `Card.razor` and `CardGrid.razor` exist, but Ant Design users routinely use `<Card.Meta>` for avatar + title + description layouts in card grids and dashboards. | LOW | Simple `TentoComponentBase` sub-component matching `ListItemMeta.razor` ergonomics (`Avatar`, `Title`, `Description`, `TitleTemplate`, `DescriptionTemplate`). |
| **`Badge.Ribbon` (`BadgeRibbon.razor`)** | Common Ant Design `Badge` sub-component for "New", "Pro", or status corner ribbons on `Card` and `Image` containers. | LOW | Wrapper component with `Text`, `Color`, `Placement` (`Start`/`End`) over `ChildContent`. |
| **`Tag.CheckableTag` (`CheckableTag.razor`)** | Widely used Ant Design pattern for multi-select filter chips and facet bars alongside `Table` or `FilterBuilder`. | LOW | `TentoComponentBase` or `TentoInputBase<bool>` with `Checked`, `CheckedChanged`, `OnChange`, and keyboard (`Space`/`Enter`) toggle + `aria-pressed`. |
| **Component Localization (`TentoLocale`) via `TentoConfigProvider`** | Enterprise Blazor apps require localized built-in strings ("No Data", "OK", "Cancel", "Select date", "Page X of Y", "Items per page") in `Table`, `Pagination`, `DatePicker`, `Empty`, `Popconfirm`, `Modal`. | MEDIUM | Add `TentoLocale` record/class cascaded via `TentoConfigContext`, defaulting to English with built-in/extensible dictionaries. |

---

### Differentiators (Competitive Advantage)

Features that set TentoUI apart from `ant-design-blazor`, MudBlazor, and FluentUI Blazor, aligned with TentoUI's Core Value (`.NET 10 + Tailwind v4 + Design.md`).

| Feature | Value Proposition | Complexity | Notes |
|---------|-------------------|------------|-------|
| **Component-Level Design Tokens (`ComponentTokens`) in `TentoTheme`** | Brings Ant Design v5's signature per-component token customization (`Button`, `Table`, `Input`, `Modal`, `Card`, `Menu`) to Blazor + Tailwind v4 without CSS-in-JS runtime overhead. | HIGH | Emit scoped `--tento-{component}-{token}` CSS variables from `TentoConfigProvider` (and `Design.md` `components:` section) consumed by component classes with fallback defaults. |
| **Compact / High-Density Algorithm (`DensityMode` / `CompactMode`)** | Mirrors Ant Design v5's `theme.compactAlgorithm`—instantly switches an app or nested `<TentoConfigProvider>` into high-density mode for enterprise admin tables, trading/ops consoles, and dense forms. | MEDIUM | Adjusts `--tento-control-height-*`, `--tento-padding-*`, and `--tento-font-size-*` tokens in `TentoTheme` rather than duplicating CSS rules in every component. |
| **`Design.md` Round-Trip & Live Theme Export** | Turns `Design.md` into a bidirectional AI-and-developer workflow: parse `Design.md` into `TentoTheme`, customize live in `ThemeCustomizerDrawer`, and export valid `Design.md` or CSS variables. | LOW | Extend `DesignTokensParser` with `ToDesignMarkdown(TentoTheme)` and `ToCssVariables(TentoTheme)` helpers. |
| **`PageHeader` Component (AntD Pro / `ant-design-blazor` Parity)** | Ant Design v5 moved `PageHeader` to ProComponents, while `ant-design-blazor` kept it. Providing a clean Tailwind-native `PageHeader` (breadcrumb, back button, title, subtitle, tags, extra actions, footer tabs) accelerates enterprise CRUD page scaffolding. | LOW | Composes existing `Breadcrumb`, `Title`, `Tag`, `Space`, and `Button` components. |
| **`Masonry` Layout Component (Ant Design v6 / Modern Grid)** | Ahead-of-curve layout component for variable-height card feeds, media galleries, and AI output streams where standard `Row`/`Col` leaves vertical gaps. | MEDIUM | CSS multi-column / flex-column distribution with responsive `Columns` (`Dictionary<Breakpoint, int>` or breakpoint params) and `Gutter`. |
| **Cascading `ComponentDisabled` & Reduced Motion (`MotionEnabled`) on `TentoConfigProvider`** | Lets developers disable entire form sections or respect `prefers-reduced-motion` / disable ripple/micro-animations globally via `TentoConfigProvider`. | LOW | Add `Disabled` and `MotionEnabled` to `TentoConfigContext`; components read `ConfigContext?.Disabled` and `tento-animate-*` respects `--tento-motion-duration`. |
| **Nested Scoped `<TentoConfigProvider>` Overrides** | Allows a dark sidebar or high-density data panel inside a light-mode page by nesting `<TentoConfigProvider>` with partial token overrides (inheriting parent tokens rather than resetting to defaults). | MEDIUM | Merge `ParentConfigContext` with local `Theme` / `DarkMode` / `Density` overrides in `TentoConfigProvider`. |

---

### Anti-Features (Commonly Requested, Often Problematic)

Features that seem appealing on paper but create severe maintenance, bundle-size, or architectural problems for a .NET 10 + Tailwind v4 Blazor library.

| Anti-Feature | Why Requested | Why Problematic | Alternative |
|--------------|---------------|-----------------|-------------|
| **Runtime CSS-in-JS Engine (`@ant-design/cssinjs` Port)** | Ant Design v5 React uses CSS-in-JS to compute styles dynamically in JS. | Breaks Tailwind v4 `@theme inline` ergonomics, adds heavy JS/C# hashing overhead, hurts Blazor SSR/WASM startup, and fights utility-first styling. | Use CSS custom properties (`--tento-*`) emitted by `TentoConfigProvider` + Tailwind v4 `@theme inline` + `tentoui.theme.css`. |
| **Full Charting / Data Visualization Suite (`Ant Design Charts` / G2Plot)** | Dashboards need bar, line, pie, radar, and heatmap charts. | Building and maintaining a full SVG/Canvas charting engine (or wrapping G2Plot JS) is massive scope creep with high JS interop surface area. | Keep lightweight micro-visualizations (`Sparkline`, `Gauge`, `MeterGroup`) and document integration with dedicated Blazor charting libs (e.g., ApexCharts, ScottPlot). |
| **Full-Featured Rich Text WYSIWYG (Quill / TipTap / ProseMirror)** | Users ask for a rich-text editor beyond `MarkdownEditor`. | Rich-text editors require complex DOM/selection JS interop that frequently breaks across Blazor render cycles and WASM/Server modes. | Keep `MarkdownEditor.razor` as the built-in structured editor; let consumers wrap specialized JS editors if needed. |
| **Legacy Less Variable Compilation Pipeline** | `ant-design-blazor` historically used Less for theme customization. | Requires Node/Less build tooling in consumer projects and prevents runtime/scoped theme switching. | Stick exclusively to Tailwind v4 CSS + runtime CSS variables (`TentoTheme`). |
| **Untyped `object` Union Props (1:1 React Prop Copying)** | Ant Design React uses JS union types like `size: 'small' | 'middle' | number | [number, number]`. | Poor IntelliSense, runtime type-check bugs, and unidiomatic C# (as seen in `Space.razor`'s `object Size`). | Use strongly-typed C# enums, dedicated parameters (e.g., `Size` + `GapPx`), or typed overloads. |

---

## Feature Dependencies

```
[Hardened DesignTokensParser]
    └──enhances──> [Expanded Semantic & Scale CSS Variables (TentoTheme)]
                       ├──requires──> [Nested Scoped TentoConfigProvider]
                       ├──requires──> [Compact / Density Algorithm]
                       └──requires──> [Component-Level Design Tokens (ComponentTokens)]

[Cascading Variant & Disabled on TentoConfigProvider]
    └──enhances──> [Input / Select / Picker Variant Parameter]

[Space.Compact]
    └──enhances──> [Input / Select / Button Grouping]

[System Dark Mode (prefers-color-scheme)]
    └──requires──> [tentoui.js tentoTheme Listener + Disposal]

[TentoLocale Cascading Context]
    └──enhances──> [Table, Pagination, DatePicker, Empty, Popconfirm, Modal]
```

### Dependency Notes

- **Expanded CSS Variables before Component Tokens & Compact Mode:** `TentoTheme.cs` and `tentoui.theme.css` must first establish the semantic scale tokens (radius, spacing, control height, shadow, motion) before `ComponentTokens` or `CompactMode` can cleanly derive or override them.
- **Nested `TentoConfigProvider` before Scoped Component Tokens:** Inheriting parent `TentoConfigContext` values prevents nested providers (e.g., a dark `Sider` or compact `Table` wrapper) from accidentally clobbering brand primary colors or locale settings.
- **JS Interop Hardening before System Dark Mode:** Adding `prefers-color-scheme` listeners in `tentoui.js` should follow the cleaned-up instance/lifecycle JS interop pattern (avoiding global singleton leaks).
- **Independent Sub-Components:** `Space.Compact`, `Statistic.Countdown`, `Card.Meta`, `Badge.Ribbon`, `Tag.CheckableTag`, `PageHeader`, and `Masonry` have zero cross-dependencies and can be implemented in any order once baseline codebase bugs/CI gates are resolved.

---

## MVP Definition

### Launch With (High-Value Milestone Scope)

Minimum high-impact scope to close Ant Design v5 expectations and modernize theming:

- [ ] **Hardened `DesignTokensParser` + Expanded `TentoTheme` Semantic Tokens** — fixes parser edge cases and adds radius, shadow, font-size, control-height, and motion CSS variables.
- [ ] **System Dark Mode (`ThemeMode`: Light / Dark / System) + Nested `TentoConfigProvider` Merging** — matches MudBlazor/FluentUI Blazor ergonomics.
- [ ] **`Compact` / Density Mode (`DensityMode`)** — high-impact differentiator for enterprise tables and forms.
- [ ] **`Space.Compact`** — closes the #1 layout/form-toolbar gap vs Ant Design v5.
- [ ] **Input/Select/Picker `Variant` (`Outlined`, `Filled`, `Borderless`, `Underlined`)** — closes the #1 form-control parity gap vs Ant Design v5 & MudBlazor.
- [ ] **High-Value Sub-Components:** `Statistic.Countdown`, `Card.Meta`, `Badge.Ribbon`, `Tag.CheckableTag`, and `PageHeader` — low complexity, high daily utility.

### Add After Validation (v1.x)

Features to add once core theming expansion and initial components are shipped and tested:

- [ ] **Component-Level Design Tokens (`ComponentTokens`)** — scoped `--tento-{component}-*` overrides in `TentoTheme` and `Design.md` (higher complexity across 75+ components; roll out incrementally starting with `Button`, `Input`, `Table`, `Card`, `Modal`).
- [ ] **`TentoLocale` Cascading Localization** — structured localization dictionary for `Table`, `Pagination`, `DatePicker`, `Empty`, `Popconfirm`.
- [ ] **`Masonry` Layout Component** — responsive variable-height grid for galleries and card feeds.

### Future Consideration (v2+)

- [ ] **`Design.md` Round-Trip Exporter & Preset Theme Gallery** — export live `ThemeCustomizerDrawer` state back to `Design.md`.
- [ ] **Tailwind v4 `@utility` / Plugin Helpers** — optional convenience utilities for consumers extending TentoUI with custom components.

---

## Feature Prioritization Matrix

| Feature | User Value | Implementation Cost | Priority |
|---------|------------|---------------------|----------|
| Expanded `TentoTheme` Semantic Tokens + Hardened `DesignTokensParser` | HIGH | MEDIUM | P1 |
| `Space.Compact` | HIGH | LOW | P1 |
| Input/Select/Picker `Variant` (`Outlined`/`Filled`/`Borderless`/`Underlined`) | HIGH | MEDIUM | P1 |
| System Dark Mode (`ThemeMode.System`) & Nested `TentoConfigProvider` | HIGH | LOW | P1 |
| `Compact` / Density Mode (`DensityMode`) | HIGH | MEDIUM | P1 |
| `Statistic.Countdown`, `Card.Meta`, `Badge.Ribbon`, `Tag.CheckableTag`, `PageHeader` | MEDIUM | LOW | P1 |
| Component-Level Design Tokens (`ComponentTokens`) | HIGH | HIGH | P2 |
| `TentoLocale` Localization Support | MEDIUM | MEDIUM | P2 |
| `Masonry` Layout Component | MEDIUM | MEDIUM | P2 |
| `Design.md` Round-Trip Export | LOW | LOW | P3 |

**Priority key:**
- **P1:** Must have for this milestone's theming & Ant Design parity goals
- **P2:** Should have, add incrementally after P1 core
- **P3:** Nice to have, future consideration

---

## Competitor Feature Analysis

| Feature | Ant Design v5 (React) | Ant Design Blazor | MudBlazor | TentoUI Approach |
|---------|-----------------------|-------------------|-----------|------------------|
| **Component Catalog** | ~65 core components | ~60 core + `PageHeader` | ~55 Material components | **75+ components** (full AntD v5 core + AI/Kanban/Diff/Cron) — close sub-component gaps (`Space.Compact`, `Card.Meta`, `Statistic.Countdown`, `Badge.Ribbon`, `Tag.CheckableTag`, `PageHeader`) |
| **Theming Engine** | CSS-in-JS + `cssVar` + Seed/Map/Component tokens | Less variables + basic `ConfigProvider` | `MudTheme` C# object -> CSS vars | **Zero-hex CSS variables + Tailwind v4 `@theme inline` + `Design.md`** — expand semantic tokens, add `DensityMode` & incremental `ComponentTokens` |
| **Dark Mode** | `theme.darkAlgorithm` | Separate dark stylesheet / component `Theme` prop | `IsDarkMode` + `GetSystemDarkModeAsync` | **`TentoConfigProvider` `.dark` / `[data-theme="dark"]`** — add `ThemeMode.System` (`prefers-color-scheme`) + nested provider inheritance |
| **Form Variants** | `Outlined`, `Filled`, `Borderless`, `Underlined` | Limited (mostly bordered/borderless) | `Variant.Outlined`, `Filled`, `Text` | Add `InputVariant` (`Outlined`, `Filled`, `Borderless`, `Underlined`) cascaded via `TentoConfigProvider` |
| **Compact / Density** | `theme.compactAlgorithm` | Separate `compact.css` stylesheet | `Dense` boolean per component | **Cascading `DensityMode`** via CSS variable scaling in `TentoTheme` |

---

## Sources

- Existing TentoUI catalog & theming inspection: `src/TentoUI/Components/`, `src/TentoUI/Configuration/TentoTheme.cs`, `src/TentoUI/Configuration/TentoConfigProvider.razor`, `src/TentoUI/Configuration/DesignTokensParser.cs`, `src/TentoUI/tailwind/tentoui.theme.css`, `.planning/codebase/STRUCTURE.md`
- Ant Design v5 Component Overview & Customize Theme documentation (`ant.design`)
- Ant Design Blazor (`antblazor.com`) & MudBlazor (`mudblazor.com`) / Fluent UI Blazor ecosystem comparisons

---
*Feature research for: TentoUI (Ant Design-inspired Blazor Component Library)*
*Researched: 2026-11-25*
