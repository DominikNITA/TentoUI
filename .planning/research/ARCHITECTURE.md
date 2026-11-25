# Architecture Research

**Domain:** .NET 10 Blazor Razor Class Library (RCL) + Tailwind CSS v4 Component Library & Docs Host (`TentoUI`)
**Researched:** 2026-11-25
**Confidence:** HIGH

## Standard Architecture

### System Overview

TentoUI's target architecture preserves its existing 4-layer RCL topology while introducing clean internal boundaries inside its four high-churn subsystems: **JS Interop (`tentoui.js`)**, **DataDisplay (`Table<TItem>`)**, **Theming & Build Pipeline (`TentoTheme` / `tentoui.theme.css` / `generate-tentoui-classes.ps1`)**, and **Docs Live Renderer (`TentoMarkupRenderer`)**.

```text
┌──────────────────────────────────────────────────────────────────────────────┐
│                     Consuming App / TentoUI.Docs Host                        │
│  MainLayout.razor · TentoConfigProvider · *Host.razor · TentoMarkupRenderer  │
├───────────────────────────────────────┬──────────────────────────────────────┤
│   Live Docs Subsystem (TentoUI.Docs)  │   Theming & Config Layer             │
│   ┌──────────────┐ ┌───────────────┐  │   ┌───────────────────────────────┐  │
│   │ MarkupParser │ │ MarkupRegistry│  │   │ DesignTokensParser (YAML AST) │  │
│   └──────┬───────┘ └───────┬───────┘  │   └──────────────┬────────────────┘  │
│          ▼                 ▼          │                  ▼                   │
│   ┌───────────────────────────────┐   │   ┌───────────────────────────────┐  │
│   │  TentoMarkupRenderer (Blazor) │   │   │ TentoTheme + DarkThemeOptions │  │
│   └───────────────────────────────┘   │   └──────────────┬────────────────┘  │
├───────────────────────────────────────┴──────────────────┼───────────────────┤
│                     TentoUI RCL Core (src/TentoUI)       ▼                   │
│  ┌─────────────────────┐  ┌─────────────────────────┐  ┌──────────────────┐  │
│  │ Extensibility Base  │  │ DataDisplay / Table     │  │ JS Interop Bridge│  │
│  │ TentoComponentBase  │  │ Table.razor (markup)    │  │ TentoJsInterop   │  │
│  │ TentoInputBase<T>   │  │ Table.razor.cs (partial)│  │ (Lazy IJSObject  │  │
│  │ CssBuilder/StyleBld │  │ TableState<TItem>       │  │  Reference)      │  │
│  └──────────┬──────────┘  └────────────┬────────────┘  └────────┬─────────┘  │
├─────────────┼──────────────────────────┼────────────────────────┼────────────┤
│             ▼                          ▼                        ▼            │
│  ┌────────────────────────────────────────────────────────────────────────┐  │
│  │                   Browser Runtime & Tailwind v4 Assets                 │  │
│  │  wwwroot/tentoui.js (ES module + window compat)                        │  │
│  │  tailwind/tentoui.theme.css (@theme inline -> --tento-*)               │  │
│  │  tailwind/tentoui.classes.txt (filtered by generate-tentoui-classes)   │  │
│  └────────────────────────────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────────────────────────┘
```

### Component Responsibilities

| Component | Responsibility | Target Implementation |
|-----------|----------------|-----------------------|
| `TentoJsInterop` + `tentoui.js` | Lazy ES module loading (`./_content/TentoUI/tentoui.js`) and per-instance handle lifecycle (`dispose()`) | `export` ES module functions returning instance handles + `IJSObjectReference` wrapper in C#; optional `window.*` assignment for backward compatibility |
| `TableState<TItem>` | Pure C# query pipeline (filtering, sorting, pagination, selection, expansion) testable without bUnit | Plain generic class in `src/TentoUI/Components/DataDisplay/Table/TableState.cs` |
| `Table.razor` + `Table.razor.cs` | Declarative Razor markup + lifecycle/event-callback orchestration | Partial class code-behind delegating state transitions to `TableState<TItem>` |
| `MarkupParser` + `MarkupNode` | Tokenizing and building the markup AST from Razor-like doc snippets | Pure static/stateless parser in `src/TentoUI.Docs/Components/Markup/` |
| `MarkupComponentRegistry` | Assembly scanning, tag-to-`Type` lookup, parameter `PropertyInfo` caching, and generic defaults | Singleton/static registry with explicit generic override table |
| `TentoMarkupRenderer` | `RenderTreeBuilder` emission, attribute coercion, callback resolution, and demo data binding | Lean `ComponentBase` orchestrating `MarkupParser` + `MarkupComponentRegistry` |
| `TentoTheme` & `tentoui.theme.css` | Semantic + component-level `--tento-*` CSS variables and Tailwind v4 `@theme inline` mapping | Additive `--tento-*` token emission in `TentoTheme.ToCssStyle` matched by `@theme inline` |
| `generate-tentoui-classes.ps1` | Deterministic extraction of Tailwind utility candidates from `.razor` and `.cs` | String-literal / attribute-scoped regexes excluding C# identifiers and XML comments |

