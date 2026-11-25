# Pitfalls Research

**Domain:** .NET 10 Blazor RCL Refactoring, JS Interop, Tailwind CSS v4 Theming, Playwright WASM E2E, and Ant Design Components (TentoUI)
**Researched:** 2026-11-25
**Confidence:** HIGH

## Critical Pitfalls

### Pitfall 1: Dual-Mode JS Interop (Classic `<script>` vs. ES Module `import()`) Breaking Consumers or Leaking State

**What goes wrong:**
Converting `src/TentoUI/wwwroot/tentoui.js` from classic global `const tentoModal = ...` declarations to ES module `export`s—or mixing the two—breaks either existing consumers who load `<script src="_content/TentoUI/tentoui.js"></script>` (where `export` causes a `SyntaxError: Unexpected token 'export'` in a non-module `<script>` tag) OR consumers who rely on dynamic `import("./_content/TentoUI/tentoui.js")` (as `Modal.razor` currently attempts on `JSException`, where non-exported `const` bindings are module-scoped and invisible to `window`). Additionally, if `tentoui.js` is loaded once as a `<script>` and again via `import()`, module-level singletons (`activeModals`, `tentoTour`, `tentoCommandPalette._activeCallbacks`) split into two separate state instances.

**Why it happens:**
In a Blazor RCL, classic `<script>` tags execute in global scope, whereas `JSRuntime.InvokeAsync<IJSObjectReference>("import", ...)` executes in ES module scope. Developers often add `export` without removing the classic `<script>` recommendation (breaking classic consumers with syntax errors), or attach `window.tentoX = ...` inside an ES module without realizing `import()` is asynchronous and `IJSObjectReference.InvokeVoidAsync("open", ...)` vs `JSRuntime.InvokeVoidAsync("tentoModal.open", ...)` use different receiver semantics.

**How to avoid:**
1. Pick one canonical loading model or design an explicit dual-safe pattern:
   - **Recommended for TentoUI:** Keep `tentoui.js` as a true ES module (`export const tentoModal = ...`) loaded lazily via a single shared `IJSObjectReference` service (e.g., `TentoJsInterop` scoped service) so consumers don't even need a `<script>` tag, **OR** if backwards compatibility with `<script src="_content/TentoUI/tentoui.js">` is required, keep `tentoui.js` as an IIFE that attaches to `globalThis.TentoUI` / `window.tentoModal` and create a tiny ES module wrapper `tentoui.module.js` that re-exports from `globalThis`. Never put top-level `export` in a file referenced by a non-`type="module"` `<script>` tag.
2. Always dispose `IJSObjectReference` (`await _module.DisposeAsync()`) inside `IAsyncDisposable.DisposeAsync()`, catching `JSDisconnectedException`, `TaskCanceledException`, and `ObjectDisposedException` (for Blazor Server / prerendered circuits).
3. Key per-instance JS state (`tentoTour`, `tentoCommandPalette`, `tentoModal`) by a component-generated `instanceId` or return a `{ dispose() }` `IJSObjectReference` handle that is stored in C# and invoked in `DisposeAsync()`.

**Warning signs:**
- `Uncaught SyntaxError: Unexpected token 'export'` in browser console when loading `TentoUI.Docs` or a consumer app with `<script src="_content/TentoUI/tentoui.js">`.
- `Could not find 'tentoModal.open'` in `window` after dynamic `import()`.
- `Cannot invoke method on disposed DotNetObjectReference` after navigating away from a page with `CommandPalette` or `Tour`.

**Phase to address:**
Phase 1 (JS Interop & Bug Remediation)

---

### Pitfall 2: Breaking `Table<TItem>` RenderTree Identity, Cascading Registration, or State Transitions During Refactoring

**What goes wrong:**
Extracting `Table.razor` (928 lines) into `TableState<TItem>` + `Table.razor.cs` + child subcomponents (`TableHeader`, `TableBody`, `TablePagination`) causes subtle regressions:
1. `<CascadingValue Value="@this" IsFixed="true">` breaks if `TableColumn<TItem>` registers itself during `OnInitialized` against a `TableState<TItem>` that isn't initialized yet or is recreated on parameter changes.
2. Splitting rows/columns into child components without `@key` on rows/columns causes Blazor's diffing engine to reuse DOM nodes across sort/filter/page changes, leaving stale checkbox states, expanded row states, or input focus on the wrong row.
3. Moving `StateHasChanged()` into `TableState<TItem>` events without marshaling or without triggering parent re-render causes sorting/filtering to update internal state while the UI stays stale (or triggers infinite `OnParametersSet` -> `StateHasChanged` loops).

