# Phase 1: JS Interop Hardening & Bug Remediation - Research

**Researched:** 2026-11-25
**Domain:** Blazor `.NET 10` RCL + WebAssembly JS Interop, `IJSObjectReference` Module Lifecycle, `DotNetObjectReference` Disposal, and Exception Handling
**Confidence:** HIGH

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions
None — the user opted not to lock in custom preferences during discussion and delegated all gray-area implementation choices to the agent's discretion within the locked requirements (`JSINT-01` through `JSINT-08`).

### the agent's Discretion
The user opted not to lock in custom preferences during discussion and delegated all gray-area implementation choices to the agent's discretion within the locked requirements (`JSINT-01` through `JSINT-08`):

- **ES Module Loading & Classic Script Compatibility (`JSINT-01`, `JSINT-02`, `JSINT-03`):**
  - `tentoui.js` exports ES module symbols (`tentoModal`, `tentoTour`, `tentoCommandPalette`, `tentoAudio`, `tentoToc`, `tentoTheme`, `tentoClipboard`) while also assigning them on `globalThis` / `window` when loaded so classic `<script>` / `window.*` consumers continue working.
  - `TentoJsModule` lazily imports `./_content/TentoUI/tentoui.js` via `IJSRuntime.InvokeAsync<IJSObjectReference>("import", ...)` so components (`Modal`, `Tour`, `AudioPlayer`, `CommandPalette`, `TableOfContents`, `TentoConfigProvider`, typography copy) work out-of-the-box without requiring a manual `<script>` tag.
- **Exception Handling & Logging (`JSINT-02`, `JSINT-08`):**
  - `TentoJsModule.DisposeAsync` and component interop calls catch specific expected teardown/cancellation exceptions (`JSDisconnectedException`, `TaskCanceledException`, `OperationCanceledException`, `ObjectDisposedException`) cleanly.
  - Unexpected errors in `Modal`, `Tour`, `FileDropzone`, `IMessageService`, `INotificationService`, `TentoConfigProvider`, `Text`, and `Paragraph` are handled with specific exception types and structured fallback/logging (e.g., optional `ILogger` or safe fallback state) rather than silent empty `catch { }` blocks.
- **Audio `timeupdate` Throttling (`JSINT-07`):**
  - `tentoAudio.init` throttles `OnJsTimeUpdate` JS-to-.NET callbacks (e.g., max every ~250ms or whole-second change) to prevent excessive Blazor re-renders while keeping `AudioPlayer` and `Voiceform` progress smooth.
- **Per-Instance JS Handle Lifecycle (`JSINT-04`, `JSINT-05`, `JSINT-06`):**
  - `tentoTour` returns a per-instance `{ updateSelector, dispose }` handle (or equivalent instance-scoped state) so multiple `<Tour>` instances do not overwrite each other's `_dotnetHelper`, `_targetSelector`, or `_handler`.
  - `MainLayout.razor` stores and disposes the `IJSObjectReference` handle returned by `tentoCommandPalette.registerCallback` in `DisposeAsync`.
  - `TableOfContents.razor` replaces `async void OnLocationChanged` with safe async task/cancellation handling and per-instance `tentoToc` cleanup.
  - `Modal.razor` tracks whether the modal was actually opened and only invokes `ReleaseFocusTrapAsync` on disposal when needed.

### Deferred Ideas (OUT OF SCOPE)
None — discussion stayed within phase scope
</user_constraints>

<phase_requirements>
## Phase Requirements

