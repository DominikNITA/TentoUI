# Phase 1: JS Interop Hardening & Bug Remediation - Context

**Gathered:** 2026-11-25
**Status:** Ready for planning

<domain>
## Phase Boundary

Phase 1 hardens TentoUI's JavaScript interop layer (`src/TentoUI/wwwroot/tentoui.js`), standardizes component JS module loading and disposal via a shared `TentoJsModule` helper, fixes per-instance lifecycle leaks (`Modal`, `Tour`, `MainLayout` command palette, `TableOfContents` navigation/scroll-spy), throttles `AudioPlayer` `timeupdate` callbacks, and eliminates silent empty `catch` blocks and `async void` leaks across components and feedback services.

</domain>

<decisions>
## Implementation Decisions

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

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Project & Requirements
- `.planning/REQUIREMENTS.md` — `JSINT-01` through `JSINT-08` acceptance criteria
- `.planning/ROADMAP.md` — Phase 1 goal and success criteria
- `.planning/codebase/CONCERNS.md` — Detailed audit of empty `catch` blocks, `Modal.razor` ES module fallback bug, `MainLayout.razor` leaked callback, `TableOfContents.razor` `async void`, `tentoTour` global singleton state, and `tentoAudio` unthrottled `timeupdate`

### Conventions & Architecture
- `.planning/codebase/CONVENTIONS.md` — Naming, error handling, and `IAsyncDisposable` conventions
- `.planning/codebase/ARCHITECTURE.md` — Component, feedback service, and JS interop layering

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `src/TentoUI/wwwroot/tentoui.js` (474 lines): Existing JS interop layer containing `tentoModal`, `tentoClipboard`, `tentoTour`, `tentoAudio`, `tentoCommandPalette`, `tentoToc`, and `tentoTheme`. `tentoCommandPalette.registerCallback` already demonstrates the `{ dispose: () => ... }` handle pattern.
- `src/TentoUI/Extensibility/TentoComponentBase.cs`: Base component class providing `ElementId` for instance-scoped identification.

### Established Patterns
- Graceful SSR/bUnit fallback: Components wrap `IJSRuntime` calls in `try/catch` and implement `IAsyncDisposable` (`Modal.razor`, `Tour.razor`, `AudioPlayer.razor`, `Voiceform.razor`).
- Thread-safe feedback services: `IMessageService.cs` and `INotificationService.cs` use `lock (_itemLock)` around mutable collections and `CancellationTokenSource` timers.

### Integration Points
- `src/TentoUI/Components/Feedback/Modal.razor`
- `src/TentoUI/Components/Feedback/Tour/Tour.razor`
- `src/TentoUI/Components/DataDisplay/Media/AudioPlayer.razor` & `Voiceform.razor`
- `src/TentoUI/Components/DataEntry/Upload/FileDropzone.razor`
- `src/TentoUI/Components/Feedback/IMessageService.cs` & `INotificationService.cs`
- `src/TentoUI/Configuration/TentoConfigProvider.razor`
- `src/TentoUI/Components/General/Typography/Text.razor` & `Paragraph.razor`
- `src/TentoUI.Docs/Layout/MainLayout.razor` & `src/TentoUI.Docs/Components/TableOfContents.razor`

</code_context>

<specifics>
## Specific Ideas

No specific requirements — open to standard approaches

</specifics>

<deferred>
## Deferred Ideas

None — discussion stayed within phase scope

</deferred>

---

*Phase: 01-js-interop-hardening-bug-remediation*
*Context gathered: 2026-11-25*