## Recommended Project Structure

```text
src/
├── TentoUI/
│   ├── Configuration/
│   │   ├── TentoTheme.cs                 # Core + expanded semantic/surface/elevation tokens
│   │   ├── DarkThemeOptions.cs           # Dark-mode token overrides
│   │   ├── DesignTokensParser.cs         # Hardened YAML frontmatter parser
│   │   └── TentoConfigProvider.razor     # Emits --tento-* vars + cascades TentoConfigContext
│   ├── Extensibility/
│   │   ├── TentoComponentBase.cs         # Base for all non-input components (including new ones)
│   │   ├── TentoInputBase.cs             # Base for all form controls (EditContext + FormContext)
│   │   └── TentoJsModule.cs              # [NEW] Shared lazy IJSObjectReference + safe DisposeAsync helper
│   ├── Components/
│   │   └── DataDisplay/Table/
│   │       ├── Table.razor               # Markup only (~250-350 lines)
│   │       ├── Table.razor.cs            # [NEW] Partial code-behind: parameters, callbacks, CSS helpers
│   │       ├── TableState.cs             # [NEW] Pure C# filter/sort/page/select/expand engine
│   │       ├── TableEnums.cs             # Existing enums & ColumnBase<TItem>
│   │       └── DataGridVirtual.razor     # Existing virtualized grid
│   ├── tailwind/
│   │   ├── tentoui.theme.css             # @theme inline mappings for all --tento-* tokens
│   │   └── tentoui.classes.txt           # Clean utility manifest (no C# identifier noise)
│   └── wwwroot/
│       └── tentoui.js                    # ES module exports + per-instance handles + window bridge
├── TentoUI.Docs/
│   └── Components/
│       ├── TentoMarkupRenderer.cs        # Slim RenderTreeBuilder host (~250-350 lines)
│       └── Markup/                       # [NEW] Extracted renderer subsystems
│           ├── MarkupNode.cs             # AST node model
│           ├── MarkupParser.cs           # Tag/attribute tokenizer & stack builder
│           ├── MarkupComponentRegistry.cs# Reflection scan, parameter cache, generic map
│           └── MarkupDemoDefaults.cs     # Sample payloads (Code, Diff, etc.)
scripts/
└── generate-tentoui-classes.ps1          # Tightened Tailwind candidate extractor
```

### Structure Rationale

- **Co-locating `Table.razor.cs` and `TableState.cs` under `Components/DataDisplay/Table/`:** Keeps the public `@namespace TentoUI` intact while separating Blazor lifecycle/rendering from pure collection query logic so `TableState<TItem>` can be unit-tested directly with xUnit.
- **Isolating `TentoJsModule` in `Extensibility/`:** Centralizes `IJSRuntime.InvokeAsync<IJSObjectReference>("import", "./_content/TentoUI/tentoui.js")` and specific exception catching (`JSDisconnectedException`, `TaskCanceledException`, `OperationCanceledException`, `ObjectDisposedException`) so `Modal`, `Tour`, `AudioPlayer`, `CommandPalette`, `TentoConfigProvider`, and `Text`/`Paragraph` do not duplicate `try/catch` boilerplate.
- **Placing `Markup/` under `TentoUI.Docs/Components/`:** `TentoMarkupRenderer` is a docs-only concern; keeping its parser, registry, and demo defaults out of `TentoUI` avoids shipping reflection/AST code in the NuGet package.

