# Requirements: TentoUI

**Defined:** 2026-11-25
**Core Value:** Provide Blazor developers with a rock-solid, Ant Design-caliber UI component library and theming engine whose components, JS interop, and documentation work reliably in real browsers without silent failures or regressions.

## v1 Requirements

Requirements for this milestone. Each maps to roadmap phases.

### JS Interop & Bug Remediation

- [x] **JSINT-01**: `tentoui.js` exports ES module functions (`tentoModal`, `tentoTour`, `tentoCommandPalette`, `tentoAudio`, `tentoToc`, `tentoTheme`, `tentoClipboard`) while preserving `window.*` bindings for classic `<script>` tag consumers
- [x] **JSINT-02**: Shared `TentoJsModule` helper lazily imports `./_content/TentoUI/tentoui.js` and standardizes `DisposeAsync` exception handling (`JSDisconnectedException`, `TaskCanceledException`, `OperationCanceledException`, `ObjectDisposedException`) without silent empty `catch { }` blocks
- [x] **JSINT-03**: `Modal.razor` only invokes `ReleaseFocusTrapAsync` on disposal when the modal was actually opened, and its ES module fallback works without requiring a manual `<script>` tag
- [x] **JSINT-04**: `Tour.razor` and `tentoTour` use per-instance `{ updateSelector, dispose }` JS handles so multiple `<Tour>` instances do not overwrite each other's state
- [x] **JSINT-05**: `MainLayout.razor` stores and disposes the `tentoCommandPalette.registerCallback` handle in `DisposeAsync` to prevent stale `DotNetObjectReference` invocations
- [x] **JSINT-06**: `TableOfContents.razor` replaces `async void OnLocationChanged` with safe async task/cancellation handling and per-instance `tentoToc` cleanup
- [x] **JSINT-07**: `tentoAudio.init` throttles `timeupdate` JS-to-.NET callbacks (e.g., max every 250ms or whole-second change) to eliminate excessive Blazor re-renders
- [x] **JSINT-08**: Empty `catch` blocks across `Modal`, `Tour`, `FileDropzone`, `IMessageService`, `INotificationService`, `TentoConfigProvider`, `Text`, and `Paragraph` are replaced with specific exception handling or structured fallback/logging

### Monolithic Component Refactoring

- [x] **REFAC-01**: `Table.razor` (928 lines) is split into pure, Blazor-independent `TableState<TItem>` (filtering, sorting, pagination, selection, expansion), `Table.razor.cs` partial code-behind, and declarative `Table.razor` markup while preserving `@key` row identity and `CascadingValue` column registration
- [x] **REFAC-02**: `TableState<TItem>` is covered by pure xUnit unit tests verifying filtering, sorting, pagination resets, row selection, and expansion transitions
- [x] **REFAC-03**: `TentoMarkupRenderer.cs` (1,732 lines) is split into `MarkupParser` (stateless AST), `MarkupComponentRegistry` (cached reflection + closed-generic defaults), `MarkupDemoDefaults`, and slim `TentoMarkupRenderer` (`RenderTreeBuilder` emission)
- [x] **REFAC-04**: `MarkupParser` and `MarkupComponentRegistry` are covered by unit tests verifying AST parsing, attribute coercion, and generic component resolution

### Build Pipeline, Security & Quality Gates

- [x] **QUAL-01**: `scripts/generate-tentoui-classes.ps1` is scoped to Razor `class` attributes and C# `CssBuilder`/class-literal strings (removing C# identifiers and XML doc noise) and verified against baseline `npm run css:build` output
- [x] **QUAL-02**: `FileDropzone.razor` caps concurrent thumbnail generation / memory allocation or uses `URL.createObjectURL` for image previews
- [x] **QUAL-03**: `NU1902;NU1903` vulnerability warning suppressions are removed from `TentoUI.Tests.csproj` and `dotnet list package --vulnerable --include-transitive` passes cleanly
- [x] **QUAL-04**: `CS1591` suppression is removed (or restricted from public library APIs) in `TentoUI.csproj` with XML documentation added to public components, parameters, and services

### CI & Playwright E2E Testing

- [x] **E2E-01**: Dedicated `tests/TentoUI.E2E.Tests` project (`Microsoft.Playwright.Xunit`) hosts `TentoUI.Docs` via an in-process Kestrel static-file server (`127.0.0.1:0` with SPA fallback) and waits on a deterministic `data-tento-ready` hydration marker
- [x] **E2E-02**: Playwright E2E tests verify real-browser `tentoui.js` behaviors (`Modal` focus trap + Escape, `Tour` spotlight positioning, `CommandPalette` `Ctrl+K` shortcut, `AudioPlayer` playback events, `TableOfContents` scroll spy) with zero `console.error` or `pageerror`
- [x] **E2E-03**: `TentoUI.Docs` interactive components (`DesignConverter.razor`, `TableOfContents.razor`, `MainLayout.razor`) have direct bUnit test coverage
- [x] **E2E-04**: `.github/workflows/deploy-docs.yml` runs `dotnet test` (bUnit + Playwright E2E) as a mandatory gate before deploying to GitHub Pages

### Theming & Design Token System

