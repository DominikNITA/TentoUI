# Phase 1: JS Interop Hardening & Bug Remediation - Pattern Map

**Mapped:** 2026-11-25
**Files analyzed:** 17
**Analogs found:** 17 / 17

## File Classification

| New/Modified File | Role | Data Flow | Closest Analog | Match Quality |
|-------------------|------|-----------|----------------|---------------|
| `src/TentoUI/Extensibility/TentoJsModule.cs` | utility | request-response | `src/TentoUI/Extensibility/CssBuilder.cs` + `src/TentoUI/Components/Feedback/Modal.razor` | role-match |
| `tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs` | test | unit / bUnit | `tests/TentoUI.Tests/Components/AuditRemediationTests.cs` | exact |
| `src/TentoUI/wwwroot/tentoui.js` | utility (JS interop) | event-driven | `src/TentoUI/wwwroot/tentoui.js` (`tentoCommandPalette`, lines 260-303) | exact |
| `src/TentoUI/Components/Feedback/Modal.razor` | component | event-driven / JS interop | `src/TentoUI/Components/Feedback/Modal.razor` (self + `TentoJsModule`) | exact |
| `src/TentoUI/Components/Feedback/Tour/Tour.razor` | component | event-driven / JS interop | `src/TentoUI/Components/Feedback/Modal.razor` + `tentoCommandPalette` handle | exact |
| `src/TentoUI/Components/DataDisplay/Media/AudioPlayer.razor` | component | event-driven / JS interop | `src/TentoUI/Components/DataDisplay/Media/Voiceform.razor` | exact |
| `src/TentoUI/Components/DataDisplay/Media/Voiceform.razor` | component | event-driven / JS interop | `src/TentoUI/Components/DataDisplay/Media/AudioPlayer.razor` | exact |
| `src/TentoUI/Components/Navigation/CommandPalette/CommandPalette.razor` | component | event-driven / JS interop | `src/TentoUI/Components/Feedback/Modal.razor` (`TentoJsModule`) | role-match |
| `src/TentoUI/Components/DataEntry/Upload/FileDropzone.razor` | component | file-I/O | `src/TentoUI/Configuration/TentoConfigProvider.razor` (bUnit-safe `IServiceProvider` logger) | role-match |
| `src/TentoUI/Components/Feedback/IMessageService.cs` | service | event-driven / timer | `src/TentoUI/Components/Feedback/INotificationService.cs` | exact |
| `src/TentoUI/Components/Feedback/INotificationService.cs` | service | event-driven / timer | `src/TentoUI/Components/Feedback/IMessageService.cs` | exact |
| `src/TentoUI/Configuration/TentoConfigProvider.razor` | provider | request-response / JS interop | `src/TentoUI/Configuration/TentoConfigProvider.razor` (lines 19, 43) | exact |
| `src/TentoUI/Components/General/Typography/Text.razor` | component | request-response / JS interop | `src/TentoUI/Components/General/Typography/Paragraph.razor` | exact |
| `src/TentoUI/Components/General/Typography/Paragraph.razor` | component | request-response / JS interop | `src/TentoUI/Components/General/Typography/Text.razor` | exact |
| `src/TentoUI.Docs/Layout/MainLayout.razor` | component (layout) | event-driven / JS interop | `src/TentoUI.Docs/Components/TableOfContents.razor` (`IAsyncDisposable`) | exact |
| `src/TentoUI.Docs/Components/TableOfContents.razor` | component | event-driven / JS interop | `src/TentoUI.Docs/Components/TableOfContents.razor` (self + `CancellationTokenSource`) | exact |
| `src/TentoUI.Docs/wwwroot/index.html` & `src/TentoUI.Docs/Pages/Overview/Installation.razor` | config / docs | static | `src/TentoUI.Docs/wwwroot/index.html` (line 45) | exact |

## Pattern Assignments

### `src/TentoUI/Extensibility/TentoJsModule.cs` (utility, request-response)

