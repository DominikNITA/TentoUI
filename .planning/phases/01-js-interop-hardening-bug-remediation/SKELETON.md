# Walking Skeleton — TentoUI (Phase 1 JS Interop Hardening)

**Phase:** 1
**Generated:** 2026-11-25

## Capability Proven End-to-End

> A Blazor developer can render `<Modal>` without a manual `<script>` tag and have `TentoJsModule` transparently try direct `IJSRuntime` first, fall back to lazy ES-module `import("./_content/TentoUI/tentoui.js")` on `JSException`, guard `ReleaseFocusTrapAsync` with `_focusTrapActive`, and dispose cleanly without throwing on circuit teardown.

## Architectural Decisions

| Decision | Choice | Rationale |
|---|---|---|
| JS module delivery | Dual ES module (`export { ... }`) + `globalThis`/`window.*` bindings in `src/TentoUI/wwwroot/tentoui.js` | Supports zero-script-tag `import()` consumers while keeping classic `<script>` and bUnit `SetupVoid` tests working |
| C# interop wrapper | `TentoJsModule` (`src/TentoUI/Extensibility/TentoJsModule.cs`) trying direct `IJSRuntime` first, then lazy `import()` on `JSException` | Preserves existing bUnit `JSInterop.SetupVoid("tentoModal.open", ...)` tests and enables zero-config consumer apps |
| Optional diagnostics | `[Inject] private IServiceProvider? ServiceProvider { get; set; }` + `GetService<ILoggerFactory>()?.CreateLogger<T>()` | Enables structured logging in production without breaking bUnit tests that omit `Services.AddLogging()` |
| Per-instance JS handles | Closure-based `{ updateSelector, dispose }` / `{ scan, scrollTo, dispose }` / `{ dispose }` `IJSObjectReference` handles | Prevents multiple `<Tour>` or `<TableOfContents>` instances from overwriting module-level singletons |
| Teardown ordering | Dispose JS `IJSObjectReference` handle → dispose `DotNetObjectReference` → dispose `TentoJsModule` | Prevents stale `invokeMethodAsync` calls on disposed .NET references |

## Stack Touched in Phase 1

- [x] JS Interop Layer — `src/TentoUI/wwwroot/tentoui.js` (ES module exports, `window.*`, per-instance handles, throttled `tentoAudio`)
- [x] C# Extensibility — `src/TentoUI/Extensibility/TentoJsModule.cs` (shared lazy-import + safe disposal helper)
- [x] Core RCL Components — `Modal`, `Tour`, `AudioPlayer`, `Voiceform`, `CommandPalette`, `FileDropzone`, `TentoConfigProvider`, `Text`, `Paragraph`
- [x] Feedback Services — `IMessageService`, `INotificationService`
- [x] Docs Host & Components — `src/TentoUI.Docs/wwwroot/index.html`, `Installation.razor`, `MainLayout.razor`, `TableOfContents.razor`
- [x] Test Suite — `tests/TentoUI.Tests/Components/JsInteropHardeningTests.cs`, `ExceptionHardeningTests.cs`

## Out of Scope (Deferred to Later Phases)

- Real-browser Playwright E2E suite and `data-tento-ready` hydration marker (Phase 4)
- Monolithic `Table<TItem>` and `TentoMarkupRenderer` decomposition (Phase 2)
- `FileDropzone` `URL.createObjectURL` / bounded thumbnail concurrency (Phase 3)
- `TentoConfigProvider` `ThemeMode.System` / `DensityMode` / `ComponentTokens` (Phase 5)

## Subsequent Slice Plan

Each later phase builds on this hardened JS interop and error-handling baseline:

- Phase 2: Decompose `Table<TItem>` and `TentoMarkupRenderer` into pure testable C# subsystems
- Phase 3: Tighten `generate-tentoui-classes.ps1`, bound `FileDropzone` thumbnails, enforce `CS1591` & NuGet audit
- Phase 4: Lock down `tentoui.js` behaviors in Chromium via `TentoUI.E2E.Tests`
- Phase 5: Upgrade `DesignTokensParser` to `YamlDotNet` and expand CSS token architecture
- Phase 6: Ship Ant Design v5 parity sub-components (`Space.Compact`, `InputVariant`, `TentoLocale`, `Masonry`, etc.)
