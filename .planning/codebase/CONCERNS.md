---
last_mapped_commit: 3c18e3eca954113d394150878c6817cb987fa765
last_mapped_at: 2026-11-25
---
</Testing Patterns>
<Codebase Concerns>
**Analysis Date:** 2026-11-25

## Tech Debt

**Silent Exception Swallowing (Empty Catch Blocks):**
- Issue: Widespread empty `catch { }` and `catch (Exception) { }` blocks swallow JS interop, clipboard, file I/O, and timer disposal errors without logging or distinguishing expected `JSDisconnectedException`/`ObjectDisposedException` from real bugs.
- Files: `src/TentoUI/Components/Feedback/Modal.razor`, `src/TentoUI/Components/Feedback/Tour/Tour.razor`, `src/TentoUI/Components/DataEntry/Upload/FileDropzone.razor`, `src/TentoUI/Components/Feedback/IMessageService.cs`, `src/TentoUI/Components/Feedback/INotificationService.cs`, `src/TentoUI/Configuration/TentoConfigProvider.razor`, `src/TentoUI/Components/General/Typography/Text.razor`, `src/TentoUI/Components/General/Typography/Paragraph.razor`, `src/TentoUI/wwwroot/tentoui.js`
- Impact: Masks runtime JS interop failures (missing script, invalid selectors, disposed `DotNetObjectReference`) and makes client-side issues difficult to diagnose.
- Fix approach: Catch specific expected exceptions (`JSDisconnectedException`, `TaskCanceledException`, `OperationCanceledException`) and log unexpected errors or surface fallback states cleanly.

**Monolithic `TentoMarkupRenderer`:**
- Issue: `TentoMarkupRenderer` combines assembly-wide reflection scanning, a custom stack-based markup AST parser, attribute type coercion, and `RenderTreeBuilder` emission in a single 1,732-line file, with hardcoded closed-generic defaults (`Table<object>`, `Select<string, string>`, `InputNumber<double>`).
- Files: `src/TentoUI.Docs/Components/TentoMarkupRenderer.cs`
- Impact: High cognitive load and fragile maintenance when adding new generic components or Razor syntax features to live docs.
- Fix approach: Split into separate parser/AST, component registry, and Blazor renderer classes.

**Monolithic `Table` Component:**
- Issue: Sorting, filtering, pagination, row selection, row expansion, virtualization, loading overlay, and toolbar rendering are all implemented in a single 928-line `.razor` file.
- Files: `src/TentoUI/Components/DataDisplay/Table/Table.razor`
- Impact: Harder to reason about state transitions (e.g., interaction between filtering, sorting, and pagination reset) and increases risk of regressions.
- Fix approach: Extract state/query logic into a dedicated `TableState<TItem>` helper or partial class (`Table.razor.cs`).

**Suppressed Compiler Documentation Warnings:**
- Issue: `TentoUI.csproj` enables `<GenerateDocumentationFile>true</GenerateDocumentationFile>` for NuGet packaging but suppresses `CS1591` globally (`<NoWarn>$(NoWarn);CS1591</NoWarn>`).
- Files: `src/TentoUI/TentoUI.csproj`
- Impact: Public component parameters and services can ship without XML documentation, degrading IDE IntelliSense for library consumers.
- Fix approach: Gradually document public APIs and remove `CS1591` suppression, or restrict suppression to internal/docs projects.

## Known Bugs

**Broken ES Module Fallback in `Modal.razor`:**
- Symptoms: `InitializeFocusTrapAsync()` catches `JSException` and attempts to dynamically import `./_content/TentoUI/tentoui.js`, then calls `tentoModal.open` as a global.
- Files: `src/TentoUI/Components/Feedback/Modal.razor`, `src/TentoUI/wwwroot/tentoui.js`
- Trigger: Using `<Modal>` in a consuming app without including `<script src="_content/TentoUI/tentoui.js"></script>` in `index.html`/`App.razor`.
- Workaround: `tentoui.js` declares `const tentoModal = { ... }` at top level without `export` or `window.tentoModal = ...`, so `import(...)` does not attach `tentoModal` to `window` and line 192 still throws. Consumers must include the classic `<script>` tag.

**Leaked `tentoCommandPalette` Callback in `MainLayout.razor`:**
- Symptoms: `MainLayout` registers a `DotNetObjectReference` callback with `tentoCommandPalette.registerCallback` via `InvokeVoidAsync`, discarding the `{ dispose: () => ... }` handle returned by JS.
- Files: `src/TentoUI.Docs/Layout/MainLayout.razor`, `src/TentoUI/wwwroot/tentoui.js`
- Trigger: Disposing and re-mounting `MainLayout` (or hot reload), then pressing `Ctrl+K` / `Cmd+K`.
- Workaround: None; `tentoCommandPalette._activeCallbacks` retains the stale callback and attempts to invoke a disposed `DotNetObjectReference`.