## Architectural Patterns

### Pattern 1: Per-Instance ES Module JS Interop (`tentoui.js` + `TentoJsModule`)

**What:** Convert `src/TentoUI/wwwroot/tentoui.js` into a true ES module (`export { tentoTheme, tentoModal, tentoClipboard, tentoTour, tentoAudio, tentoCommandPalette, tentoToc }`) while retaining the `if (typeof window !== 'undefined')` assignment for consumers that still load `<script src="_content/TentoUI/tentoui.js">`. Stateful JS subsystems (`tentoTour`, `tentoCommandPalette`, `tentoAudio`, `tentoToc`) return an opaque per-instance handle (or key state by a `Map<object, state>` / unique instance ID) with a `dispose()` method.

**When to use:** Every TentoUI component that touches DOM APIs (`Modal`, `Tour`, `AudioPlayer`, `Voiceform`, `CommandPalette`, `TableOfContents`, `TentoConfigProvider`).

**Trade-offs:**
- *Pros:* Eliminates the broken `Modal.razor` ES module fallback (no `<script>` tag required in consuming apps); prevents multiple `<Tour>` or `<CommandPalette>` instances from overwriting shared `_targetSelector`/`_dotnetHelper` fields; ensures `DisposeAsync()` deterministically removes event listeners and releases `DotNetObjectReference`.
- *Cons:* Each component holds an `IJSObjectReference?` (module) and optionally an `IJSObjectReference?` (instance handle) that must be disposed in `IAsyncDisposable.DisposeAsync()`.

**Example:**
```javascript
// src/TentoUI/wwwroot/tentoui.js (ES module + per-instance handle)
export const tentoTour = {
  createTracker(selector, dotnetHelper) {
    let activeSelector = selector;
    const handler = () => {
      if (!activeSelector) return;
      const r = tentoTour.getTargetRect(activeSelector);
      if (r) dotnetHelper.invokeMethodAsync('OnTargetMoved', r);
    };
    window.addEventListener('resize', handler);
    window.addEventListener('scroll', handler, true);

    return {
      updateSelector(nextSelector) { activeSelector = nextSelector; },
      dispose() {
        activeSelector = null;
        window.removeEventListener('resize', handler);
        window.removeEventListener('scroll', handler, true);
      }
    };
  },
  getTargetRect(selector) { /* ... */ }
};
```

```csharp
// C# side: guard disposal and only release when actually acquired
if (_tourHandle is not null)
{
    try { await _tourHandle.InvokeVoidAsync("dispose"); }
    catch (Exception ex) when (ex is JSDisconnectedException or TaskCanceledException or OperationCanceledException or ObjectDisposedException) { }
    await SafeDisposeAsync(_tourHandle);
    _tourHandle = null;
}
```

### Pattern 2: `Table<TItem>` State / Partial Split

**What:** Split `src/TentoUI/Components/DataDisplay/Table/Table.razor` (currently 928 lines) into three focused artifacts:
1. `TableState<TItem>`: Pure C# class owning `_columns`, `_columnFilters`, `_expandedRows`, `_sortColumn`, `_sortDirection`, `ApplyFilters()`, `ApplySort()`, `GetPageItems()`, `ToggleSelectAll()`, `ToggleExpandRow()`, and pagination math (`TotalPages`, `PaginationStartItem`, `PaginationEndItem`).
2. `Table.razor.cs`: Partial class owning `[Parameter]` properties, `EventCallback` notifications (`NotifyQueryChangedAsync`), column registration (`AddColumn`/`RemoveColumn`), and CSS class/style builders.
3. `Table.razor`: Pure Razor template markup (headers, filter popover, body rows, expanded row, pagination bar, empty/loading states).

**When to use:** Complex composite DataDisplay components with multi-step query pipelines (filter -> sort -> paginate -> select).

**Trade-offs:**
- *Pros:* Makes filter-reset-on-page-change and sort-toggle state transitions unit-testable without rendering DOM; keeps `.razor` markup readable.
- *Cons:* Two-way bound parameters (`PageIndex`, `PageSize`, `SelectedRows`) remain owned by `Table.razor.cs` and are synchronized into `TableState<TItem>` in `OnParametersSet()`.

