---
last_mapped_commit: 3c18e3eca954113d394150878c6817cb987fa765
last_mapped_at: 2026-11-25
---
</Technology Stack>
<External Integrations>
**Analysis Date:** 2026-11-25

## APIs & External Services

**Static CDN / Fonts & Demo Media:**
- Google Fonts (`https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans...&family=JetBrains+Mono...`) - Loaded via CSS `@import` in `src/TentoUI.Docs/wwwroot/css/app.css` for documentation typography
- Unsplash (`https://images.unsplash.com/...`) - Used as sample image/avatar URLs in documentation demos (`src/TentoUI.Docs/Components/TentoMarkupRenderer.cs`, `src/TentoUI.Docs/Pages/Components/AudioPlayerDoc.razor`, `src/TentoUI.Docs/Pages/Components/AvatarDoc.razor`, `src/TentoUI.Docs/Pages/Components/AvatarUploadDoc.razor`)

**Same-Origin HTTP Calls (Docs App):**
- `HttpClient` registered in `src/TentoUI.Docs/Program.cs` with `BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)`
- `src/TentoUI.Docs/Services/VersionService.cs` fetches `versions.json` (`src/TentoUI.Docs/wwwroot/versions.json`) via `HttpClient.GetFromJsonAsync<List<DocVersion>>("versions.json")` with an in-memory fallback list for offline/bUnit environments

**Browser Web APIs (via JS Interop in `src/TentoUI/wwwroot/tentoui.js`):**
- Clipboard API (`navigator.clipboard.writeText`) via `tentoClipboard` (`CopyButton`, `Paragraph`, `Text`)
- IntersectionObserver API via `tentoToc` (scroll-spy table of contents)
- Audio / Media APIs via `tentoAudio` (`AudioPlayer`, `Voiceform`)
- DOM Focus & Scroll Locking via `tentoModal`, `tentoTour`, `tentoCommandPalette`, and `tentoTheme` (`TentoConfigProvider`)

**NuGet Registry:**
- `https://api.nuget.org/v3/index.json` - Target feed for publishing `TentoUI` `.nupkg` and `.snupkg` artifacts in `.github/workflows/release-nuget.yml`

## Data Storage

**Databases:**
- None (pure UI component library and static Blazor WebAssembly documentation app)

**File Storage:**
- Local static assets only (`src/TentoUI/wwwroot/`, `src/TentoUI.Docs/wwwroot/`)

**Caching:**
- In-memory version list caching in `src/TentoUI.Docs/Services/VersionService.cs` (`IsLoadedFromManifest` flag)

## Authentication & Identity

**Auth Provider:**
- None (not applicable to UI component library or public documentation site)

## Monitoring & Observability

**Error Tracking:**
- None (default Blazor `#blazor-error-ui` banner in `src/TentoUI.Docs/wwwroot/index.html`)

**Logs:**
- Browser console / standard .NET `WebAssemblyHostBuilder` defaults

## CI/CD & Deployment

**Hosting:**
- GitHub Pages - Multi-version static Blazor WASM deployment (`/`, `/next/`, `/latest/`, `/vX.Y/`) configured in `.github/workflows/deploy-docs.yml`
- NuGet.org - Package distribution configured in `.github/workflows/release-nuget.yml`

**CI Pipeline:**
- GitHub Actions:
  - `.github/workflows/deploy-docs.yml` - Triggered on push to `master`/`main` or `workflow_dispatch`; runs `scripts/generate-tentoui-classes.ps1`, `scripts/generate-llms-txt.ps1`, `npm ci && npm run css:build` in `src/TentoUI.Docs`, `dotnet publish`, assembles versioned folders from `gh-pages`, and deploys via `actions/upload-pages-artifact@v3` and `actions/deploy-pages@v4`
  - `.github/workflows/release-nuget.yml` - Triggered on tags `v*.*.*` or `workflow_dispatch`; runs `scripts/generate-tentoui-classes.ps1`, `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj -c Release`, `dotnet pack`, and pushes to NuGet.org

## Environment Configuration

**Required env vars:**
- `NUGET_API_KEY` (GitHub Actions secret in `.github/workflows/release-nuget.yml`) - Required only for CI NuGet package publishing

**Secrets location:**
- GitHub Actions repository secrets (no local `.env` or secret files in repository)

## Webhooks & Callbacks

**Incoming:**
- None

**Outgoing:**
- None

---

*Integration audit: 2026-11-25*