**Unconditional `ReleaseFocusTrapAsync` on `Modal` Disposal:**
- Symptoms: `Modal.DisposeAsync()` calls `ReleaseFocusTrapAsync()` (`tentoModal.close`) even when the modal was never opened.
- Files: `src/TentoUI/Components/Feedback/Modal.razor`
- Trigger: Rendering a `Modal` with `Visible="false"` and navigating away.
- Workaround: `tentoModal.close` checks `activeModals.findIndex` and no-ops if not found, though it still incurs an unnecessary JS interop call on disposal.

**`async void` Navigation Handler in `TableOfContents.razor`:**
- Symptoms: `OnLocationChanged` is declared `private async void` and awaits `Task.Delay(150)` plus JS interop without top-level exception handling around the full lifecycle.
- Files: `src/TentoUI.Docs/Components/TableOfContents.razor`
- Trigger: Rapid route changes during docs navigation.
- Workaround: Inner `ScanHeadingsAsync` catches exceptions, but `async void` remains an anti-pattern if refactoring introduces throws outside the inner `try`.

## Security Considerations

**Raw `MarkupString` SVG Rendering in `Icon.razor`:**
- Risk: Renders `@((MarkupString)SvgPathContent)` directly into `<svg>`. If `LucideIcons.GetPath` or a future icon provider accepts untrusted SVG strings, XSS is possible.
- Files: `src/TentoUI/Components/General/Icons/Icon.razor`, `src/TentoUI/Components/General/Icons/LucideIcons.cs`
- Current mitigation: `LucideIcons` is a static, hardcoded dictionary of Lucide SVG path elements.
- Recommendations: Keep `LucideIcons` strictly static or sanitize/whitelist SVG elements if custom icon registration is ever added.

**Unvalidated CSS Selector Passed to `document.querySelector`:**
- Risk: `TourStep.TargetSelector` is passed directly to `document.querySelector(selector)` in `tentoTour.getTargetRect`.
- Files: `src/TentoUI/Components/Feedback/Tour/Tour.razor`, `src/TentoUI/wwwroot/tentoui.js`
- Current mitigation: `getTargetRect` wraps `document.querySelector` in `try { ... } catch (e) { return null; }`.
- Recommendations: Document that `TargetSelector` should only come from developer-defined step configurations, not user input.

## Performance Bottlenecks

**Bloated Tailwind Candidate Manifest (`tentoui.classes.txt`):**
- Problem: `scripts/generate-tentoui-classes.ps1` runs a broad regex over all `.razor` and `.cs` files in `src/TentoUI`, emitting C# identifiers, XML doc words, and JS interop strings (e.g., `services.TryAddScoped`, `DotNetObjectReference.Create(this)`) alongside actual CSS classes.
- Files: `scripts/generate-tentoui-classes.ps1`, `src/TentoUI/tailwind/tentoui.classes.txt`
- Cause: Token extraction does not distinguish Razor `class="..."` / `CssBuilder` string literals from C# code.
- Improvement path: Restrict extraction to string literals, Razor `class` attributes, and `CssBuilder` calls to shrink `tentoui.classes.txt` and speed up Tailwind v4 `@source` scanning.

**Frequent JS-to-.NET Interop During Audio Playback:**
- Problem: `tentoAudio.init` invokes `OnJsTimeUpdate` via `dotNetHelper.invokeMethodAsync` on every HTML5 `timeupdate` event (~4 times/second), triggering Blazor `StateHasChanged` re-renders.
- Files: `src/TentoUI/wwwroot/tentoui.js`, `src/TentoUI/Components/DataDisplay/Media/AudioPlayer.razor`, `src/TentoUI/Components/DataDisplay/Media/Voiceform.razor`
- Cause: Unthrottled `timeupdate` listener forwarding directly to .NET.
- Improvement path: Throttle `timeupdate` notifications in JS (e.g., only invoke when displayed second changes or every 250ms) to reduce Blazor Server/WASM interop chatter.

**Client-Side Base64 Image Encoding in `FileDropzone.razor`:**
- Problem: Selected images up to 5 MB are resized, copied into a `MemoryStream`, and base64-encoded into `data:image/png;base64,...` strings in .NET.
- Files: `src/TentoUI/Components/DataEntry/Upload/FileDropzone.razor`
- Cause: Synchronous in-memory base64 string allocation per uploaded image.
- Improvement path: Cap thumbnail generation concurrency or use JS `URL.createObjectURL` for preview URLs when possible.

## Fragile Areas

**Global Singleton JS Interop State (`tentoui.js`):**
- Files: `src/TentoUI/wwwroot/tentoui.js`, `src/TentoUI/Components/Feedback/Tour/Tour.razor`
- Why fragile: `tentoTour` stores a single `_targetSelector`, `_dotnetHelper`, and `_handler` on a global object. Multiple `<Tour>` components or overlapping mount/unmount cycles overwrite each other's state.
- Safe modification: Key tracking state by component instance ID or return a per-instance tracker handle from JS.
- Test coverage: `tentoui.js` DOM/event behavior is not executed in bUnit tests.