### Pattern 3: `TentoMarkupRenderer` Pipeline Split (Parser -> Registry -> Renderer)

**What:** Decompose `src/TentoUI.Docs/Components/TentoMarkupRenderer.cs` (currently 1,732 lines) into a unidirectional pipeline:
1. `MarkupParser.ParseNodes(string input)` -> `IReadOnlyList<MarkupNode>` (pure AST, zero Blazor/reflection dependencies).
2. `MarkupComponentRegistry`: Scans `TentoUI` assembly once, caches `Dictionary<string, Type>` and `Dictionary<Type, Dictionary<string, PropertyInfo>>`, and holds an explicit `IReadOnlyDictionary<string, Type>` for closed-generic defaults (`Table<object>`, `Select<string, string>`, `InputNumber<double>`, etc.).
3. `MarkupDemoDefaults`: Supplies fallback sample payloads (`Code`, `Diff`, etc.) previously embedded inline in `ApplySpecialComponentAttributes` (lines 729–1628).
4. `TentoMarkupRenderer`: Walks `MarkupNode` trees, resolves `Type` via `MarkupComponentRegistry`, coerces attributes (enums, primitives, `EventCallback`), and emits `RenderTreeBuilder` frames.

**When to use:** Live documentation/playground renderers that interpret Razor-like markup strings at runtime.

**Trade-offs:**
- *Pros:* Parser and registry can be unit-tested independently; adding new generic components to docs only requires registering a closed-generic mapping in `MarkupComponentRegistry`.

### Pattern 4: Additive CSS-Variable Token Expansion (`TentoTheme` <-> `tentoui.theme.css`)

**What:** Expand `TentoTheme` and `DarkThemeOptions` with additional semantic/surface tokens (e.g., `--tento-bg-elevated`, `--tento-border-strong`, `--tento-ring-color`, `--tento-shadow-*`, `--tento-radius-sm/lg`, and component-level overrides via `CustomTokens`) and map them in `src/TentoUI/tailwind/tentoui.theme.css` under `@theme inline`.

**When to use:** Extending runtime theming and dark mode without breaking existing zero-hex Tailwind utility classes or `TentoUI.targets` consumer sync.

**Trade-offs:**
- *Pros:* 100% backward-compatible because `@theme inline` uses `var(--tento-*, <fallback>)`; consumers get new tokens automatically via `TentoUI.targets` on build.
- *Cons:* Any new Tailwind utility class introduced in components to consume new tokens must be picked up by `scripts/generate-tentoui-classes.ps1`.

### Pattern 5: Scoped Tailwind Candidate Extraction (`generate-tentoui-classes.ps1`)

**What:** Replace the unconstrained file-wide regex in `scripts/generate-tentoui-classes.ps1` with context-aware extraction targeting:
- Razor `class="..."` / `Class="..."` attribute values
- C# string literals passed to `CssBuilder` / `AddClass(...)` / class dictionaries
- Explicitly excluding XML doc comments (`///`), `using` directives, method signatures, and JS interop identifiers.

**When to use:** Every build or component change that modifies utility classes in `src/TentoUI`.

**Trade-offs:**
- *Pros:* Drastically shrinks `tentoui.classes.txt` and eliminates false-positive tokens (like `services.TryAddScoped`), speeding up Tailwind v4 `@source` scanning in both `TentoUI.Docs` and consumer apps.
- *Cons:* Dynamic class construction via string interpolation (e.g., `$"p-{size}"`) must be avoided or paired with a complete literal lookup table so the extractor sees full class names.

## Data Flow

### 1. Per-Instance JS Interop Lifecycle

```text
Component.OnAfterRenderAsync (firstRender or Visible=true)
    │
    ▼ (lazy import once per component/service)
TentoJsModule.ImportAsync("./_content/TentoUI/tentoui.js")
    │
    ▼ (create per-instance handle)
module.InvokeAsync<IJSObjectReference>("tentoTour.createTracker", selector, dotNetRef)
    │
    ├──► JS stores state in closure (no global singleton overwrite)
    │
    ▼ (events: resize/scroll, Ctrl+K, timeupdate throttled)
dotNetRef.InvokeMethodAsync(...) ──► Component.InvokeAsync(StateHasChanged)
    │
    ▼ (Component.DisposeAsync)
handle.InvokeVoidAsync("dispose") ──► SafeDisposeAsync(handle) ──► dotNetRef.Dispose()
```