**Why it happens:**
`Table<TItem>` currently keeps all state (`_currentPage`, `_sortColumn`, `_filters`, `_selectedKeys`, `_expandedKeys`, `_columns`) in one component instance, so every event handler implicitly calls `StateHasChanged()` on `Table<TItem>` and `@this` is always in sync. Splitting into subcomponents introduces Blazor parameter-diffing boundaries (`ShouldRender`, `EventCallback` vs `Action`, `CascadingValue` re-evaluation).

**How to avoid:**
1. Keep `Table<TItem>` as a partial class (`Table.razor` + `Table.razor.cs`) for the first step, and extract **pure, stateless/state-container logic** into a plain C# `TableState<TItem>` class (sorting, filtering, pagination slicing, selection set management) that has **zero** dependency on `IJSRuntime` or `ComponentBase`—making it directly unit-testable with xUnit.
2. Preserve `@key="GetRowKey(item)"` on rendered `<tr>` elements and `@key="col"` on `<th>`/`<td>` elements whenever refactoring table rendering into subcomponents.
3. Never mutate `DataSource` in-place; always compute a derived `IReadOnlyList<TItem>` view and reset `_currentPage = 1` deterministically when filter criteria change (and only when filter criteria actually change, not on every `OnParametersSet`).
4. Run all existing `TableCustomizationTests.cs`, `DataDisplayTests.cs`, and `AdversarialStressTests.cs` after each incremental extraction step.

**Warning signs:**
- Selecting row 1, sorting a column, and seeing row 1's checkbox remain checked on the new item in position 1.
- `TableColumn<TItem>` columns appearing in reverse order or duplicating on re-render.
- Pagination resetting to page 1 on unrelated parent `StateHasChanged()` calls.

**Phase to address:**
Phase 2 (Monolithic Component Refactoring — `Table<TItem>` & `TentoMarkupRenderer`)

---

### Pitfall 3: Over-Tightening `generate-tentoui-classes.ps1` and Stripping Dynamic or Interpolated Tailwind Classes

**What goes wrong:**
Tightening `scripts/generate-tentoui-classes.ps1` to only extract static `class="..."` attributes or simple `CssBuilder.AddClass("...")` literals drops Tailwind classes constructed via:
- `switch` expressions returning class strings (e.g., `Size switch { ButtonSize.Small => "px-2.5 py-1 text-xs", ... }`)
- Ternary expressions inside Razor attributes (`@(Active ? "bg-primary-500 text-white" : "text-slate-600")`)
- `CssBuilder` chains spanning multiple lines or helper methods (`GetVariantClasses()`)
- Arbitrary value / variant prefixes (`dark:bg-slate-900/70`, `hover:bg-primary-600`, `data-[state=open]:animate-in`, `group-hover:opacity-100`).

Because TentoUI ships compiled assemblies and consumers scan `tailwind/tentoui.classes.txt` via `@source`, any missing token silently disappears from the consumer's compiled CSS—and **also** from `TentoUI.Docs` if `deploy-docs.yml` runs the script before `npm run css:build`!

