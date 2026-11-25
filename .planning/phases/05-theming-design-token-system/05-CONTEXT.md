# Phase 5: Theming & Design Token System - Context

**Gathered:** 2026-11-25
**Status:** Ready for planning

<domain>
## Phase Boundary

Phase 5 upgrades `DesignTokensParser` to trim-safe `YamlDotNet` (`THEME-01`), expands `TentoTheme`, `DarkThemeOptions`, and `tentoui.theme.css` `@theme inline` tokens with explicit CSS fallbacks (`THEME-02`), adds `ThemeMode` (`Light`/`Dark`/`System` via `prefers-color-scheme`) and nested `<TentoConfigProvider>` inheritance/isolation (`THEME-03`), adds `DensityMode` (`Default`/`Compact`) scaling (`THEME-04`), and adds strongly-typed `ComponentTokens` overrides for `Button`, `Input`, `Table`, `Card`, and `Modal` (`THEME-05`).

</domain>

<decisions>
## Implementation Decisions

### ThemeMode & DarkMode Interaction (`THEME-03`)
- **D-01:** `ThemeMode` (`Light`, `Dark`, `System`) defaults to `ThemeMode.System` on `TentoConfigProvider`, following the OS `prefers-color-scheme` preference automatically unless overridden by an explicit `ThemeMode` or `DarkMode="true"` (or `TentoTheme.DarkMode = true`). — **Reversibility:** `costly` — changing the default `ThemeMode` affects all consumers who omit `ThemeMode` and `DarkMode`.
- **D-02:** `DarkMode` (`bool`) remains supported as a backwards-compatible shorthand (`DarkMode="true"` forces `Dark` unless `ThemeMode` is explicitly set).
- **D-03:** Expose `ThemeModeChanged` and/or `OnResolvedDarkModeChanged` callbacks on `TentoConfigProvider` so parent layouts and theme toggle controls stay synchronized when `ThemeMode.System` reacts to OS preference changes.
- **D-04:** Update `TentoUI.Docs` (`MainLayout.razor` / `ThemeCustomizerDrawer.razor`) to support selecting `Light`, `Dark`, and `System` modes.

### Nested Provider Inheritance (`THEME-03`)
- **D-05:** A nested `<TentoConfigProvider>` inherits all unspecified parameters (`Theme`, `ThemeMode`, `ComponentSize`, `Direction`, `DensityMode`) from its parent `TentoConfigContext` instead of resetting them to defaults.
- **D-06:** When a nested `<TentoConfigProvider>` supplies its own `Theme`, it merges/overlays onto the parent `TentoTheme` so unspecified tokens (such as `FontFamily` or parent `CustomTokens`) continue to cascade down.
- **D-07:** `SyncBodyTheme` defaults to `false` on nested `<TentoConfigProvider>` instances; nested providers never mutate `<body>` unless `SyncBodyTheme="true"` is explicitly set on that nested instance.
- **D-08:** A nested `<TentoConfigProvider ThemeMode="ThemeMode.Light">` inside a dark parent fully isolates its subtree back to light mode — both by re-emitting light CSS variables and by ensuring Tailwind `dark:` variants (in `tentoui.theme.css` `@custom-variant dark`) do not bleed through from ancestor `.dark` / `[data-theme="dark"]` elements.

### DensityMode Scaling & ComponentSize (`THEME-04`)
- **D-09:** `DensityMode` (`Default`, `Compact`) is orthogonal to `ComponentSize` (`Small`, `Middle`, `Large`): `DensityMode.Compact` scales control height, padding, and gap CSS variables proportionally across all `ComponentSize` tiers rather than collapsing `Middle` into `Small`.
- **D-10:** In `DensityMode.Compact`, base font sizes stay at their normal readable scale (unchanged or minimal ~1px adjustment on small); scaling targets control heights, paddings, and spacing/gaps.
- **D-11:** `TentoConfigProvider` emits `data-density="compact"` or `data-density="default"` on its wrapper `<div>` alongside the scaled `--tento-*` CSS variables.
- **D-12:** Add a live `DensityMode` (`Default` / `Compact`) toggle to `ThemeCustomizerDrawer.razor` in `TentoUI.Docs`.