- [x] **THEME-01**: `DesignTokensParser.cs` replaces hand-rolled line/indent parsing with trim-safe `YamlDotNet` (`YamlStream`/`YamlMappingNode` or `[YamlStaticContext]`) and passes expanded edge-case `DesignTokensParserTests`
- [x] **THEME-02**: `TentoTheme`, `DarkThemeOptions`, and `tentoui.theme.css` (`@theme inline` with explicit `var(--tento-*, <fallback>)` defaults) expand semantic and scale CSS variables (surface/border/text, radius scale, shadows, control heights, font sizes, motion)
- [x] **THEME-03**: `TentoConfigProvider` supports `ThemeMode` (`Light`, `Dark`, `System` via `prefers-color-scheme` JS listener) and nested `<TentoConfigProvider>` token inheritance/overrides
- [x] **THEME-04**: `TentoConfigProvider` supports `DensityMode` (`Default`, `Compact`) via CSS variable scaling across controls
- [x] **THEME-05**: `TentoTheme` supports component-level token overrides (`ComponentTokens` emitting `--tento-{component}-*`) for core components (`Button`, `Input`, `Table`, `Card`, `Modal`)

### Ant Design Parity & New Components

- [x] **COMP-01**: `Space.Compact` component groups attached inputs, selects, and buttons with shared border-radius and focus z-index handling
- [x] **COMP-02**: `InputVariant` (`Outlined`, `Filled`, `Borderless`, `Underlined`) is supported and cascaded via `TentoConfigProvider` across `Input`, `TextArea`, `InputNumber`, `Select`, `AutoComplete`, `DatePicker`, `TimePicker`, `Cascader`, and `TreeSelect`
- [x] **COMP-03**: `Statistic.Countdown` (live timer with `Format` and `OnFinish` callback) is implemented, tested, and documented
- [x] **COMP-04**: `Card.Meta`, `Badge.Ribbon`, `Tag.CheckableTag`, and `PageHeader` are implemented, tested, and documented
- [x] **COMP-05**: `TentoLocale` cascading localization dictionary provides overridable UI strings for `Table`, `Pagination`, `DatePicker`, `Empty`, `Popconfirm`, and `Modal`
- [x] **COMP-06**: `Masonry` responsive variable-height layout component is implemented, tested, and documented
- [x] **COMP-07**: All new components include bUnit tests, `A11yContractTests` coverage, `MarkupComponentRegistry` registration, and interactive `TentoUI.Docs` pages

## v2 Requirements

Deferred to future release. Tracked but not in current roadmap.

### Theming & Ecosystem

- **THEME-V2-01**: `Design.md` round-trip exporter and preset theme gallery in `TentoUI.Docs`
- **COMP-V2-01**: Tailwind `@utility` helper library for custom consumer utilities
- **ICON-V2-01**: Split `LucideIcons.cs` into an optional/lazy-loaded icon pack if catalog expands beyond current curated set

## Out of Scope

Explicitly excluded. Documented to prevent scope creep.

| Feature | Reason |
|---------|--------|
| `@ant-design/cssinjs` runtime CSS-in-JS port | Conflicts with TentoUI's Tailwind v4 `@theme inline` + CSS variable architecture and adds runtime overhead |
| Full charting library (Line/Bar/Pie/Heatmap) | Out of scope for UI component library; `Gauge`, `MeterGroup`, and `Sparkline` cover inline data display |
| WYSIWYG rich-text editor | High complexity/bundle weight; `MarkdownEditor` already covers structured content editing |
| Less compilation pipeline | TentoUI is native Tailwind CSS v4 |
| Upgrading `FluentAssertions` to v8+ | Introduces commercial licensing; stay on `6.12.2` or use xUnit `Assert.*` |

## Traceability

Which phases cover which requirements. Updated during roadmap creation.

| Requirement | Phase | Status |
|-------------|-------|--------|
| JSINT-01 | Phase 1 | Complete |
| JSINT-02 | Phase 1 | Complete |
| JSINT-03 | Phase 1 | Complete |
| JSINT-04 | Phase 1 | Complete |
| JSINT-05 | Phase 1 | Complete |
| JSINT-06 | Phase 1 | Complete |
| JSINT-07 | Phase 1 | Complete |
| JSINT-08 | Phase 1 | Complete |
| REFAC-01 | Phase 2 | Complete |
| REFAC-02 | Phase 2 | Complete |
| REFAC-03 | Phase 2 | Complete |
| REFAC-04 | Phase 2 | Complete |
| QUAL-01 | Phase 3 | Complete |
| QUAL-02 | Phase 3 | Complete |
| QUAL-03 | Phase 3 | Complete |
| QUAL-04 | Phase 3 | Complete |
| E2E-01 | Phase 4 | Complete |
| E2E-02 | Phase 4 | Complete |
| E2E-03 | Phase 4 | Complete |
| E2E-04 | Phase 4 | Complete |
| THEME-01 | Phase 5 | Complete |
| THEME-02 | Phase 5 | Complete |
| THEME-03 | Phase 5 | Complete |
| THEME-04 | Phase 5 | Complete |
| THEME-05 | Phase 5 | Complete |
| COMP-01 | Phase 6 | Complete |
| COMP-02 | Phase 6 | Complete |
| COMP-03 | Phase 6 | Complete |
| COMP-04 | Phase 6 | Complete |
| COMP-05 | Phase 6 | Complete |
| COMP-06 | Phase 6 | Complete |
| COMP-07 | Phase 6 | Complete |

**Coverage:**
- v1 requirements: 32 total
- Mapped to phases: 32
- Unmapped: 0 ✓

---
*Requirements defined: 2026-11-25*
*Last updated: 2026-11-25 after roadmap creation*
