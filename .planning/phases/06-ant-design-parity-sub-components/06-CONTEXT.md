# Phase 6: Ant Design Parity & Sub-Components - Context

**Gathered:** 2026-11-25
**Status:** Ready for planning

<domain>
## Phase Boundary

Phase 6 delivers targeted Ant Design v5 component parity and localization: `Space.Compact` (`COMP-01`), `InputVariant` (`Outlined`, `Filled`, `Borderless`, `Underlined`) cascaded via `TentoConfigProvider` across `Input`, `TextArea`, `InputNumber`, `Select`, `AutoComplete`, `DatePicker`, `TimePicker`, `Cascader`, and `TreeSelect` (`COMP-02`), `Statistic.Countdown` (`COMP-03`), `Card.Meta`, `Badge.Ribbon`, `Tag.CheckableTag`, and `PageHeader` (`COMP-04`), `TentoLocale` cascading localization for `Table`, `Pagination`, `DatePicker`, `Empty`, `Popconfirm`, and `Modal` (`COMP-05`), responsive `Masonry` layout (`COMP-06`), and full bUnit tests, `A11yContractTests` coverage, `MarkupComponentRegistry` registration, and `TentoUI.Docs` interactive documentation pages (`COMP-07`).

</domain>

<decisions>
## Implementation Decisions

### `InputVariant` & `Space.Compact` (`COMP-01`, `COMP-02`)
- **D-01:** `InputVariant` (`Outlined`, `Filled`, `Borderless`, `Underlined`) is configurable on `TentoConfigProvider` (cascaded via `TentoConfigContext`, matching `ComponentSize` and `DensityMode`) and overridable per component via `Variant` on `TentoInputBase<TValue>` (and across all 9 target form controls: `Input`, `TextArea`, `InputNumber`, `Select`, `AutoComplete`, `DatePicker`, `TimePicker`, `Cascader`, `TreeSelect`). — **Reversibility:** `costly` — changing `TentoConfigContext` / `TentoInputBase` parameter names affects all 9 form inputs and consumer markup.
- **D-02:** `InputVariant` renders variant-faithful focus and `ComponentStatus` (`Error` / `Warning`) states: `Outlined` and `Filled` display a full border and focus ring; `Underlined` highlights only the bottom border without side/top borders or box ring; `Borderless` remains borderless and tints text/background on error/warning without adding borders.
- **D-03:** `Space.Compact` uses CSS-driven attachment (`.tento-space-compact` rules handling `-1px` border overlap, collapsed inner corner radii, and `:focus-within` / `:hover` z-index elevation across any child control) rather than requiring every child component to opt into a compact context.
- **D-04:** `Space.Compact` supports `Direction` (`Horizontal` default / `Vertical`), `Block` (`bool`), and `Size` (`ComponentSize?`, cascaded to child inputs and buttons when their own `Size` is unset).

### `TentoLocale` Localization (`COMP-05`)
- **D-05:** `TentoLocale` is supported via both a `Locale` parameter on `TentoConfigProvider` (cascaded through `TentoConfigContext`) and a standalone `<TentoLocale>` cascading wrapper component. — **Reversibility:** `costly` — public provider and context contract for all localized components.
- **D-06:** `TentoLocale` uses strongly-typed per-component locale objects (`TableLocale`, `PaginationLocale`, `DatePickerLocale`, `EmptyLocale`, `PopconfirmLocale`, `ModalLocale`) with English defaults, plus a `CustomStrings` (`Dictionary<string, string>`) escape hatch (mirroring `TentoTheme.ComponentTokens`). — **Reversibility:** `one-way` — public C# model shape on `TentoLocale` becomes a published library contract.
- **D-07:** Localization precedence is strictly `Explicit component parameter > TentoLocale > Built-in English default`. Default UI text parameters on localized components (e.g., `Modal.OkText`, `Popconfirm.OkText`, `Empty.Description`) are nullable (or detect explicit assignment) so unset parameters inherit `TentoLocale` while explicit user attributes always win.
- **D-08:** `TentoLocale` ships with `TentoLocale.EnUS` as the default plus common built-in language presets (e.g., `DeDE`, `FrFR`, `EsES`) as static factory properties/methods with support for partial overrides.