**Analogs:**
- File-scoped namespace and `TentoUI.Extensibility` utility convention: `src/TentoUI/Extensibility/CssBuilder.cs` (lines 1-40)
- Direct-first + lazy ES module import fallback: `src/TentoUI/Components/Feedback/Modal.razor` (lines 181-197, 247-254)

**Namespace & class convention** (`src/TentoUI/Extensibility/CssBuilder.cs`, lines 1-5):
```csharp
namespace TentoUI.Extensibility;

public class CssBuilder
{
    private readonly System.Text.StringBuilder _sb = new();
```

**Existing lazy-import fallback being standardized** (`src/TentoUI/Components/Feedback/Modal.razor`, lines 181-197):
```csharp
    private async Task InitializeFocusTrapAsync()
    {
        try
        {
            await JSRuntime.InvokeVoidAsync("tentoModal.open", _modalContainerRef);
        }
        catch (JSException)
        {
            try
            {
                _module ??= await JSRuntime.InvokeAsync<IJSObjectReference>("import", "./_content/TentoUI/tentoui.js");
                await JSRuntime.InvokeVoidAsync("tentoModal.open", _modalContainerRef);
            }
            catch (Exception) { /* Graceful SSR / test fallback */ }
        }
        catch (Exception) { /* Graceful SSR / test fallback */ }
    }
```
Note: `TentoJsModule` fixes the bug at line 192 by invoking on `_module` (`await _module.InvokeVoidAsync(identifier, args)`) rather than `JSRuntime`, and catches only `JSDisconnectedException`, `TaskCanceledException`, `OperationCanceledException`, `ObjectDisposedException`, `InvalidOperationException` (teardown) and `JSException` (logged at `LogWarning`).

---

### `tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs` (test, unit / bUnit)

**Analog:** `tests/TentoUI.Tests/Components/AuditRemediationTests.cs`

**bUnit `JSInterop` verification pattern** (`tests/TentoUI.Tests/Components/AuditRemediationTests.cs`, lines 241-258):
```csharp
    [Fact]
    public void Modal_FocusTrap_InvokesDirectJSInterop()
    {
        var plannedOpen = JSInterop.SetupVoid("tentoModal.open", _ => true);
        var plannedClose = JSInterop.SetupVoid("tentoModal.close", _ => true);

        var cut = RenderComponent<Modal>(p => p
            .Add(x => x.Visible, true)
            .Add(x => x.Title, "Accessible Modal")
            .AddChildContent("<p>Modal content</p>"));

        // Open should be invoked directly on JSRuntime
        plannedOpen.Invocations.Should().HaveCount(1);

        // Hide modal
        cut.SetParametersAndRender(p => p.Add(x => x.Visible, false));
        plannedClose.Invocations.Should().HaveCount(1);
    }
```
Note: Global usings (`Xunit`, `Bunit`, `FluentAssertions`, `TentoUI`, `TentoUI.Configuration`, `TentoUI.Extensibility`) are already provided by `tests/TentoUI.Tests/Usings.cs`. Inherit `TestContext` (bUnit). Keep `FluentAssertions` `6.12.2` APIs.

---

### `src/TentoUI/wwwroot/tentoui.js` (utility JS interop, event-driven)

**Analog:** `tentoCommandPalette.registerCallback` in `src/TentoUI/wwwroot/tentoui.js` (lines 283-292) and export block (lines 457-474).

**Per-instance disposable handle pattern** (`src/TentoUI/wwwroot/tentoui.js`, lines 283-292):
```javascript
  registerCallback(dotNetHelper, methodName) {
    this.initShortcut();
    const cb = () => {
      dotNetHelper.invokeMethodAsync(methodName);
    };
    this._activeCallbacks.add(cb);
    return {
      dispose: () => this._activeCallbacks.delete(cb)
    };
  },
```
Copy this closure-based handle pattern for:
- `tentoTour.startTracking(selector, dotNetHelper)` -> returns `{ updateSelector(nextSelector), dispose() }`
- `tentoToc.create(dotNetHelper)` (or `tentoToc.scan(dotNetHelper)` returning `{ scan(), scrollTo(id), dispose() }`) while preserving backward-compatible `tentoToc.scan` / `scrollTo` / `cleanup` if needed.

