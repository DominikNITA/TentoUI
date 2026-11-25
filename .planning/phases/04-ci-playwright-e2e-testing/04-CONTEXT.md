# Phase 4: CI & Playwright E2E Testing - Context

**Gathered:** 2026-11-25
**Status:** Ready for planning

<domain>
## Phase Boundary

Phase 4 establishes real-browser Playwright E2E testing (`tests/TentoUI.E2E.Tests`) against an in-process Kestrel-hosted `TentoUI.Docs` site gated on a deterministic `data-tento-ready` hydration marker, adds direct bUnit test coverage for `TentoUI.Docs` interactive components (`DesignConverter.razor`, `TableOfContents.razor`, `MainLayout.razor`), and gates `.github/workflows/deploy-docs.yml` on `dotnet test` (bUnit + Playwright E2E) before deploying to GitHub Pages.

</domain>

<decisions>
## Implementation Decisions

### the agent's Discretion
The user opted not to discuss custom preferences and delegated all gray-area implementation choices to the agent's discretion within the locked requirements (`E2E-01` through `E2E-04`):

- **E2E Project & Static Asset Resolution (`E2E-01`):**
  - Create `tests/TentoUI.E2E.Tests/TentoUI.E2E.Tests.csproj` targeting `net10.0` using `Microsoft.Playwright.Xunit`, xUnit (`2.9.2`), and `FluentAssertions` (`6.12.2`) or xUnit `Assert.*` (respecting the `FluentAssertions` 6.12.2 pin).
  - Add `TentoUI.E2E.Tests` to `TentoUI.slnx` under `/tests/` with an `[Trait("Category", "E2E")]` trait (or equivalent) so unit/bUnit tests can still be filtered independently if needed while `dotnet test` runs the full suite.
  - Host `TentoUI.Docs` published `wwwroot` static files via an in-process Kestrel server bound to `127.0.0.1:0` with MIME type support (`.wasm`, `.dat`, `.blat`, `.json`, `.mjs`, etc.) and SPA fallback to `index.html`. Allow overriding the published `wwwroot` path via an environment variable (e.g., `TENTO_E2E_WWWROOT`) with a sensible default/on-demand publish fallback for local runs.
- **Browser Fixture, Hydration Marker & Error Policy (`E2E-01`, `E2E-02`):**
  - Share a single Kestrel host and headless Chromium browser instance across the E2E suite via `ICollectionFixture<...>` (creating fresh `IBrowserContext` / `IPage` per test) for fast, deterministic execution.
  - Emit `data-tento-ready` on the hydrated `TentoUI.Docs` shell once `MainLayout.razor` has completed first render (`OnAfterRenderAsync(firstRender: true)`) so Playwright waits deterministically on `[data-tento-ready]` instead of arbitrary timeouts.
  - Attach `page.Console` and `page.PageError` listeners per test page and assert zero `console.error` and zero `pageerror` events across all E2E scenarios (`Modal` focus trap + Escape, `Tour` spotlight positioning, `CommandPalette` `Ctrl+K` shortcut, `AudioPlayer` playback events, `TableOfContents` scroll spy).
- **`TentoUI.Docs` bUnit Coverage (`E2E-03`):**
  - Add direct bUnit (`BunitContext`) tests in `tests/TentoUI.Tests/` for `DesignConverter.razor`, `TableOfContents.razor`, and `MainLayout.razor`, matching existing `TentoUI.Tests` conventions (`JSInterop.Mode = JSRuntimeMode.Loose` or `SetupVoid` assertions and `Services.AddTentoUI()`).
- **CI Gate & Diagnostics (`E2E-04`):**
  - Update `.github/workflows/deploy-docs.yml` to run `dotnet test` for both `tests/TentoUI.Tests` and `tests/TentoUI.E2E.Tests` (with Playwright Chromium installed via `playwright.ps1 install chromium --with-deps`) before assembling/deploying to GitHub Pages, reusing the already-built `dotnet publish` `wwwroot` output for E2E and uploading Playwright traces/screenshots on failure if configured.

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Project & Requirements
- `.planning/REQUIREMENTS.md` — `E2E-01` through `E2E-04` acceptance criteria and `FluentAssertions` 6.12.2 constraint
- `.planning/ROADMAP.md` — Phase 4 goal and success criteria

### Conventions & Testing
- `.planning/codebase/TESTING.md` — Existing xUnit, bUnit, and `JSInterop` test patterns
- `.planning/codebase/CONVENTIONS.md` — Naming, error handling, and `IAsyncDisposable` conventions
- `.planning/codebase/STRUCTURE.md` — Solution and test project directory layout

### Integration Targets
- `.github/workflows/deploy-docs.yml` — GitHub Pages build and deployment pipeline to gate
- `TentoUI.slnx` — Solution file where `TentoUI.E2E.Tests` is registered

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `src/TentoUI/wwwroot/tentoui.js`: Hardened ES module from Phase 1 exporting `tentoModal`, `tentoTour`, `tentoCommandPalette`, `tentoAudio`, `tentoToc`, `tentoTheme`, and `tentoClipboard` with per-instance `{ dispose }` handles.
- `tests/TentoUI.Tests/TentoUI.Tests.csproj`: Already references `TentoUI.Docs.csproj` alongside `bunit` `2.15.2`, `xunit` `2.9.2`, and `FluentAssertions` `6.12.2`.

### Established Patterns
- bUnit tests extend `BunitContext`, register `Services.AddTentoUI()`, and configure `JSInterop.Mode = JSRuntimeMode.Loose` or `JSInterop.SetupVoid(...)` for targeted JS interop assertions.
- `TentoUI.Docs` builds Tailwind v4 CSS via `scripts/generate-tentoui-classes.ps1` + `npm run css:build` and publishes static Blazor WASM assets via `dotnet publish src/TentoUI.Docs/TentoUI.Docs.csproj -c Release -o output/wwwroot`.

### Integration Points
- `src/TentoUI.Docs/Layout/MainLayout.razor`
- `src/TentoUI.Docs/Components/TableOfContents.razor`
- `src/TentoUI.Docs/Pages/Overview/DesignConverter.razor`
- `src/TentoUI.Docs/wwwroot/index.html`
- `.github/workflows/deploy-docs.yml`
- `TentoUI.slnx`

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

*Phase: 04-ci-playwright-e2e-testing*
*Context gathered: 2026-11-25*