### 2. `Table<TItem>` Query & Render Flow

```text
Parameters (Items, PageIndex, PageSize, SelectedRows)
    │
    ▼ OnParametersSet()
Table.razor.cs ──(sync inputs)──► TableState<TItem>
                                      │
User Action (Filter / Sort / Page)    ▼
    │                           FilteredItems ─► SortedItems ─► CurrentPageItems
    ▼                                 │
Table.razor.cs ◄──────────────────────┘
    │
    ├──► EventCallbacks (PageIndexChanged, SelectedRowsChanged, OnQueryChanged)
    └──► Table.razor (renders VisibleColumns + CurrentPageItems)
```

### 3. `TentoMarkupRenderer` Live Docs Flow

```text
Demo Markdown / Razor Snippet (string)
    │
    ▼
MarkupParser.ParseNodes(input) ──► IReadOnlyList<MarkupNode>
                                        │
    ┌───────────────────────────────────┘
    ▼
TentoMarkupRenderer.BuildRenderTree(builder)
    ├──► MarkupComponentRegistry.Resolve(node.TagName) ──► Type + ParameterInfo map
    ├──► MarkupDemoDefaults.ApplyIfMissing(type, node)
    └──► RenderTreeBuilder (OpenComponent / AddAttribute / ChildContent)
```

### 4. Theme & Asset Pipeline Flow

```text
Design.md (YAML frontmatter) ──► DesignTokensParser.Parse() ──► TentoTheme
                                                                    │
TentoConfigProvider.razor ◄─────────────────────────────────────────┘
    │ emits inline `--tento-*` vars + `.dark` / `[data-theme="dark"]`
    ▼
Browser CSS Engine ◄── @theme inline (tentoui.theme.css) ◄── Tailwind v4 CLI
                                                                ▲
                                        tentoui.classes.txt ────┘
                                  (synced via TentoUI.targets)
```

## Build Order & Phase Dependencies

Because TentoUI's subsystems share boundaries (e.g., new components depend on `TentoComponentBase`, `TentoJsModule`, expanded theme tokens, and `generate-tentoui-classes.ps1`), the recommended build order is:

1. **Foundation — JS Interop & Bug Fixes (No Breaking Surface Changes)**
   - Convert `tentoui.js` to ES module exports + per-instance handles (`tentoTour`, `tentoCommandPalette`, `tentoAudio` throttled, `tentoModal`, `tentoToc`) while keeping `window.*` compatibility.
   - Introduce `TentoJsModule` helper and fix `Modal.razor`, `Tour.razor`, `MainLayout.razor`, `TableOfContents.razor`, `TentoConfigProvider.razor`, and silent `catch` blocks.
   - Tighten `scripts/generate-tentoui-classes.ps1` and regenerate `tentoui.classes.txt`.
2. **Structural Refactors (Isolated Subsystems)**
   - Refactor `Table.razor` -> `TableState<TItem>` + `Table.razor.cs` + `Table.razor` (verified by existing + new `TableState` unit tests).
   - Refactor `TentoMarkupRenderer.cs` -> `MarkupParser` + `MarkupComponentRegistry` + `MarkupDemoDefaults` + `TentoMarkupRenderer` (verified by docs rendering tests).
3. **Verification & CI Gates**
   - Add `dotnet test` gate to `.github/workflows/deploy-docs.yml` and Playwright E2E suite for `tentoui.js` behaviors.
4. **Theming Expansion (Builds on Clean Baseline)**
   - Harden `DesignTokensParser.cs`, expand `TentoTheme` / `DarkThemeOptions` / `tentoui.theme.css`, and regenerate `tentoui.classes.txt`.
5. **New Components (Consumes Hardened Base, JS Interop, and Expanded Tokens)**
   - Implement approved Ant Design-inspired components using `TentoComponentBase` / `TentoInputBase<TValue>`, `TentoJsModule` (if DOM interop is needed), semantic `--tento-*` tokens, `TentoMarkupRenderer` registry entries, and `generate-tentoui-classes.ps1`.

## Anti-Patterns