**Dual `window.*` + ES module export pattern** (`src/TentoUI/wwwroot/tentoui.js`, lines 457-474):
```javascript
// Expose to window for standard script tag usage
if (typeof window !== 'undefined') {
  window.tentoTheme = tentoTheme;
  window.tentoModal = tentoModal;
  window.tentoClipboard = tentoClipboard;
  window.tentoTour = tentoTour;
  window.tentoAudio = tentoAudio;
  window.tentoCommandPalette = tentoCommandPalette;
  window.tentoToc = tentoToc;

  // Auto-register capture-phase prevention for Ctrl+K
  tentoCommandPalette.initShortcut();
}

// Export for module bundlers / CommonJS if supported
if (typeof module !== 'undefined' && module.exports) {
  module.exports = { tentoTheme, tentoModal, tentoClipboard, tentoTour, tentoAudio, tentoCommandPalette, tentoToc };
}
```
Add native ES module `export { tentoTheme, tentoModal, tentoClipboard, tentoTour, tentoAudio, tentoCommandPalette, tentoToc };` at the bottom alongside `globalThis`/`window` assignment (replacing or guarding CommonJS `module.exports` so ES module parsing succeeds cleanly in browsers and Node).

---

### `src/TentoUI/Components/Feedback/Modal.razor` (component, event-driven / JS interop)

**Analog:** Self (`src/TentoUI/Components/Feedback/Modal.razor`, lines 163-206, 247-254) migrated to `TentoJsModule`.

**Lifecycle & focus-trap guard pattern** (`src/TentoUI/Components/Feedback/Modal.razor`, lines 163-179):
```csharp
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (Visible && !_prevVisible)
        {
            _prevVisible = true;
            await InitializeFocusTrapAsync();
        }
        else if (!Visible && _prevVisible)
        {
            _prevVisible = false;
            await ReleaseFocusTrapAsync();
            if (AfterClose.HasDelegate)
            {
                await AfterClose.InvokeAsync();
            }
        }
    }
```
Add `private bool _focusTrapActive;` set `true` in `InitializeFocusTrapAsync()` and guarded with `if (!_focusTrapActive) return;` in `ReleaseFocusTrapAsync()` so `DisposeAsync()` does not call `tentoModal.close` when the modal was never opened. Replace `_module` + empty `catch { }` blocks with `TentoJsModule`.

---

### `src/TentoUI/Components/Feedback/Tour/Tour.razor` (component, event-driven / JS interop)

**Analog:** `src/TentoUI/Components/Feedback/Modal.razor` (for `TentoJsModule` + `IAsyncDisposable`) and `src/TentoUI.Docs/Layout/MainLayout.razor` (for `DotNetObjectReference` + `IJSObjectReference` handle disposal).

**Current state & disposal** (`src/TentoUI/Components/Feedback/Tour/Tour.razor`, lines 203-215, 313-321):
```csharp
                if (!string.IsNullOrEmpty(selector))
                {
                    _dotNetRef ??= DotNetObjectReference.Create(this);
                    try
                    {
                        _targetRect = await JSRuntime.InvokeAsync<TourTargetRect?>("tentoTour.getTargetRect", selector);
                        await JSRuntime.InvokeVoidAsync("tentoTour.startTracking", selector, _dotNetRef);
                        StateHasChanged();
                    }
                    catch
                    {
                        _targetRect = null;
                    }
                }
```
```csharp
    public async ValueTask DisposeAsync()
    {
        try
        {
            await JSRuntime.InvokeVoidAsync("tentoTour.stopTracking");
        }
        catch { }
        _dotNetRef?.Dispose();
    }
```
Replace global `tentoTour.stopTracking` with `private IJSObjectReference? _trackerHandle;`: invoke `tentoTour.startTracking` via `TentoJsModule.InvokeAsync<IJSObjectReference>(...)`, update selector via `_trackerHandle.InvokeVoidAsync("updateSelector", selector)` when already active, and dispose `_trackerHandle` (`await _trackerHandle.InvokeVoidAsync("dispose")` + `_trackerHandle.DisposeAsync()`) before `_dotNetRef?.Dispose()`.