### the agent's Discretion
- **Compound component Razor tag naming (`COMP-01`, `COMP-03`, `COMP-04`):** Follow existing TentoUI flat PascalCase convention (like `CardGrid.razor` alongside `Card.razor` in `@namespace TentoUI`) — e.g., `SpaceCompact`, `StatisticCountdown`, `CardMeta`, `BadgeRibbon`, `CheckableTag`, `PageHeader` — unless Razor/C# conventions dictate otherwise.
- **`Masonry`, `Statistic.Countdown`, and `PageHeader` internals (`COMP-03`, `COMP-04`, `COMP-06`):** Exact CSS/layout implementation for responsive `Masonry` columns, timer/format token handling (`DD`, `HH`, `mm`, `ss`, `SSS`) and `IDisposable`/`IAsyncDisposable` cleanup in `Statistic.Countdown`, and slot/breadcrumb layout in `PageHeader`, consistent with existing `TentoComponentBase` and zero-hex `--tento-*` conventions.

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Project & Requirements
- `.planning/REQUIREMENTS.md` — `COMP-01` through `COMP-07` acceptance criteria and `FluentAssertions` `6.12.2` constraint
- `.planning/ROADMAP.md` — Phase 6 goal and success criteria

### Conventions & Architecture
- `.planning/codebase/CONVENTIONS.md` — Naming, `TentoComponentBase`/`TentoInputBase`, `CssBuilder`/`StyleBuilder`, and `CS1591` XML doc conventions
- `.planning/codebase/ARCHITECTURE.md` — Cascading `TentoConfigContext`, component categories, and `TentoUI.Docs` integration
- `.planning/phases/05-theming-design-token-system/05-CONTEXT.md` — Phase 5 `TentoConfigProvider` inheritance, `ComponentTokens`, and `--tento-*` CSS token patterns

### Existing Implementation Targets
- `src/TentoUI/Configuration/TentoConfigProvider.razor` & `src/TentoUI/Configuration/TentoConfigContext.cs` — Cascading config provider and context record
- `src/TentoUI/Extensibility/TentoInputBase.cs` — Form input base class and `EffectiveStatus` / border helpers
- `src/TentoUI/Components/Layout/Space/Space.razor` — Existing `Space` layout component
- `src/TentoUI/Components/DataDisplay/Card.razor`, `CardGrid.razor`, `Badge.razor`, `Tag.razor`, `Statistic.razor` — Parent components for new sub-components
- `src/TentoUI/Components/DataDisplay/Table/Table.razor`, `Empty.razor`, `src/TentoUI/Components/Navigation/Pagination/`, `src/TentoUI/Components/DataEntry/DatePicker.razor`, `src/TentoUI/Components/Feedback/Popconfirm.razor`, `Modal.razor` — Components consuming `TentoLocale`
- `src/TentoUI.Docs/Services/ComponentApiRegistry.cs` & `src/TentoUI.Docs/Layout/NavMenu.razor` — Docs registration and navigation

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `src/TentoUI/Extensibility/TentoComponentBase.cs`: Standard base class providing `ElementId`, `Class`, `Style`, `AdditionalAttributes`, `ConfigContext`, and `ResolvedSize`.
- `src/TentoUI/Extensibility/TentoInputBase.cs`: Form-aware base class extending `InputBase<TValue>` with `ConfigContext`, `FormContext`, `FormItemContext`, and `EffectiveStatus`.
- `src/TentoUI/Components/DataDisplay/CardGrid.razor`: Existing precedent for sub-components as flat PascalCase components in `@namespace TentoUI`.
- `src/TentoUI/Configuration/TentoTheme.cs`: Existing precedent for strongly-typed per-component options (`ComponentTokens`) with `CustomTokens` dictionary escape hatch.

### Established Patterns
- Zero-hex semantic token architecture: components use Tailwind utilities mapped to `--tento-*` CSS custom properties in `src/TentoUI/tailwind/tentoui.theme.css`.
- `CS1591` XML documentation gate is enabled on `TentoUI.csproj` (Phase 3), requiring `/// <summary>` docs on all new public types, properties, parameters, and enums.
- `scripts/generate-tentoui-classes.ps1` + `npm run css:build` in `src/TentoUI.Docs/` must be run when adding new Tailwind utility classes.

### Integration Points
- `src/TentoUI/Configuration/TentoConfigContext.cs` & `TentoConfigProvider.razor` (`InputVariant`, `Locale`)
- `src/TentoUI/Extensibility/TentoInputBase.cs` + 9 form input components (`Input`, `TextArea`, `InputNumber`, `Select`, `AutoComplete`, `DatePicker`, `TimePicker`, `Cascader`, `TreeSelect`)
- `src/TentoUI/Components/Layout/`, `DataDisplay/`, `Navigation/`
- `src/TentoUI.Docs/Services/ComponentApiRegistry.cs`, `MarkupComponentRegistry.cs`, `NavMenu.razor`, `Pages/Components/`
- `tests/TentoUI.Tests/` (bUnit component tests + `A11yContractTests.cs`)

</code_context>

<specifics>
## Specific Ideas

No specific requirements — open to standard approaches within the locked decisions above.

</specifics>

<deferred>
## Deferred Ideas

None — discussion stayed within phase scope

</deferred>

---

*Phase: 06-ant-design-parity-sub-components*
*Context gathered: 2026-11-25*