**Hand-Rolled YAML/Frontmatter Parser (`DesignTokensParser.cs`):**
- Files: `src/TentoUI/Configuration/DesignTokensParser.cs`
- Why fragile: Parses `Design.md` YAML frontmatter using manual line splitting and indentation checks (`indent == 0`, `indent <= 2`, `inDarkSubsection`) rather than a spec-compliant YAML parser.
- Safe modification: Add regression cases to `tests/TentoUI.Tests/Theming/DesignTokensParserTests.cs` before altering indentation/section rules.
- Test coverage: Covered by `DesignTokensParserTests.cs` for known formats, but arbitrary valid YAML (folded strings, comments inline, 4-space indents) can misparse.

**GitHub Pages Multi-Version Assembly (`deploy-docs.yml`):**
- Files: `.github/workflows/deploy-docs.yml`
- Why fragile: Rewrites `<base href="/" />` in `index.html` using `sed` and merges existing `gh-pages` content via `git archive` without running `dotnet test`.
- Safe modification: Test base-path rewriting locally before changing folder layout (`/next/`, `/latest/`, `/vX.Y/`).
- Test coverage: No automated verification of deployed multi-version routing.

## Scaling Limits

**`LucideIcons.cs` Static Dictionary Size:**
- Current capacity: 250 lines (~34 KB) of inline SVG path strings compiled into `TentoUI.dll`.
- Limit: Expanding to the full Lucide icon set (~1,500+ icons) would bloat Blazor WebAssembly download size for all consumers, even if only a few icons are used.
- Scaling path: Split icons into an optional icon pack or SVG sprite/lazy-loaded static asset if the icon catalog grows substantially.

## Dependencies at Risk

**Suppressed NuGet Vulnerability Warnings:**
- Risk: `TentoUI.Tests.csproj` sets `<NoWarn>$(NoWarn);NU1902;NU1903</NoWarn>`, silencing moderate and high-severity NuGet vulnerability warnings during test builds.
- Impact: Vulnerable transitive dependencies in test/build tooling can go unnoticed.
- Migration plan: Remove `NU1902;NU1903` suppression and run `dotnet list package --vulnerable --include-transitive` in CI.

**`FluentAssertions` 6.12.2:**
- Risk: Pinned to 6.12.2 (`tests/TentoUI.Tests/TentoUI.Tests.csproj`); upgrading to v8+ introduces a commercial license requirement for non-OSS/enterprise use.
- Impact: Future dependency updates require either staying on 6.x, reviewing licensing, or migrating assertions.
- Migration plan: Keep on 6.12.2 or migrate assertions to xUnit `Assert.*` / `Shouldly` if upgrading.

## Missing Critical Features

**No Test Gate in Docs Deployment CI:**
- Problem: `.github/workflows/deploy-docs.yml` publishes `TentoUI.Docs` to GitHub Pages on every push to `master`/`main` without running `dotnet test`. Only `.github/workflows/release-nuget.yml` runs the test suite (on version tags).
- Blocks: Catching component or `TentoMarkupRenderer` regressions on regular commits before docs are deployed.

**No Real-Browser E2E Test Suite:**
- Problem: All 307 tests use bUnit (in-memory Blazor renderer with mocked/stubbed JS interop). Real browser behavior in `src/TentoUI/wwwroot/tentoui.js` (focus trapping, `IntersectionObserver` scroll spy, `getBoundingClientRect` tour positioning, HTML5 `<audio>` events) is unverified in CI.
- Blocks: Automated regression detection for JS interop, CSS layout, and keyboard focus-trap behavior.

## Test Coverage Gaps

**JS Interop Layer (`tentoui.js`):**
- What's not tested: `tentoModal` Tab/Shift+Tab focus trap and Escape handling, `tentoTour` scroll/resize tracking, `tentoAudio` media events, `tentoCommandPalette` `Ctrl+K` shortcut, and `tentoToc` `IntersectionObserver`.
- Files: `src/TentoUI/wwwroot/tentoui.js`
- Risk: Regressions in JS interop or DOM selectors break runtime UX without failing `dotnet test`.
- Priority: High

**Docs Interactive Pages & Services:**
- What's not tested: Interactive docs pages (`src/TentoUI.Docs/Pages/Overview/DesignConverter.razor`, `src/TentoUI.Docs/Components/TableOfContents.razor`, `src/TentoUI.Docs/Layout/MainLayout.razor`) have little or no direct test coverage compared to core library components (25 test files covering 133 `.razor` components).
- Files: `src/TentoUI.Docs/Pages/Overview/DesignConverter.razor`, `src/TentoUI.Docs/Components/TableOfContents.razor`, `src/TentoUI.Docs/Layout/MainLayout.razor`
- Risk: Docs-only JS interop bugs (like the leaked `tentoCommandPalette` callback) can ship to GitHub Pages undetected.
- Priority: Medium

---

*Concerns audit: 2026-11-25*