---

### `src/TentoUI/Components/DataDisplay/Media/AudioPlayer.razor` & `Voiceform.razor` (component, event-driven / JS interop)

**Analog:** Each other (`AudioPlayer.razor` lines 407-442, 555-570; `Voiceform.razor` lines 391-406).

**JS interop & `DisposeAsync` pattern** (`src/TentoUI/Components/DataDisplay/Media/AudioPlayer.razor`, lines 555-570):
```csharp
    public async ValueTask DisposeAsync()
    {
        if (_dotNetRef != null)
        {
            try
            {
                await JSRuntime.InvokeVoidAsync("tentoAudio.dispose", _audioRef);
            }
            catch
            {
                // Dispose fallback
            }
            _dotNetRef.Dispose();
            _dotNetRef = null;
        }
    }
```
Migrate all `tentoAudio.*` calls in both `AudioPlayer.razor` and `Voiceform.razor` to `TentoJsModule`, disposing `TentoJsModule` in `DisposeAsync()` after `tentoAudio.dispose` and before `_dotNetRef.Dispose()`.

---

### `src/TentoUI/Components/Navigation/CommandPalette/CommandPalette.razor` (component, event-driven / JS interop)

**Analog:** `src/TentoUI/Components/Feedback/Modal.razor` (`TentoJsModule`).

**Current JS interop call** (`src/TentoUI/Components/Navigation/CommandPalette/CommandPalette.razor`, line 197):
```csharp
await JSRuntime.InvokeVoidAsync("tentoCommandPalette.focusInput", ".tento-command-palette-input");
```
Migrate to `TentoJsModule` so `CommandPalette` works without a manual `<script>` tag.

---

### `src/TentoUI/Components/DataEntry/Upload/FileDropzone.razor` (component, file-I/O)

**Analog:** `src/TentoUI/Configuration/TentoConfigProvider.razor` (lines 19, 43) for optional `ILogger` resolution.

**Thumbnail generation catch block** (`src/TentoUI/Components/DataEntry/Upload/FileDropzone.razor`, lines 169-180):
```csharp
            // Generate thumbnail for images
            if (IsImageFile(file.Name) && file.Size <= 5 * 1024 * 1024)
            {
                try
                {
                    var resized = await file.RequestImageFileAsync("image/png", 120, 120);
                    using var stream = resized.OpenReadStream(5 * 1024 * 1024);
                    using var ms = new MemoryStream();
                    await stream.CopyToAsync(ms);
                    thumbUrl = $"data:image/png;base64,{Convert.ToBase64String(ms.ToArray())}";
                }
                catch { }
            }
```
Replace `catch { }` with specific catches (`IOException`, `InvalidOperationException`, `OperationCanceledException`, `JSException`) and optional `ILogger` warning/debug logging via `ServiceProvider?.GetService<ILoggerFactory>()?.CreateLogger<FileDropzone>()`.

---

### `src/TentoUI/Components/Feedback/IMessageService.cs` & `INotificationService.cs` (service, event-driven / timer)

**Analog:** Each other (`IMessageService.cs` lines 74-118; `INotificationService.cs` lines 92-112).

**Timer cancellation pattern** (`src/TentoUI/Components/Feedback/IMessageService.cs`, lines 82-88):
```csharp
            try
            {
                _cts?.Cancel();
                _cts?.Dispose();
            }
            catch { }
```
Replace `catch { }` in `MessageItem.Close()`, `MessageItem.Update()`, and `NotificationItem.Close()` with `catch (ObjectDisposedException)` (since `_cts` is already guarded by `lock (_itemLock)` / `lock (_lock)`).

---

### `src/TentoUI/Configuration/TentoConfigProvider.razor` (provider, request-response / JS interop)

**Analog:** Self (`src/TentoUI/Configuration/TentoConfigProvider.razor`, lines 19, 41-57).