### ComponentTokens API, Expanded Scale Tokens & YAML Parsing (`THEME-01`, `THEME-02`, `THEME-05`)
- **D-13:** `TentoTheme.ComponentTokens` uses strongly-typed C# token objects per core component (`Button`, `Input`, `Table`, `Card`, `Modal`), each also providing a `CustomTokens` (`Dictionary<string, string>`) escape hatch. — **Reversibility:** `one-way` — public API shape on `TentoTheme` becomes a published library contract.
- **D-14:** `TentoTheme.ToCssStyle()` emits `--tento-{component}-*` CSS variables only for explicitly overridden (non-null) component token properties so omitted properties fall back cleanly to global `--tento-*` tokens.
- **D-15:** Expanded scale tokens (surface/border/text, radius scale, shadows, control heights, font sizes, motion) are exposed as typed C# properties on `TentoTheme` (and `DarkThemeOptions` where dark-mode-specific) with matching `var(--tento-*, <fallback>)` defaults in `src/TentoUI/tailwind/tentoui.theme.css` `@theme inline`.
- **D-16:** `DesignTokensParser.Parse(string)` catches `YamlException` / malformed YAML gracefully and returns an empty `DesignTokens`, while also exposing `DesignTokensParser.TryParse(string, out DesignTokens, out string? error)` so callers like `DesignConverter.razor` can surface validation feedback.

### the agent's Discretion
- **Live `<body>` sync on `System` theme changes (`THEME-03`):** When `SyncBodyTheme="true"` and `ThemeMode="ThemeMode.System"`, `TentoConfigProvider` + `tentoTheme` JS interop keeps `<body>` classes/attributes synced live whenever OS `prefers-color-scheme` changes.
- **Exact CSS variable naming & fallback values:** Exact `--tento-*` variable names, compact scaling ratios, and fallback values in `tentoui.theme.css` `@theme inline`, consistent with existing `--tento-primary-*`, `--tento-bg-*`, `--tento-text-*`, `--tento-border-*`, and `--tento-radius-md` conventions.

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Project & Requirements
- `.planning/REQUIREMENTS.md` — `THEME-01` through `THEME-05` acceptance criteria and `FluentAssertions` `6.12.2` constraint
- `.planning/ROADMAP.md` — Phase 5 goal and success criteria

### Conventions & Architecture
- `.planning/codebase/CONVENTIONS.md` — Naming, error handling, `CssBuilder`/`StyleBuilder`, and `IAsyncDisposable` conventions
- `.planning/codebase/ARCHITECTURE.md` — Theme engine, `TentoConfigProvider`, Tailwind `@theme inline` bridge, and JS interop layering

### Existing Implementation Targets
- `src/TentoUI/Configuration/DesignTokensParser.cs` — Current hand-rolled YAML frontmatter parser to replace with trim-safe `YamlDotNet`
- `src/TentoUI/Configuration/TentoTheme.cs` — `TentoTheme` and `DarkThemeOptions` models and `ToCssStyle` emission
- `src/TentoUI/Configuration/TentoConfigProvider.razor` — Cascading `TentoConfigContext`, `SyncBodyTheme`, and `TentoJsModule` lifecycle
- `src/TentoUI/tailwind/tentoui.theme.css` — Tailwind CSS v4 `@theme inline` bridge and `@custom-variant dark`
- `src/TentoUI/wwwroot/tentoui.js` — `tentoTheme` ES module interop

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `src/TentoUI/Extensibility/TentoJsModule.cs`: Standardized lazy ES module loader and disposal helper from Phase 1, already wired into `TentoConfigProvider.razor`.
- `src/TentoUI/Extensibility/CssBuilder.cs` & `StyleBuilder.cs`: Fluent builders used by `TentoConfigProvider.razor` and components.
- `src/TentoUI/Configuration/TentoConfigContext.cs`: Cascading record holding theme, dark mode, component size, and direction.

### Established Patterns
- Zero-hex semantic token architecture: components reference Tailwind `@theme inline` tokens backed by `--tento-*` CSS custom properties with explicit fallback values.
- Graceful SSR/bUnit fallback: `IJSRuntime` calls in `TentoConfigProvider` go through `TentoJsModule` and handle `JSDisconnectedException` / `TaskCanceledException` / `ObjectDisposedException` cleanly.
- `CS1591` XML documentation gate is enabled on `TentoUI.csproj` (Phase 3), so all new public types, properties, enums, and methods in `TentoUI` require XML doc comments.

### Integration Points
- `src/TentoUI/TentoUI.csproj` (add `YamlDotNet` package reference)
- `src/TentoUI/Configuration/DesignTokensParser.cs`, `TentoTheme.cs`, `TentoConfigProvider.razor`, `TentoConfigContext.cs`
- `src/TentoUI/tailwind/tentoui.theme.css`
- `src/TentoUI/wwwroot/tentoui.js` (`tentoTheme` `prefers-color-scheme` listener + `sync`)
- `src/TentoUI.Docs/Layout/MainLayout.razor`, `src/TentoUI.Docs/Components/ThemeCustomizerDrawer.razor`, `src/TentoUI.Docs/Pages/Overview/DesignConverter.razor`
- `tests/TentoUI.Tests/` (expanded `DesignTokensParserTests`, `TentoThemeTests`, `TentoConfigProviderTests`)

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

*Phase: 05-theming-design-token-system*
*Context gathered: 2026-11-25*