| ID | Description | Research Support |
|----|-------------|------------------|
| JSINT-01 | `tentoui.js` exports ES module functions (`tentoModal`, `tentoTour`, `tentoCommandPalette`, `tentoAudio`, `tentoToc`, `tentoTheme`, `tentoClipboard`) while preserving `window.*` bindings for classic `<script>` tag consumers | ES module `export { ... }` + `globalThis`/`window` assignment in `src/TentoUI/wwwroot/tentoui.js`, plus `type="module"` update on `src/TentoUI.Docs/wwwroot/index.html:45` |
| JSINT-02 | Shared `TentoJsModule` helper lazily imports `./_content/TentoUI/tentoui.js` and standardizes `DisposeAsync` exception handling (`JSDisconnectedException`, `TaskCanceledException`, `OperationCanceledException`, `ObjectDisposedException`) without silent empty `catch { }` blocks | `TentoJsModule` in `src/TentoUI/Extensibility/TentoJsModule.cs` using direct-first + `JSException` lazy-import fallback so existing bUnit `JSInterop.SetupVoid` tests and zero-script-tag consumers both work |
| JSINT-03 | `Modal.razor` only invokes `ReleaseFocusTrapAsync` on disposal when the modal was actually opened, and its ES module fallback works without requiring a manual `<script>` tag | `_focusTrapActive` guard in `src/TentoUI/Components/Feedback/Modal.razor` + migration to `TentoJsModule` |
| JSINT-04 | `Tour.razor` and `tentoTour` use per-instance `{ updateSelector, dispose }` JS handles so multiple `<Tour>` instances do not overwrite each other's state | Per-instance closure handle returned by `tentoTour.startTracking` in `tentoui.js` + `IJSObjectReference _trackerHandle` in `src/TentoUI/Components/Feedback/Tour/Tour.razor` |
| JSINT-05 | `MainLayout.razor` stores and disposes the `tentoCommandPalette.registerCallback` handle in `DisposeAsync` to prevent stale `DotNetObjectReference` invocations | `IAsyncDisposable` + `_commandPaletteHandle` disposal in `src/TentoUI.Docs/Layout/MainLayout.razor` |
| JSINT-06 | `TableOfContents.razor` replaces `async void OnLocationChanged` with safe async task/cancellation handling and per-instance `tentoToc` cleanup | `CancellationTokenSource` + `HandleLocationChangedAsync(CancellationToken)` + per-instance `tentoToc.create()` handle in `src/TentoUI.Docs/Components/TableOfContents.razor` and `tentoui.js` |
| JSINT-07 | `tentoAudio.init` throttles `timeupdate` JS-to-.NET callbacks (e.g., max every 250ms or whole-second change) to eliminate excessive Blazor re-renders | Timestamp + whole-second throttle gate in `tentoAudio.init` (`tentoui.js`) with safe `.catch` on disposed `DotNetObjectReference` |
| JSINT-08 | Empty `catch` blocks across `Modal`, `Tour`, `FileDropzone`, `IMessageService`, `INotificationService`, `TentoConfigProvider`, `Text`, and `Paragraph` are replaced with specific exception handling or structured fallback/logging | Specific exception catches + optional `ILogger` resolution via `IServiceProvider?.GetService<ILoggerFactory>()` (bUnit-safe) across all 8 targets |
</phase_requirements>

## Project Constraints (from GEMINI.md)

- **Tech stack:** .NET 10 (`net10.0`), Blazor RCL + WebAssembly, Tailwind CSS v4 (`@tailwindcss/cli` 4.3.3) — must preserve zero-hex semantic token architecture and NuGet consumer MSBuild asset sync (`TentoUI.targets`) `[VERIFIED: GEMINI.md]`.
- **Testing:** All existing 307 bUnit tests must remain green; new JS interop behaviors must be verified in a real browser environment `[VERIFIED: GEMINI.md]`.
- **Compatibility:** Keep `FluentAssertions` at `6.12.2` (MIT/Apache) or use xUnit assertions to avoid commercial licensing issues `[VERIFIED: GEMINI.md]`.
- **Conventions:** All visual components inherit `TentoComponentBase`; private fields use `_camelCase`; async methods end with `Async`; `IJSObjectReference` holders implement `IAsyncDisposable` `[VERIFIED: GEMINI.md]`.

## Summary

Phase 1 addresses eight concrete JS interop and error-handling defects identified in `.planning/codebase/CONCERNS.md` across `src/TentoUI/wwwroot/tentoui.js`, core library components (`Modal`, `Tour`, `AudioPlayer`, `Voiceform`, `CommandPalette`, `FileDropzone`, `TentoConfigProvider`, `Text`, `Paragraph`), feedback services (`IMessageService`, `INotificationService`), and `TentoUI.Docs` (`MainLayout`, `TableOfContents`).