**Optional service resolution & theme sync** (`src/TentoUI/Configuration/TentoConfigProvider.razor`, lines 19, 41-57):
```csharp
    [Inject] private IServiceProvider? ServiceProvider { get; set; }
```
```csharp
    protected override void OnInitialized()
    {
        _injectedTheme = ServiceProvider?.GetService<TentoTheme>();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (SyncBodyTheme && _lastSyncedDark != EffectiveDarkMode)
        {
            _lastSyncedDark = EffectiveDarkMode;
            try
            {
                await JSRuntime.InvokeVoidAsync("tentoTheme.sync", EffectiveDarkMode);
            }
            catch { }
        }
    }
```
Use `TentoJsModule` (with optional `ILogger` from `ServiceProvider?.GetService<ILoggerFactory>()?.CreateLogger<TentoConfigProvider>()`) and implement `IAsyncDisposable`.

---

### `src/TentoUI/Components/General/Typography/Text.razor` & `Paragraph.razor` (component, request-response / JS interop)

**Analog:** Each other (`Text.razor` lines 105-119).

**Clipboard copy pattern** (`src/TentoUI/Components/General/Typography/Text.razor`, lines 105-119):
```csharp
    private async Task HandleCopyAsync()
    {
        var text = CopyText ?? EditText ?? string.Empty;
        try
        {
            await JSRuntime.InvokeVoidAsync("navigator.clipboard.writeText", text);
        }
        catch { }

        _copied = true;
        if (OnCopy.HasDelegate)
        {
            await OnCopy.InvokeAsync(text);
        }
    }
```
Use `tentoClipboard.copy` via `TentoJsModule` (or specific `JSException`/`InvalidOperationException`/`JSDisconnectedException`/`OperationCanceledException` handling with optional `ILogger`), and only set `_copied = true` when copy succeeds (or handle fallback explicitly).

---

### `src/TentoUI.Docs/Layout/MainLayout.razor` (component layout, event-driven / JS interop)

**Analog:** `src/TentoUI.Docs/Components/TableOfContents.razor` (lines 207-219) for `IAsyncDisposable` + `IJSObjectReference` cleanup.

**Current registration & disposal** (`src/TentoUI.Docs/Layout/MainLayout.razor`, lines 202-216, 263-267):
```csharp
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _dotNetRef = DotNetObjectReference.Create(this);
            try
            {
                await JSRuntime.InvokeVoidAsync("tentoCommandPalette.registerCallback", _dotNetRef, nameof(ToggleCommandPalette));
            }
            catch
            {
                // Ignored if JS Interop unavailable
            }
        }
    }
```
```csharp
    public void Dispose()
    {
        VersionService.OnVersionChanged -= StateHasChanged;
        _dotNetRef?.Dispose();
    }
```
Implement `IAsyncDisposable`, store `private IJSObjectReference? _commandPaletteHandle;` from `TentoJsModule.InvokeAsync<IJSObjectReference>("tentoCommandPalette.registerCallback", ...)`, and in `DisposeAsync()` call `_commandPaletteHandle.InvokeVoidAsync("dispose")` + `_commandPaletteHandle.DisposeAsync()` before `_dotNetRef?.Dispose()`. Also replace `catch { }` in `ToggleDarkModeAsync` (lines 246-261) with `tentoTheme.sync` via `TentoJsModule` or specific JS interop exception catches.

---

### `src/TentoUI.Docs/Components/TableOfContents.razor` (component, event-driven / JS interop)

**Analog:** Self (`src/TentoUI.Docs/Components/TableOfContents.razor`, lines 147-219).

**Current `async void` & `DisposeAsync`** (`src/TentoUI.Docs/Components/TableOfContents.razor`, lines 162-168, 207-219):
```csharp
    private async void OnLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        // Give Blazor WASM a short moment to render the new page component tree
        await Task.Delay(120);
        await ScanPageAsync();
        await InvokeAsync(StateHasChanged);
    }
```
```csharp
    public async ValueTask DisposeAsync()
    {
        NavigationManager.LocationChanged -= OnLocationChanged;
        if (_dotNetRef != null)
        {
            try
            {
                await JSRuntime.InvokeVoidAsync("tentoToc.cleanup");
            }
            catch {}
            _dotNetRef.Dispose();
        }
    }
```
Replace `async void OnLocationChanged` with synchronous `void OnLocationChanged(...)` that cancels/replaces `private CancellationTokenSource? _navCts;` and fires `_ = HandleLocationChangedAsync(cts.Token);` with `try { await Task.Delay(120, ct); ... } catch (OperationCanceledException) { }`. Store and dispose per-instance `tentoToc` handle via `TentoJsModule` before `_dotNetRef.Dispose()`.