**Why it happens:**
The current regex in `generate-tentoui-classes.ps1` (`[A-Za-z!@\-][A-Za-z0-9:\-\/\[\]\.%_!#,()=&>*]*`) is overly broad (capturing C# identifiers like `DotNetObjectReference.Create(this)`), so the temptation is to replace it with an overly narrow regex like `class="([^"]+)"`, which misses C#-computed classes in `.cs` and `@code {}` blocks.

**How to avoid:**
1. Extract tokens from **string literals** (both `"..."` in `.cs`/`.razor` and `class="..."` / `Class="..."` Razor attributes), stripping C# interpolation expressions (`{...}`) first rather than ignoring `.cs` files or `switch` arms.
2. Filter out obvious non-CSS noise (tokens containing `=>`, `::`, `()`, or starting with uppercase C# PascalCase identifiers unless they are known Tailwind/Tento prefixes, or tokens without `-` that aren't valid single-word Tailwind utilities like `flex`, `grid`, `block`, `hidden`, `relative`, `absolute`, `fixed`, `sticky`, `truncate`, `border`, `rounded`, `shadow`, `italic`, `underline`, `container`).
3. **Verify against a baseline diff:** Before and after changing `generate-tentoui-classes.ps1`, diff the generated `tentoui.classes.txt` and run `npm run css:build` in `src/TentoUI.Docs` to confirm **zero** previously generated utility classes used by components were dropped from `app.css` output.

**Warning signs:**
- `tentoui.classes.txt` shrinks from ~4,000+ tokens to <500 tokens, or loses `dark:*`, `hover:*`, `focus-visible:*`, `bg-primary-*` classes.
- A component looks unstyled only in `Release` / `TentoUI.Docs` deployed build (where Tailwind purges unused classes) while working in local cached CSS.

**Phase to address:**
Phase 3 (Performance & Build Pipeline Optimization)

---

### Pitfall 4: Flaky Playwright E2E Tests Against Blazor WebAssembly Hydration, Base Paths, and Pre-Rendered/Static Hosting

**What goes wrong:**
Playwright E2E tests written for `TentoUI.Docs` pass locally against `dotnet run` but fail intermittently or consistently in GitHub Actions CI because:
1. **WASM Hydration Race:** Playwright finds a button or `Ctrl+K` target in the DOM (or waits for `networkidle`) before Blazor WebAssembly has finished downloading `.wasm` assemblies and attaching event listeners—clicks or `Ctrl+K` keystrokes happen on dead DOM before `Program.Main` finishes.
2. **GitHub Pages `<base href>` Mismatch:** `deploy-docs.yml` rewrites `<base href="/" />` to `/<repo-name>/` or `/next/` using `sed`. If Playwright tests hardcode `/` or `/components/modal` without respecting `<base href>`, relative `_content/TentoUI/tentoui.js` or `_framework/blazor.webassembly.js` 404s.
3. **`dotnet serve` / `http-server` Missing MIME Types or SPA Fallback:** Serving `dotnet publish` output with a naive static server returns `404` on deep-linked routes (`/components/table`) or serves `.wasm` / `.br` / `.gz` without proper headers, stalling WASM boot.

**Why it happens:**
Blazor WebAssembly has a multi-phase boot sequence (HTML load -> `blazor.webassembly.js` -> `.wasm` / `.dll` fetch -> Mono/CoreCLR runtime init -> initial render -> `OnAfterRenderAsync` JS interop setup). Standard Playwright `page.GotoAsync()` resolves at `load`, long before Blazor interactive handlers are bound.

**How to avoid:**
1. **Wait for an explicit WASM-ready signal:** In `TentoUI.Docs` (e.g., `MainLayout.razor` `OnAfterRenderAsync(firstRender: true)`), set a deterministic DOM marker like `data-tento-ready="true"` on `<body>` or `#app` after JS interop initialization completes, and have Playwright `await page.Locator("body[data-tento-ready='true']").WaitForAsync()` before interacting.
2. **Serve the published `wwwroot` properly in CI:** Use `dotnet tool` (`dotnet-serve`) or a lightweight Kestrel static file host / `Microsoft.AspNetCore.Components.WebAssembly.DevServer` with SPA fallback (`index.html`) and `.wasm` MIME support, rather than `npx http-server` without SPA routing.
3. **Assert zero `console.error` and `pageerror`:** Attach `page.PageError` and `page.Console` listeners in the Playwright fixture so any unhandled `JSException` or `DotNetObjectReference` error fails the test immediately—even if the UI visually looks okay.

**Warning signs:**
- Tests pass with `--headed` or `SlowMo` locally but fail in headless Ubuntu CI with timeout waiting for modal/tour/command-palette.
- `404` for `_framework/blazor.boot.json` or `_content/TentoUI/tentoui.js` in CI Playwright traces.

**Phase to address:**
Phase 4 (CI & Playwright E2E Testing)

---

### Pitfall 5: Breaking Tailwind v4 `@theme inline` + CSS Variable Fallbacks or `DesignTokensParser` Backwards Compatibility

**What goes wrong:**
When expanding CSS variable tokens in `tentoui.theme.css` and `TentoConfigProvider.razor` (for dark mode, surface/border/text tokens, or component-level tokens):
1. Putting Tailwind utility classes directly inside `@theme inline` that reference CSS variables without default fallbacks (`--color-surface: var(--tento-surface);`) causes broken colors when a consumer omits `<TentoConfigProvider>`.
2. Modifying `DesignTokensParser.cs` to handle more YAML frontmatter edge cases (4-space indentation, inline `# comments`, quoted values, nested `dark:` overrides) breaks existing `Design.md` formats or `DesignConverter.razor` live preview if parser behavior changes for unquoted hex/rgb strings or case-insensitive keys.
3. Using `var(--tento-...)` inside Tailwind opacity modifiers (`bg-surface/80`) fails in Tailwind v4 if the CSS variable is defined as a raw color string that isn't compatible with CSS `color-mix(in oklab, ...)` or if `@theme inline` isn't used correctly.

**Why it happens:**
Tailwind v4's `@theme inline` inlines the `var(--tento-...)` expression into generated utility classes rather than resolving it at build time. If the underlying `--tento-*` variable is unset or invalid, the browser's CSS cascade falls back to `initial` (transparent/black) unless a fallback is provided in `var(--tento-x, #fallback)`.

**How to avoid:**
1. Always provide explicit fallbacks in `tentoui.theme.css`: `--color-token: var(--tento-token, <sensible-default>);`.
2. Keep `TentoUI`'s zero-hex component rule intact: components should use Tailwind semantic classes (`bg-primary-500`, `text-surface-foreground`, etc.) rather than inline hex values, and `TentoConfigProvider` should emit `--tento-*` variables scoped to its wrapper element (plus `.dark` / `[data-theme="dark"]` overrides).
3. Expand `DesignTokensParserTests.cs` **first** with edge-case fixtures (4-space indent, inline comments, quoted hex `#fff`, missing `dark:` block, empty frontmatter) before refactoring `DesignTokensParser.cs`.

**Warning signs:**
- Components render with transparent backgrounds or invisible borders when rendered outside `<TentoConfigProvider>` (e.g., in bUnit tests or minimal consumer apps).
- `DesignConverter.razor` silently drops dark-mode tokens from valid `Design.md` files.

**Phase to address:**
Phase 5 (Theming & Design Token System)

---

### Pitfall 6: Implementing Complex Ant Design Components Without Portals/Z-Index Stacking, Keyboard Navigation, or Form/WASM-Size Discipline

**What goes wrong:**
Adding complex Ant Design components (e.g., `Transfer`, `TreeSelect`, `Cascader`, `Mentions`, `ColorPicker`, `Splitter`, `Carousel`, `Calendar`, or `Descriptions`) introduces four recurring failures in Blazor RCLs:
1. **Overflow Clipping:** Popups/dropdowns (`TreeSelect`, `Cascader`, `ColorPicker`, `Mentions`) rendered inside a container with `overflow-hidden` or `overflow-auto` (like `Table` or `Modal` body) get clipped unless positioned with `fixed` + `getBoundingClientRect()` JS interop or rendered in a top-level host.
2. **Broken `EditContext` / `FormItem` Integration:** New data-entry components that inherit `TentoComponentBase` instead of `TentoInputBase<TValue>` fail to show validation errors, `FormItem` labels, or `FieldIdentifier` dirty states inside `<EditForm>` and `<Form>`.
3. **Missing `TentoMarkupRenderer` & `tentoui.classes.txt` Registration:** A new generic component (e.g., `TreeSelect<TValue>` or `Transfer<TItem>`) works in C# but crashes or renders blank in `TentoUI.Docs` live examples because `TentoMarkupRenderer` lacks a closed-generic mapping, or its classes weren't regenerated into `tentoui.classes.txt`.
4. **WASM Bundle Bloat from `LucideIcons.cs`:** Adding dozens of new SVG paths to the static `LucideIcons.cs` dictionary for new components increases `TentoUI.dll` size for every WASM consumer, even those who don't use those components.

**Why it happens:**
Complex Ant Design components combine overlay positioning, multi-key ARIA keyboard navigation (`ArrowUp`/`ArrowDown`/`Home`/`End`/`Escape`), and generic value binding. Rushing to match visual parity in `.razor` skips the RCL integration seams (`TentoInputBase<TValue>`, `TentoMarkupRenderer`, `generate-tentoui-classes.ps1`, `A11yContractTests`).

**How to avoid:**
1. Every new `DataEntry` component must inherit `TentoInputBase<TValue>` and be tested in both standalone `@bind-Value` and `<EditForm>`/`<Form>` contexts.
2. Every overlay-based component must reuse a shared positioning/dismissal JS helper (not ad-hoc `document.addEventListener('click', ...)` singletons) and handle `Escape` + outside click + `DisposeAsync()`.
3. Add a checklist gate for every new component: bUnit unit tests + `A11yContractTests` entry + `TentoMarkupRenderer` registration (if generic) + `generate-tentoui-classes.ps1` run + Docs page.

**Warning signs:**
- Dropdown menu is cut off inside a `<Modal>` or scrollable `<Table>`.
- `EditForm` submit doesn't highlight the new input as invalid.
- Live code example in `TentoUI.Docs` throws `Cannot create an instance of ... because Type.ContainsGenericParameters is true`.

**Phase to address:**
Phase 6 (New Ant Design Components)

---

## Technical Debt Patterns

| Shortcut | Immediate Benefit | Long-term Cost | When Acceptable |
|----------|-------------------|----------------|-----------------|
| Empty `catch { }` / `catch (Exception) { }` around JS interop | Silences prerender/disposal noise quickly | Hides real `JSException` bugs (like `Modal.razor`'s broken `import()` fallback) and `DotNetObjectReference` leaks | **Never.** Catch `JSDisconnectedException`, `TaskCanceledException`, `ObjectDisposedException` explicitly and log/handle `JSException`. |
| `async void` on Blazor event/navigation handlers (`TableOfContents.razor`) | Matches `EventHandler` delegate signature (`LocationChanged`) | Unhandled exceptions crash the WASM runtime or Server circuit | **Never** without a top-level `try/catch` wrapping the entire method body (or delegating immediately to a `Task` helper with full exception handling). |
| Global singleton objects in `tentoui.js` (`tentoTour`) | No need to pass/track instance IDs | Second `<Tour>` or rapid remount overwrites `_targetSelector` and `_dotnetHelper` | **Never** for stateful per-component helpers. Only acceptable for truly stateless utilities (`tentoClipboard.copy`). |
| Suppressing `CS1591` globally in `TentoUI.csproj` | Clean build output while iterating | Public NuGet APIs ship without IntelliSense XML docs | Acceptable **only** in `TentoUI.Tests` / `TentoUI.Docs`; remove from `TentoUI.csproj` as public APIs are documented. |
| Suppressing `NU1902`/`NU1903` in `TentoUI.Tests.csproj` | Unblocks builds when transitive test packages have advisories | Real vulnerabilities in NuGet graph go unnoticed | **Never** long-term; audit with `dotnet list package --vulnerable --include-transitive` and remove suppressions. |

## Integration Gotchas

| Integration | Common Mistake | Correct Approach |
|-------------|----------------|------------------|
| **NuGet Consumer Asset Sync (`TentoUI.targets`)** | Changing paths in `src/TentoUI/tailwind/` without updating `TentoUI.targets` (`TentoUITailwindSource` / `Pack="true"`) | Keep `tentoui.theme.css` and `tentoui.classes.txt` paths synced in both `TentoUI.csproj` and `build/TentoUI.targets`, and test `dotnet pack` output. |
| **bUnit JSInterop (`JSRuntimeMode.Loose`)** | Relying solely on `Loose` mode for all tests, which masks broken JS method names or un-disposed `IJSObjectReference` handles | Use `JSInterop.SetupVoid(...)` / `SetupModule(...)` in targeted tests to verify exact JS calls and disposal, backed by Playwright for real DOM behavior. |
| **GitHub Pages Multi-Version Deploy (`deploy-docs.yml`)** | Merging `gh-pages` and rewriting `<base href="/" />` via `sed` without running `dotnet test` first | Gate `deploy-docs.yml` on `dotnet test` (and Playwright E2E) before `upload-pages-artifact`, and verify relative asset paths (`_content/TentoUI/...`). |
| **Tailwind v4 `@custom-variant dark`** | Using `dark:` classes assuming `prefers-color-scheme` while `TentoConfigProvider` toggles `.dark` / `[data-theme="dark"]` | Always test dark mode with `tentoui.theme.css`'s `@custom-variant dark (&:where(.dark, .dark *, [data-theme="dark"], [data-theme="dark"] *));`. |

## Performance Traps

| Trap | Symptoms | Prevention | When It Breaks |
|------|----------|------------|----------------|
| **Unthrottled `timeupdate` JS-to-.NET interop (`tentoAudio.init`)** | 4+ `invokeMethodAsync("OnJsTimeUpdate")` calls/sec per audio player, causing continuous Blazor `StateHasChanged` re-renders | Throttle in JS (emit only when `Math.floor(currentTime)` changes or max once per 250ms) and only update UI state when displayed value changes | Noticeable CPU/UI lag on Blazor Server circuits or when multiple `AudioPlayer`/`Voiceform` components are mounted |
| **Synchronous base64 encoding in `FileDropzone.razor`** | UI freezes briefly on WASM main thread when dropping multiple 5 MB images (`MemoryStream` + `Convert.ToBase64String`) | Limit concurrent thumbnail generation (e.g., `SemaphoreSlim(2)`) or use JS `URL.createObjectURL` for image previews and revoke URLs on removal/disposal | Selecting 3+ multi-megabyte images at once in `FileDropzone` |
| **Bloated `tentoui.classes.txt` (`generate-tentoui-classes.ps1`)** | Slow Tailwind v4 `@source` scanning in both `TentoUI.Docs` and every NuGet consumer's CSS build | Restrict extraction to string literals and Razor class attributes, excluding C# identifiers and XML doc comments | Every Tailwind rebuild in `TentoUI.Docs` and consumer apps |
| **Reflection assembly scanning on every `TentoMarkupRenderer` render** | Slow initial docs page render or high memory churn if component map isn't cached statically | Cache the component type registry in a `static` `FrozenDictionary<string, Type>` initialized once | Rendering pages with many live `<TentoMarkupRenderer>` code blocks |

## Security Mistakes

| Mistake | Risk | Prevention |
|---------|------|------------|
| **Passing untrusted strings to `@((MarkupString)...)` in `Icon.razor` or `TentoMarkupRenderer`** | Stored/reflected XSS if custom SVG paths or raw HTML snippets are ever accepted from user input | Keep `LucideIcons` strictly static; if custom icon registration is ever added, sanitize or restrict to `<path>`/`<circle>`/`<rect>`/`<line>`/`<polyline>`/`<polygon>` attributes without `on*` handlers or `<script>`. |
| **Unvalidated CSS selectors in `tentoTour.getTargetRect(selector)`** | `SyntaxError` in `document.querySelector` (already caught) or unexpected DOM probing if `TargetSelector` is bound to untrusted data | Document `TourStep.TargetSelector` as developer-only configuration and validate/handle invalid selectors gracefully without throwing. |
| **Upgrading `FluentAssertions` past `6.12.2` without license review** | Commercial licensing non-compliance for enterprise/commercial contributors | Pin `FluentAssertions` at `6.12.2` (MIT/Apache) or migrate assertions to xUnit `Assert.*` / `Shouldly`. |

## UX Pitfalls

| Pitfall | User Impact | Better Approach |
|---------|-------------|-----------------|
| **Unconditional `ReleaseFocusTrapAsync` on `Modal.DisposeAsync()`** | Unnecessary JS interop call on disposal when `Modal` was never opened; if buggy, could alter `document.body.style.overflow` or focus | Track `_focusTrapActive` boolean in `Modal.razor` and only call `ReleaseFocusTrapAsync()` in `DisposeAsync()` if `_focusTrapActive` is `true`. |
| **Lost focus restoration when closing stacked `Modal`s** | Closing a confirmation modal inside another modal restores focus to `<body>` or unlocks body scroll prematurely | Maintain `activeModals` stack in `tentoModal` (already started) and verify nested modal open/close in Playwright E2E. |
| **Scroll-spy `TableOfContents` misfiring on rapid WASM navigation** | TOC highlights wrong heading or throws on disposed `DotNetObjectReference` after fast route changes | Cancel pending `CancellationTokenSource` on `LocationChanged`, disconnect `IntersectionObserver` in `DisposeAsync()`, and avoid `async void` without full `try/catch`. |

## "Looks Done But Isn't" Checklist

- [ ] **JS Interop Refactor:** Works both when `<script src="_content/TentoUI/tentoui.js">` is omitted (lazy ES module) AND verified against `DisposeAsync()` during rapid navigation (zero `DotNetObjectReference` errors in browser console).
- [ ] **`Table<TItem>` Refactor:** Tested with sorting + filtering + pagination + row selection + row expansion combined, verifying `@key` preserves row identity across state changes.
- [ ] **`TentoMarkupRenderer` Split:** All existing `TentoMarkupRendererTests.cs` pass AND generic components (`Table<TItem>`, `Select<TKey, TValue>`, `InputNumber<TValue>`) render in `TentoUI.Docs`.
- [ ] **`generate-tentoui-classes.ps1` Tightening:** `npm run css:build` in `src/TentoUI.Docs` produces identical/complete utility CSS for all dynamic `switch`/ternary component classes.
- [ ] **Playwright E2E in CI:** Runs against `dotnet publish` output (not just `dotnet watch`), waits for WASM hydration, asserts zero console/page errors, and gates `deploy-docs.yml`.
- [ ] **New Ant Design Components:** Inherit `TentoInputBase<TValue>` (if data entry), pass `A11yContractTests`, have `tentoui.classes.txt` regenerated, and are registered in `TentoMarkupRenderer` + Docs.

## Recovery Strategies

| Pitfall | Recovery Cost | Recovery Steps |
|---------|---------------|----------------|
| **Broken ES module / `<script>` loading in consumer apps** | LOW | Ship a hotfix patch restoring `globalThis` attachment alongside ES module export, or provide a single `TentoJsInterop` service without requiring manual `<script>` tags. |
| **Missing Tailwind classes in `tentoui.classes.txt`** | LOW | Restore missing pattern in `scripts/generate-tentoui-classes.ps1`, regenerate `tentoui.classes.txt`, and republish NuGet / redeploy docs. |
| **`Table<TItem>` regression after split** | MEDIUM | Revert to partial-class split (`Table.razor` + `Table.razor.cs` + `TableState<TItem>`) keeping DOM structure identical until unit + Playwright tests cover every interaction matrix. |
| **Flaky Playwright WASM tests blocking `deploy-docs.yml`** | LOW-MEDIUM | Add deterministic `data-tento-ready` hydration marker and Playwright `Expect` auto-retrying assertions instead of `Task.Delay`. |

## Pitfall-to-Phase Mapping

| Pitfall | Prevention Phase | Verification |
|---------|------------------|--------------|
| Dual-mode JS interop & `DotNetObjectReference` leaks (Pitfall 1) | Phase 1: JS Interop & Bug Remediation | bUnit `SetupVoid`/`SetupModule` disposal tests + Playwright console-error-free navigation tests |
| `Table<TItem>` & `TentoMarkupRenderer` refactor regressions (Pitfall 2) | Phase 2: Monolithic Component Refactoring | Pure xUnit `TableState<TItem>` tests + existing `TableCustomizationTests` + `TentoMarkupRendererTests` |
| Over-tightened `tentoui.classes.txt` dropping dynamic classes (Pitfall 3) | Phase 3: Performance & Build Pipeline Optimization | Diff `tentoui.classes.txt` + `npm run css:build` verification in `TentoUI.Docs` |
| Flaky Playwright WASM E2E in CI (Pitfall 4) | Phase 4: CI & Playwright E2E Testing | `deploy-docs.yml` test gate running Playwright against published WASM `wwwroot` |
| `@theme inline` fallback & `DesignTokensParser` regressions (Pitfall 5) | Phase 5: Theming & Design Token System | `DesignTokensParserTests` edge-case suite + rendering without `<TentoConfigProvider>` |
| Complex Ant Design component clipping, form binding, & docs gaps (Pitfall 6) | Phase 6: New Ant Design Components | `A11yContractTests` + `<EditForm>` integration tests + Playwright overlay/keyboard tests |

## Sources

- Repository codebase audit: `.planning/codebase/CONCERNS.md`, `.planning/codebase/TESTING.md`, `.planning/PROJECT.md`
- Inspected implementation files: `src/TentoUI/wwwroot/tentoui.js`, `src/TentoUI/Components/Feedback/Modal.razor`, `src/TentoUI/Components/DataDisplay/Table/Table.razor`, `src/TentoUI/tailwind/tentoui.theme.css`, `src/TentoUI/build/TentoUI.targets`, `scripts/generate-tentoui-classes.ps1`, `.github/workflows/deploy-docs.yml`
- .NET 10 Blazor RCL JS interop, `IJSObjectReference` disposal (`JSDisconnectedException`), Tailwind CSS v4 `@theme inline` / `@source`, and Playwright Blazor WebAssembly hydration patterns

---
*Pitfalls research for: TentoUI (.NET 10 Blazor RCL + Tailwind CSS v4 + WASM Docs)*
*Researched: 2026-11-25*