The central architectural improvement is introducing a shared `TentoJsModule` (`IAsyncDisposable`) helper in `src/TentoUI/Extensibility/TentoJsModule.cs` that unifies lazy ES module loading (`./_content/TentoUI/tentoui.js`), standardized teardown exception handling (`JSDisconnectedException`, `TaskCanceledException`, `OperationCanceledException`, `ObjectDisposedException`, `InvalidOperationException`), and optional `ILogger` diagnostics. Crucially, `TentoJsModule` must attempt direct `IJSRuntime.InvokeAsync` first and fall back to `import("./_content/TentoUI/tentoui.js")` + `_module.InvokeAsync` on `JSException`: this preserves compatibility with classic `<script>` consumers AND keeps existing bUnit tests (such as `AuditRemediationTests.Modal_FocusTrap_InvokesDirectJSInterop`) green without requiring every test to mock `import`.

**Primary recommendation:** Build `TentoJsModule` first, upgrade `tentoui.js` to dual ES-module + `window.*` exports with per-instance `tentoTour`/`tentoToc` handles and throttled `tentoAudio`, then migrate each component/service to `TentoJsModule` and specific exception handling.

## Architectural Responsibility Map

| Capability | Primary Tier | Secondary Tier | Rationale |
|------------|-------------|----------------|-----------|
| ES module loading, caching & safe disposal (`TentoJsModule`) | Browser / Client (Blazor C# Interop) | — | Bridges .NET component lifecycles with browser `IJSObjectReference` without leaking across circuits |
| Focus trap, tour tracking, audio throttling, scroll-spy DOM observers (`tentoui.js`) | Browser / Client (JS DOM) | — | Direct DOM manipulation (`querySelector`, `IntersectionObserver`, `HTMLAudioElement`, `keydown`) cannot run in .NET |
| Component lifecycle state (`_focusTrapActive`, `_trackerHandle`, `_navCts`) | Browser / Client (Blazor Component) | — | Blazor components own render/disposal boundaries (`OnAfterRenderAsync`, `DisposeAsync`) |
| Timer & cancellation cleanup (`MessageService`, `NotificationService`) | Browser / Client (Scoped DI Service) | — | Scoped services manage `CancellationTokenSource` timers independently of component DOM |

## Standard Stack

### Core (Existing — No New External Packages Required)
| Library | Version | Purpose | Why Standard |
|---------|---------|---------|--------------|
| `Microsoft.AspNetCore.Components.Web` | `10.0.11` `[VERIFIED: src/TentoUI/TentoUI.csproj:33]` | `IJSRuntime`, `IJSObjectReference`, `JSException`, `JSDisconnectedException`, `DotNetObjectReference` | Core Blazor RCL framework |
| `Microsoft.Extensions.Logging.Abstractions` | `10.0.x` (transitive via `Microsoft.AspNetCore.Components.Web`) `[ASSUMED]` | `ILogger`, `ILoggerFactory` for structured warning/debug diagnostics | Standard .NET logging abstraction; zero extra package weight |
| ES6+ JavaScript (`tentoui.js`) | Native browser | `export { ... }`, `window.*`, `IntersectionObserver`, `HTMLAudioElement` | Zero-bundler browser-native interop |

### Testing (Existing)
| Library | Version | Purpose |
|---------|---------|---------|
| `xunit` | `2.9.2` `[VERIFIED: tests/TentoUI.Tests/TentoUI.Tests.csproj:16]` | Unit & component test runner |
| `bunit` | `1.38.5` `[VERIFIED: tests/TentoUI.Tests/TentoUI.Tests.csproj:13]` | Blazor component & `JSInterop` verification |
| `FluentAssertions` | `6.12.2` `[VERIFIED: tests/TentoUI.Tests/TentoUI.Tests.csproj:14]` | Assertions (pinned to 6.12.2 per `GEMINI.md`) |

**Installation:** No new NuGet or npm packages are needed for Phase 1.

## Architecture Patterns

### System Architecture Diagram

```text
  Blazor Component / Layout
  (Modal, Tour, AudioPlayer, Voiceform, CommandPalette,
   TableOfContents, TentoConfigProvider, Text, Paragraph)
           │
           ▼
    TentoJsModule (src/TentoUI/Extensibility/TentoJsModule.cs)
           │
           ├─► [1] Try direct IJSRuntime.InvokeAsync("tentoX.fn", ...)
           │         ├─► Succeeds if <script> loaded OR bUnit SetupVoid("tentoX.fn")
           │         └─► Throws JSException (symbol not on window)
           │                   │
           │                   ▼
           └─► [2] Lazy-import IJSObjectReference("./_content/TentoUI/tentoui.js")
                     └─► Invoke on _module.InvokeAsync("tentoX.fn", ...)
                               │
                               ▼
                    src/TentoUI/wwwroot/tentoui.js
                     ├─► ES Module exports: export { tentoModal, tentoTour, ... }
                     └─► Classic bindings:  window.tentoModal = tentoModal; ...
```

### Pattern 1: Dual-Path `TentoJsModule` Helper
**What:** A shared `public sealed class TentoJsModule : IAsyncDisposable` in `src/TentoUI/Extensibility/TentoJsModule.cs` initialized with `(IJSRuntime jsRuntime, string modulePath = "./_content/TentoUI/tentoui.js", ILogger? logger = null)`.
**When to use:** Every component in `TentoUI` and `TentoUI.Docs` that calls `tentoui.js`.
**Behavior:**
1. If `_module` is not yet loaded, first try `_jsRuntime.InvokeAsync<TValue>(identifier, args)` (handles classic `<script>` consumers and bUnit `JSInterop.SetupVoid("tentoModal.open", ...)` tests).
2. On `JSException` (missing global), lazily load `_module ??= await _jsRuntime.InvokeAsync<IJSObjectReference>("import", _modulePath)` and invoke `_module.InvokeAsync<TValue>(identifier, args)`.
3. Once `_module` is loaded, all subsequent calls go directly through `_module`.
4. Expected teardown/SSR exceptions (`JSDisconnectedException`, `TaskCanceledException`, `OperationCanceledException`, `ObjectDisposedException`, `InvalidOperationException`) are caught cleanly (logged at `LogDebug` if logger present). Unexpected `JSException` or `Exception` on `_module` invocation is logged at `LogWarning`.
5. `DisposeAsync()` disposes `_module` inside a `try/catch` for `JSDisconnectedException`, `TaskCanceledException`, `OperationCanceledException`, and `ObjectDisposedException`.

### Pattern 2: Per-Instance JS Handle (`IJSObjectReference`)
**What:** Stateful JS features (`tentoTour`, `tentoCommandPalette`, `tentoToc`) return a per-instance JS object `{ updateSelector, dispose }` or `{ scan, scrollTo, cleanup }` instead of mutating module-level singletons.
**When to use:** Any component that can mount multiple instances simultaneously or across rapid navigation (`Tour`, `MainLayout` command palette, `TableOfContents`).
**Example (Tour):**
- `Tour.razor` holds `private IJSObjectReference? _trackerHandle;`.
- `tentoTour.startTracking(selector, dotnetHelper)` creates local closure state `{ selector, dotnetHelper, handler }` and returns `{ updateSelector(next), dispose() }`.
- `Tour.razor` disposes `_trackerHandle` in `CloseAsync()`, when `Open` becomes `false`, when `selector` becomes empty, and in `DisposeAsync()`.

### Pattern 3: Optional `ILogger` Resolution in Blazor Components (bUnit-Safe)
**What:** Resolve `ILogger` via `[Inject] private IServiceProvider? ServiceProvider { get; set; }` + `ServiceProvider?.GetService<ILoggerFactory>()?.CreateLogger<TComponent>()`.
**Why:** `[Inject] private ILogger<T>? Logger { get; set; }` throws `InvalidOperationException` in bUnit tests that do not register `AddLogging()`. Using `IServiceProvider?.GetService<ILoggerFactory>()` (matching `TentoConfigProvider.razor:19,43`) guarantees zero breaking changes for existing 307 bUnit tests while enabling full structured logging in real apps.

### Anti-Patterns to Avoid
- **Using `[Inject] ILogger<T>` directly on RCL components:** Breaks bUnit tests that don't call `Services.AddLogging()`.
- **Using `async void` for `NavigationManager.LocationChanged`:** Uncaught exceptions crash Blazor WASM; replace with `void OnLocationChanged(...)` -> `_ = HandleLocationChangedAsync(cts.Token)`.
- **Calling `JSRuntime.InvokeVoidAsync("tentoModal.open", ...)` after `import()`:** Importing an ES module returns an `IJSObjectReference` namespace; methods must be invoked on `_module`, not global `JSRuntime` (the exact bug in `Modal.razor:191-192`).
- **Top-level `export` in a `<script>` tag without `type="module"`:** Classic `<script src="_content/TentoUI/tentoui.js"></script>` throws `SyntaxError: Unexpected token 'export'` in browsers if `tentoui.js` contains ES module `export` syntax.

## Don't Hand-Roll

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| Per-component JS module caching & disposal | Per-component `_module` + `try/catch` boilerplate | `TentoJsModule` in `src/TentoUI/Extensibility/TentoJsModule.cs` | Eliminates duplicated `import()` and `DisposeAsync` error-handling logic across 9+ components |
| Custom clipboard fallback chains | Raw `navigator.clipboard.writeText` in Razor | `tentoClipboard.copy` via `TentoJsModule` | Centralizes clipboard error handling and null-guarding |
| Debouncing `LocationChanged` with raw `Timer` | `System.Threading.Timer` callbacks | `CancellationTokenSource` + `Task.Delay(120, ct)` | Naturally cancels superseded navigations and integrates with `DisposeAsync` |

## Common Pitfalls

### Pitfall 1: `SyntaxError: Unexpected token 'export'` in Classic `<script>` Tags
**What goes wrong:** Adding `export { tentoModal, ... }` to `src/TentoUI/wwwroot/tentoui.js` while `src/TentoUI.Docs/wwwroot/index.html:45` still has `<script src="_content/TentoUI/tentoui.js"></script>` (without `type="module"`) causes browsers to fail parsing `tentoui.js` with `SyntaxError: Unexpected token 'export'`.
**Why it happens:** Browsers only allow `export` syntax in `<script type="module">` or dynamic `import()`.
**How to avoid:** Update `src/TentoUI.Docs/wwwroot/index.html:45` and `src/TentoUI.Docs/Pages/Overview/Installation.razor:259` to `<script type="module" src="_content/TentoUI/tentoui.js"></script>` (or rely on `TentoJsModule` automatic `import()`). Document in `Installation.razor` that `type="module"` is required if including the script tag manually, and that no `<script>` tag is needed for standard usage.
**Warning signs:** `console.error: Uncaught SyntaxError: Unexpected token 'export'` on page load.

### Pitfall 2: Breaking `AuditRemediationTests.Modal_FocusTrap_InvokesDirectJSInterop`
**What goes wrong:** Switching `Modal.razor` to unconditionally call `import("./_content/TentoUI/tentoui.js")` first causes `JSInterop.SetupVoid("tentoModal.open", _ => true)` in `tests/TentoUI.Tests/Components/AuditRemediationTests.cs:244-257` to record 0 invocations.
**Why it happens:** bUnit's `SetupVoid("tentoModal.open", ...)` intercepts calls on root `IJSRuntime`, not on a mocked `IJSObjectReference` returned by `"import"`.
**How to avoid:** `TentoJsModule` tries direct `IJSRuntime.InvokeAsync` first and falls back to `import()` + `_module.InvokeAsync` only when `JSException` is thrown.
**Warning signs:** `Expected plannedOpen.Invocations to have 1 item(s), but found 0`.

### Pitfall 3: `DotNetObjectReference` Disposed Before In-Flight JS Callback Fires
**What goes wrong:** `TableOfContents`, `Tour`, `AudioPlayer`, or `MainLayout` disposes `_dotNetRef` while a JS timer, `IntersectionObserver`, `timeupdate`, or `keydown` callback is still queued.
**Why it happens:** JS cleanup wasn't called or `tentoAudio` / `tentoToc` didn't guard `invokeMethodAsync`.
**How to avoid:** Always dispose the JS handle (`_trackerHandle`, `_commandPaletteHandle`, `_tocHandle`, `tentoAudio.dispose`) *before* calling `_dotNetRef.Dispose()`, and wrap JS `dotNetHelper.invokeMethodAsync(...)` in `.catch(() => {})` for async event callbacks.

### Pitfall 4: `Modal.DisposeAsync` Calling `ReleaseFocusTrapAsync` When Never Opened
**What goes wrong:** `Modal.razor:249` unconditionally calls `ReleaseFocusTrapAsync()` even when `Visible` was never `true`.
**How to avoid:** Track `_focusTrapActive` (set `true` on `InitializeFocusTrapAsync`, `false` on `ReleaseFocusTrapAsync`) and guard `ReleaseFocusTrapAsync()` with `if (!_focusTrapActive) return;`.

## Code Examples

### `TentoJsModule` Skeleton
```csharp
// src/TentoUI/Extensibility/TentoJsModule.cs
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;

namespace TentoUI.Extensibility;

public sealed class TentoJsModule : IAsyncDisposable
{
    public const string DefaultModulePath = "./_content/TentoUI/tentoui.js";

    private readonly IJSRuntime _jsRuntime;
    private readonly string _modulePath;
    private readonly ILogger? _logger;
    private IJSObjectReference? _module;

    public TentoJsModule(IJSRuntime jsRuntime, string modulePath = DefaultModulePath, ILogger? logger = null)
    {
        _jsRuntime = jsRuntime ?? throw new ArgumentNullException(nameof(jsRuntime));
        _modulePath = modulePath;
        _logger = logger;
    }

    public async ValueTask InvokeVoidAsync(string identifier, params object?[] args)
    {
        await InvokeAsync<object?>(identifier, isVoid: true, args);
    }

    public async ValueTask<TValue?> InvokeAsync<TValue>(string identifier, params object?[] args)
    {
        return await InvokeAsync<TValue>(identifier, isVoid: false, args);
    }

    private async ValueTask<TValue?> InvokeAsync<TValue>(string identifier, bool isVoid, object?[] args)
    {
        try
        {
            if (_module is null)
            {
                try
                {
                    if (isVoid)
                    {
                        await _jsRuntime.InvokeVoidAsync(identifier, args);
                        return default;
                    }
                    return await _jsRuntime.InvokeAsync<TValue>(identifier, args);
                }
                catch (JSException)
                {
                    _module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", _modulePath);
                }
            }

            if (isVoid)
            {
                await _module.InvokeVoidAsync(identifier, args);
                return default;
            }
            return await _module.InvokeAsync<TValue>(identifier, args);
        }
        catch (Exception ex) when (IsExpectedTeardownException(ex))
        {
            _logger?.LogDebug(ex, "Ignored expected JS interop teardown exception for {Identifier}", identifier);
            return default;
        }
        catch (JSException ex)
        {
            _logger?.LogWarning(ex, "JS interop call {Identifier} failed", identifier);
            return default;
        }
    }

    public static bool IsExpectedTeardownException(Exception ex) =>
        ex is JSDisconnectedException
            or TaskCanceledException
            or OperationCanceledException
            or ObjectDisposedException
            or InvalidOperationException;

    public async ValueTask DisposeAsync()
    {
        if (_module is null) return;
        try
        {
            await _module.DisposeAsync();
        }
        catch (Exception ex) when (IsExpectedTeardownException(ex))
        {
            _logger?.LogDebug(ex, "Ignored expected JS module disposal exception");
        }
        finally
        {
            _module = null;
        }
    }
}
```

### Throttled `tentoAudio.init` (`tentoui.js`)
```javascript
const onTimeUpdate = () => {
  const now = typeof performance !== 'undefined' ? performance.now() : Date.now();
  const currentTime = audioEl.currentTime;
  const currentSecond = Math.floor(currentTime);
  if (now - lastUpdateMs < 250 && currentSecond === lastSecond) {
    return;
  }
  lastUpdateMs = now;
  lastSecond = currentSecond;
  Promise.resolve(dotnetHelper.invokeMethodAsync('OnJsTimeUpdate', currentTime)).catch(() => {});
};
```

## Environment Availability

| Dependency | Required By | Available | Version | Fallback |
|------------|------------|-----------|---------|----------|
| .NET SDK | Building & running `dotnet test` | ✓ | `11.0.100` (targets `net10.0`) | — |
| Node.js | Tailwind CSS v4 docs build | ✓ | `v26.13.0` | — |
| npm | Docs CSS script (`npm run css:build`) | ✓ | `10.8.2` | — |

## Validation Architecture

### Test Framework
| Property | Value |
|----------|-------|
| Framework | xUnit `2.9.2` + bUnit `1.38.5` + FluentAssertions `6.12.2` `[VERIFIED: tests/TentoUI.Tests/TentoUI.Tests.csproj:13-16]` |
| Config file | `tests/TentoUI.Tests/TentoUI.Tests.csproj` |
| Quick run command | `dotnet test --no-restore --filter "FullyQualifiedName~AuditRemediationTests"` |
| Full suite command | `dotnet test --no-restore --verbosity minimal` (baseline: 307 passed, 0 failed) |

### Phase Requirements → Test Map
| Req ID | Behavior | Test Type | Automated Command | File Exists? |
|--------|----------|-----------|-------------------|-------------|
| JSINT-01 | `tentoui.js` exports ES module symbols + `window.*` | unit (JS syntax/export check) + manual/E2E (Phase 4) | `node --input-type=module -e "import * as m from './src/TentoUI/wwwroot/tentoui.js'; ..."` | ❌ Wave 0 / plan task |
| JSINT-02 | `TentoJsModule` lazy import fallback & `DisposeAsync` exception handling | unit (bUnit `JSInterop`) | `dotnet test --no-restore --filter "FullyQualifiedName~JsInteropHardeningTests"` | ❌ Wave 0 |
| JSINT-03 | `Modal` skips `ReleaseFocusTrapAsync` if never opened; falls back to module import | unit (bUnit `JSInterop`) | `dotnet test --no-restore --filter "FullyQualifiedName~Modal"` | ✅ (`AuditRemediationTests.cs`, extend in `JsInteropHardeningTests`) |
| JSINT-04 | Multiple `<Tour>` instances use isolated JS tracker handles | unit (bUnit `JSInterop`) | `dotnet test --no-restore --filter "FullyQualifiedName~JsInteropHardeningTests"` | ❌ Wave 0 |
| JSINT-05 | `MainLayout` disposes `tentoCommandPalette` handle in `DisposeAsync` | unit (bUnit `JSInterop`) | `dotnet test --no-restore --filter "FullyQualifiedName~JsInteropHardeningTests"` | ❌ Wave 0 |
| JSINT-06 | `TableOfContents` cancels pending location scan & disposes `tentoToc` handle | unit (bUnit `JSInterop`) | `dotnet test --no-restore --filter "FullyQualifiedName~JsInteropHardeningTests"` | ❌ Wave 0 |
| JSINT-07 | `tentoAudio.init` throttles `timeupdate` callbacks | unit (Node/JS harness or manual browser) | `node -e "..."` (mock `audioEl` + `dotnetHelper`) | ❌ Wave 0 |
| JSINT-08 | `IMessageService`, `INotificationService`, `FileDropzone`, `Text`, `Paragraph`, `TentoConfigProvider` handle specific exceptions cleanly | unit (xUnit / bUnit) | `dotnet test --no-restore --filter "FullyQualifiedName~JsInteropHardeningTests"` | ❌ Wave 0 |

### Sampling Rate
- **Per task commit:** `dotnet test --no-restore --verbosity minimal` (runs all 307+ tests in ~2s)
- **Phase gate:** Full `dotnet test --no-restore --verbosity minimal` green + Node ES module import/throttle smoke check + `dotnet build src/TentoUI.Docs/TentoUI.Docs.csproj`

### Wave 0 Gaps
- [ ] `tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs` — covers `TentoJsModule`, `Modal` unopened disposal, multi-`Tour` handle isolation, `MainLayout` `DisposeAsync`, `TableOfContents` navigation cancellation/cleanup, `IMessageService`/`INotificationService` timer disposal, and `Text`/`Paragraph` clipboard error handling.

## Security Domain

### Applicable ASVS Categories
| ASVS Category | Applies | Standard Control |
|---------------|---------|-----------------|
| V2 Authentication | no | — |
| V3 Session Management | no | — |
| V4 Access Control | no | — |
| V5 Input Validation | yes | Validate/guard CSS selectors in `tentoTour.getTargetRect` (`try/catch` around `document.querySelector`) and clamp numeric audio values (`Number.isFinite`, `Math.max/min`) |
| V6 Cryptography | no | — |

### Known Threat Patterns for Blazor JS Interop
| Pattern | STRIDE | Standard Mitigation |
|---------|--------|---------------------|
| Invalid CSS selector injection into `document.querySelector` | Tampering / DoS | Existing `try/catch` in `tentoTour.getTargetRect` (`tentoui.js:105-130`); document developer-only `TargetSelector` contract |
| Stale `DotNetObjectReference` invocation after circuit/component disposal | Denial of Service | Dispose JS handles before `_dotNetRef.Dispose()` and catch rejected `invokeMethodAsync` promises in JS |

## Assumptions Log

| # | Claim | Section | Risk if Wrong |
|---|-------|---------|---------------|
| A1 | `Microsoft.Extensions.Logging.Abstractions` is transitively available in `TentoUI` via `Microsoft.AspNetCore.Components.Web` `10.0.11` | Standard Stack | Low — if not, `dotnet build` will immediately report missing `ILogger` reference and it can be added or `TentoUI` can use `System.Diagnostics.Debug`/`Console` |

## Open Questions (RESOLVED)

1. **Classic `<script>` tag in `TentoUI.Docs/wwwroot/index.html:45`** (RESOLVED — planned in `01-01-PLAN.md` Task 2: `index.html:45` and `Installation.razor` are updated to `type="module"` while `tentoui.js` preserves `window.*` bindings)
   - What we know: `index.html:45` currently has `<script src="_content/TentoUI/tentoui.js"></script>` without `type="module"`.
   - Recommendation: Update `index.html:45` (and `Installation.razor:259`) to `<script type="module" src="_content/TentoUI/tentoui.js"></script>` so `tentoui.js` can use native ES module `export` syntax while still populating `window.*` for any global callers.

## Sources

### Primary (HIGH confidence)
- `src/TentoUI/wwwroot/tentoui.js` (lines 1-474) — inspected all 7 JS objects, `window.*` bindings, and singleton state
- `src/TentoUI/Components/Feedback/Modal.razor` (lines 140-255) — inspected `InitializeFocusTrapAsync`, `ReleaseFocusTrapAsync`, `DisposeAsync`
- `src/TentoUI/Components/Feedback/Tour/Tour.razor` (lines 180-322) — inspected `tentoTour` calls and `DisposeAsync`
- `src/TentoUI/Components/DataDisplay/Media/AudioPlayer.razor` (lines 320-575) & `Voiceform.razor` (lines 210-411) — inspected `tentoAudio` calls
- `src/TentoUI/Components/DataEntry/Upload/FileDropzone.razor` (lines 140-200) — inspected thumbnail `catch { }`
- `src/TentoUI/Components/Feedback/IMessageService.cs` & `INotificationService.cs` — inspected `CancellationTokenSource` `catch { }` blocks
- `src/TentoUI/Configuration/TentoConfigProvider.razor` (lines 1-69) — inspected `ServiceProvider?.GetService` and `tentoTheme.sync` `catch { }`
- `src/TentoUI/Components/General/Typography/Text.razor` (lines 90-140) & `Paragraph.razor` (lines 90-150) — inspected clipboard `catch { }`
- `src/TentoUI.Docs/Layout/MainLayout.razor` (lines 170-268) & `TableOfContents.razor` (lines 130-220) — inspected leaked handle and `async void`
- `tests/TentoUI.Tests/Components/AuditRemediationTests.cs` (lines 220-260) — inspected `Modal_FocusTrap_InvokesDirectJSInterop`

## Metadata

**Confidence breakdown:**
- Standard stack: HIGH — verified directly against `.csproj` files and running `dotnet test` (307/307 passing)
- Architecture: HIGH — every target file and line range read directly in this session
- Pitfalls: HIGH — verified bUnit `SetupVoid` contract and browser ES module `<script type="module">` behavior

**Research date:** 2026-11-25
**Valid until:** 2026-12-25 (30 days — stable .NET 10 Blazor RCL codebase)