### Global Mutable State in `tentoui.js`
**What people do:** Storing `_dotnetHelper`, `_targetSelector`, or `_activeId` directly on a singleton JS object (`tentoTour`, `tentoToc`).
**Why it's wrong:** Multiple component instances or overlapping Blazor route transitions overwrite each other's callbacks and leak `DotNetObjectReference` instances.
**Do this instead:** Return a closure-scoped handle `{ update(...), dispose() }` per component mount and store the `IJSObjectReference` on the C# component for `DisposeAsync`.

### Unconditional Disposal Interop in Blazor Components
**What people do:** Calling `JSRuntime.InvokeVoidAsync("...close", ...)` in `DisposeAsync()` even when the JS resource was never initialized, or wrapping it in bare `catch { }`.
**Why it's wrong:** Triggers unnecessary JS interop during teardown/prerendering and masks real `JSException` bugs.
**Do this instead:** Track initialization state (`_isOpen` / `_handle is not null`), only invoke cleanup when active, and catch only `JSDisconnectedException`, `TaskCanceledException`, `OperationCanceledException`, and `ObjectDisposedException`.

### Mixing AST Parsing, Reflection, and `RenderTreeBuilder` in One File
**What people do:** Keeping tokenizer, assembly reflection, demo sample strings, and `RenderTreeBuilder` calls in a 1,700-line `ComponentBase`.
**Why it's wrong:** Makes it impossible to unit-test markup parsing or generic component resolution without booting a full Blazor renderer.
**Do this instead:** Keep `MarkupParser` pure and stateless, isolate `MarkupComponentRegistry`, and keep `TentoMarkupRenderer` focused solely on `RenderTreeBuilder` emission.

### Unconstrained Regex Scanning for `tentoui.classes.txt`
**What people do:** Matching `[A-Za-z!@\-]...` across entire `.cs` and `.razor` files.
**Why it's wrong:** Emits C# method names, namespaces, and XML doc words into Tailwind's `@source` manifest.
**Do this instead:** Scope extraction to HTML `class` attributes and C# class-builder string literals.

## Integration Points

### Internal Boundaries

| Boundary | Communication | Notes |
|----------|---------------|-------|
| `Table.razor` <-> `TableState<TItem>` | Direct method calls + property sync in `OnParametersSet` | `TableState<TItem>` has zero dependency on `IJSRuntime` or `RenderTreeBuilder` |
| `TentoUI` Components <-> `tentoui.js` | `IJSObjectReference` via `TentoJsModule` (`./_content/TentoUI/tentoui.js`) | Per-instance handles disposed in `IAsyncDisposable.DisposeAsync` |
| `TentoTheme` <-> `tentoui.theme.css` | `--tento-*` CSS custom properties | `TentoConfigProvider` emits inline styles; `@theme inline` maps them to Tailwind utilities |
| `src/TentoUI` <-> `TentoUI.targets` | MSBuild `BeforeBuild;BeforeRebuild;TailwindBuild` | Syncs `tentoui.theme.css` and `tentoui.classes.txt` into consumer `tailwind/tentoui/` |
| `TentoMarkupRenderer` <-> `TentoUI` | `MarkupComponentRegistry` reflection + closed-generic map | New generic components added to `TentoUI` must be registered if used in docs |

## Sources

- `src/TentoUI/wwwroot/tentoui.js` (474 lines — inspected directly)
- `src/TentoUI/Components/Feedback/Modal.razor` & `src/TentoUI/Components/Feedback/Tour/Tour.razor` (inspected directly)
- `src/TentoUI/Components/DataDisplay/Table/Table.razor` (928 lines — inspected directly)
- `src/TentoUI.Docs/Components/TentoMarkupRenderer.cs` (1,732 lines — inspected directly)
- `src/TentoUI/Configuration/TentoTheme.cs`, `TentoConfigProvider.razor`, `DesignTokensParser.cs` (inspected directly)
- `src/TentoUI/tailwind/tentoui.theme.css`, `src/TentoUI/build/TentoUI.targets`, `scripts/generate-tentoui-classes.ps1` (inspected directly)
- `.planning/codebase/ARCHITECTURE.md` & `.planning/codebase/CONCERNS.md`

---
*Architecture research for: TentoUI refactoring, JS interop hardening, theming, and new components*
*Researched: 2026-11-25*