---

### `src/TentoUI.Docs/wwwroot/index.html` & `src/TentoUI.Docs/Pages/Overview/Installation.razor` (config / docs, static)

**Analog:** `src/TentoUI.Docs/wwwroot/index.html` (line 45).
Update `<script src="_content/TentoUI/tentoui.js"></script>` to `<script type="module" src="_content/TentoUI/tentoui.js"></script>` and update `Installation.razor` documentation accordingly.

## Shared Patterns

### Dual-Path `TentoJsModule` Helper
**Source:** `src/TentoUI/Extensibility/TentoJsModule.cs` (synthesized from `src/TentoUI/Components/Feedback/Modal.razor` lines 181-197, 247-254 and `src/TentoUI/Extensibility/CssBuilder.cs` lines 1-40)
**Apply to:** `Modal.razor`, `Tour.razor`, `AudioPlayer.razor`, `Voiceform.razor`, `CommandPalette.razor`, `TentoConfigProvider.razor`, `Text.razor`, `Paragraph.razor`, `MainLayout.razor`, `TableOfContents.razor`
- Try direct `_jsRuntime.InvokeAsync` / `InvokeVoidAsync` first (preserves classic `<script>` and bUnit `JSInterop.SetupVoid(...)` compatibility).
- On `JSException`, lazily import `./_content/TentoUI/tentoui.js` into `_module` and invoke on `_module`.
- Catch `JSDisconnectedException`, `TaskCanceledException`, `OperationCanceledException`, `ObjectDisposedException`, `InvalidOperationException` cleanly (debug log).
- Catch `JSException` on `_module` invocation cleanly (warning log).
- Dispose `_module` in `DisposeAsync()` with the same teardown exception guard.

### bUnit-Safe Optional `ILogger` Resolution
**Source:** `src/TentoUI/Configuration/TentoConfigProvider.razor` (lines 19, 43)
**Apply to:** All RCL components (`Modal`, `Tour`, `FileDropzone`, `TentoConfigProvider`, `Text`, `Paragraph`, `AudioPlayer`, `Voiceform`)
```csharp
[Inject] private IServiceProvider? ServiceProvider { get; set; }
// In OnInitialized or helper:
var logger = ServiceProvider?.GetService<ILoggerFactory>()?.CreateLogger<TComponent>();
```
Never use `[Inject] private ILogger<T>? Logger { get; set; }` directly on RCL components, as bUnit tests without `Services.AddLogging()` will throw `InvalidOperationException`.

### Per-Instance JS Handle Disposal Ordering
**Source:** `src/TentoUI/wwwroot/tentoui.js` (lines 283-292) + `src/TentoUI/Components/DataDisplay/Media/AudioPlayer.razor` (lines 555-570)
**Apply to:** `Tour.razor`, `MainLayout.razor`, `TableOfContents.razor`, `AudioPlayer.razor`, `Voiceform.razor`
1. Dispose/invoke `dispose` on the `IJSObjectReference` handle (or `tentoAudio.dispose`) first.
2. Dispose `_dotNetRef` second.
3. Dispose `TentoJsModule` last.
4. In `tentoui.js`, guard async `dotNetHelper.invokeMethodAsync(...)` calls with `.catch(() => {})` so in-flight callbacks during teardown never surface unhandled promise rejections.

## No Analog Found

All 17 files have direct or role-matched analogs in the existing codebase.

## Metadata

**Analog search scope:** `src/TentoUI/`, `src/TentoUI.Docs/`, `tests/TentoUI.Tests/`
**Files scanned:** 16 tracked source/test files
**Pattern extraction date:** 2026-11-25
