# Phase 3: Build Pipeline, Security & Quality Gates - Research

**Researched:** 2026-11-25
**Domain:** Build tooling (PowerShell + Tailwind CSS v4), Blazor `InputFile` thumbnail resource bounding, NuGet vulnerability auditing (`AngleSharp` / `bunit`), and Roslyn XML documentation (`CS1591`)
**Confidence:** HIGH

<phase_requirements>
## Phase Requirements

| ID | Description | Research Support |
|----|-------------|------------------|
| QUAL-01 | `scripts/generate-tentoui-classes.ps1` is scoped to Razor `class` attributes and C# `CssBuilder`/class-literal strings (removing C# identifiers and XML doc noise) and verified against baseline `npm run css:build` output | Verified `scripts/generate-tentoui-classes.ps1:20-24` currently scans raw file contents emitting 9,889 tokens (including `!_columns.Contains(column))`, `!=`, `---`). Scoped extraction of Razor `class`/`*Class` attributes + C# string literals + token validation eliminates noise while preserving 100% of Tailwind v4 classes (`137,732` bytes baseline `tailwind.min.css`). |
| QUAL-02 | `FileDropzone.razor` caps concurrent thumbnail generation / memory allocation or uses `URL.createObjectURL` for image previews | Verified `FileDropzone.razor:155-206` reads up to `5 * 1024 * 1024` bytes per image into `MemoryStream` + `ms.ToArray()` base64 synchronously inside `HandleFileSelectionAsync` with no concurrency limit, no `SemaphoreSlim`, no `StateHasChanged` until the whole batch completes, and no `CancellationToken` disposal. |
| QUAL-03 | `NU1902;NU1903` vulnerability warning suppressions are removed from `TentoUI.Tests.csproj` and `dotnet list package --vulnerable --include-transitive` passes cleanly | Verified `dotnet list package --vulnerable --include-transitive` reports `AngleSharp 1.2.0` (`GHSA-pgww-w46g-26qg`, Moderate, fixed in `>= 1.5.0`) pulled transitively by `bunit 1.38.5`. `bunit.web 1.38.5` and `AngleSharp.Css 1.0.0-beta.144` accept `AngleSharp [1.0.0, 2.0.0)`, so pinning `<PackageReference Include="AngleSharp" Version="1.11.0" />` in `TentoUI.Tests.csproj` resolves the advisory without a breaking `bunit 2.x` upgrade. |
| QUAL-04 | `CS1591` suppression is removed (or restricted from public library APIs) in `TentoUI.csproj` with XML documentation added to public components, parameters, and services | Verified `dotnet build src/TentoUI/TentoUI.csproj -p:NoWarn="" --no-incremental` emits `1,070` unique `CS1591` warnings across `68` `.cs` files (`0` in `.razor` files because Razor's source generator emits `#pragma warning disable 1591`) and `0` non-`CS1591` warnings. |
</phase_requirements>

## Project Constraints (from GEMINI.md)

- **Tech stack:** .NET 10 (`net10.0`), Blazor RCL + WebAssembly, Tailwind CSS v4 (`@tailwindcss/cli` `4.3.3`) — preserve zero-hex semantic token architecture and NuGet consumer MSBuild asset sync (`TentoUI.targets`).
- **Testing:** All existing bUnit/xUnit tests (currently 373 passing in `TentoUI.Tests`) must remain green.
- **Compatibility:** Keep `FluentAssertions` at `6.12.2` (MIT/Apache) or use xUnit assertions to avoid commercial licensing issues.

## Summary

Phase 3 hardens four distinct quality and security gates in the TentoUI repository without changing external component APIs:

1. **Tailwind Class Manifest (`QUAL-01`):** `scripts/generate-tentoui-classes.ps1` currently runs a broad regex over raw `.razor` and `.cs` files, producing `9,889` lines in `src/TentoUI/tailwind/tentoui.classes.txt` filled with C# identifiers (`!_columns.Contains(column))`, `!=`, `MenuContext`, `---`) and XML doc words `[VERIFIED: src/TentoUI/tailwind/tentoui.classes.txt:1-40]`. Scoping extraction to Razor `class`/`*Class` attributes and C# string literals (with comment/XML-doc stripping and Tailwind token filtering) removes all non-CSS noise. Baseline verification must compare both `npm run css:build` (`137,732` bytes) and a standalone manifest-only Tailwind v4 compile (`@source "tentoui.classes.txt"` without `../../TentoUI/**/*.razor`) against a source-direct compile so NuGet consumers lose zero utility classes.
2. **Bounded Thumbnail Generation (`QUAL-02`):** `FileDropzone.razor:155-206` currently awaits `RequestImageFileAsync("image/png", 120, 120)` and copies up to `5 MB` per file into `MemoryStream` + `ms.ToArray()` base64 inside `HandleFileSelectionAsync` before updating `FilesChanged`. Adding items immediately to `Files` and running thumbnail generation with a `SemaphoreSlim(2, 2)`, a `512 KB` resized-output read cap, `MemoryStream.TryGetBuffer` (avoiding `ToArray()`), progressive `InvokeAsync(StateHasChanged)`, and `CancellationTokenSource` cleanup on `ClearAllFilesAsync` / `DisposeAsync` bounds both concurrency and memory while keeping bUnit compatibility.
3. **NuGet Vulnerability Gate (`QUAL-03`):** `TentoUI.Tests.csproj:9` suppresses `NU1902;NU1903` because `bunit 1.38.5` transitively resolves `AngleSharp 1.2.0`, which has advisory `GHSA-pgww-w46g-26qg` (fixed in `AngleSharp >= 1.5.0`). Adding `<PackageReference Include="AngleSharp" Version="1.11.0" />` to `TentoUI.Tests.csproj` satisfies `bunit.web 1.38.5` (`>= 1.2.0`) and `AngleSharp.Css 1.0.0-beta.144` (`[1.0.0, 2.0.0)`) and eliminates the vulnerability without upgrading `bunit` to `2.x`.
4. **XML Documentation Gate (`QUAL-04`):** Removing `CS1591` from `<NoWarn>` in `TentoUI.csproj:13` exposes `1,070` unique `CS1591` warnings across `68` `.cs` files (`0` in `.razor` files). Documenting public types, parameters, enum members, and services across those `68` `.cs` files (with `IconNames.cs` constants either documented or batch-annotated) enables clean `CS1591` enforcement across the entire public C# API surface.

**Primary recommendation:** Execute Phase 3 as four focused, independent workstreams (PS1 manifest scoping + baseline CSS diff, `FileDropzone` bounded thumbnail pipeline + bUnit tests, `AngleSharp` pin + `NU1902;NU1903` removal, and systematic `/// <summary>` documentation across the 68 `.cs` files + `CS1591` removal).

## Architectural Responsibility Map

| Capability | Primary Tier | Secondary Tier | Rationale |
|------------|-------------|----------------|-----------|
| Tailwind class manifest generation (`QUAL-01`) | Build / Tooling (`scripts/generate-tentoui-classes.ps1`) | Tailwind CLI (`src/TentoUI.Docs`) | Produces `src/TentoUI/tailwind/tentoui.classes.txt` at build/pack time for NuGet consumers via `TentoUI.targets`. |
| `FileDropzone` thumbnail resizing & bounding (`QUAL-02`) | Browser / Blazor Component (`FileDropzone.razor`) | — | `IBrowserFile.RequestImageFileAsync` delegates canvas resize to browser; component owns concurrency (`SemaphoreSlim`), memory cap, and cancellation. |
| Transitive dependency pinning (`QUAL-03`) | Test Project (`tests/TentoUI.Tests/TentoUI.Tests.csproj`) | NuGet Restore | Direct `PackageReference` in test project overrides vulnerable transitive `AngleSharp 1.2.0`. |
| Public API XML documentation (`QUAL-04`) | Library Source (`src/TentoUI/*.cs`, `TentoUI.csproj`) | — | Roslyn `GenerateDocumentationFile` emits `TentoUI.xml` and enforces `CS1591` at compile time. |

## Standard Stack

### Core
| Library / Tool | Version | Purpose | Why Standard |
|----------------|---------|---------|--------------|
| PowerShell (`pwsh` / Windows PowerShell) | `5.1+` / `7.x` | Runs `scripts/generate-tentoui-classes.ps1` | Used locally (`5.1.26100.10068`) and in CI (`ubuntu-latest` `pwsh`) `[VERIFIED: .github/workflows/deploy-docs.yml:40-42]`. |
| `@tailwindcss/cli` / `tailwindcss` | `4.3.3` | Compiles CSS and verifies `@source` class extraction | Configured in `src/TentoUI.Docs/package.json:11-12` `[VERIFIED: src/TentoUI.Docs/package.json:6-13]`. |
| `AngleSharp` | `1.11.0` | Overrides transitive `1.2.0` in `TentoUI.Tests.csproj` | Latest `1.x` release on NuGet; fixes `GHSA-pgww-w46g-26qg` (`>= 1.5.0`) within `AngleSharp.Css` `[1.0.0, 2.0.0)` range `[VERIFIED: dotnet package search AngleSharp]`. |
| Roslyn `GenerateDocumentationFile` | .NET 10 SDK | Enforces `CS1591` and emits `TentoUI.xml` | Already enabled in `src/TentoUI/TentoUI.csproj:12` `[VERIFIED: src/TentoUI/TentoUI.csproj:12-13]`. |

### Alternatives Considered
| Instead of | Could Use | Tradeoff |
|------------|-----------|----------|
| Pinning `AngleSharp 1.11.0` in `TentoUI.Tests.csproj` | Upgrading `bunit` from `1.38.5` to `2.15.2` | `bunit 2.x` has breaking API changes across `373` existing tests; pinning `AngleSharp 1.11.0` is zero-breaking-change and compatible with `bunit 1.38.5`. |
| Bounded `SemaphoreSlim` + `RequestImageFileAsync` in `FileDropzone.razor` | Custom JS `URL.createObjectURL` + `revokeObjectURL` | `URL.createObjectURL` on raw `File` objects decodes full-res multi-MB images in DOM and leaks `blob:` URLs if parent `Files` list is mutated/replaced outside `RemoveFileAsync`; `RequestImageFileAsync` already downscales to `120x120` in browser canvas and works natively with `IBrowserFile` in bUnit. |

## Package Legitimacy Audit

No new runtime packages are added to `src/TentoUI/TentoUI.csproj`. In `tests/TentoUI.Tests/TentoUI.Tests.csproj`, `AngleSharp` is promoted from a transitive dependency of `bunit 1.38.5` to an explicit `PackageReference` at `1.11.0`.

| Package | Registry | Age | Downloads | Source Repo | Verdict | Disposition |
|---------|----------|-----|-----------|-------------|---------|-------------|
| `AngleSharp` (`1.11.0`) | NuGet | 10+ yrs | Transitive dep of `bunit` (`bunit.web 1.38.5`) | `github.com/AngleSharp/AngleSharp` | [OK] | Approved (test project only) |

## Architecture Patterns

### Pattern 1: Scoped Tailwind Class Extraction (`QUAL-01`)
**What:** Replace raw-file regex scanning in `scripts/generate-tentoui-classes.ps1` with two-stage extraction: (1) strip Razor comments (`@*...*@`), C# comments (`//...`, `///...`, `/*...*/`), `using`, and `namespace` lines; (2) extract candidate strings only from Razor `class`/`*Class` attributes and C# string literals (`"..."`, `@"..."`, `$"..."` with `{...}` interpolation placeholders removed), then filter tokens to valid CSS/Tailwind class candidates.
**When to use:** Whenever `scripts/generate-tentoui-classes.ps1` runs (manual or CI in `deploy-docs.yml` / `release-nuget.yml`).
**Key details:**
- Keep script syntax compatible with both **Windows PowerShell 5.1** and **PowerShell 7+** (`pwsh`).
- Preserve `@(...)` Razor expressions inside `class="..."` (e.g., `class="@(cond ? "bg-primary-500" : "bg-slate-100")"`) — extracting C# string literals `"..."` across `.razor` and `.cs` files captures ternary/switch/array/`CssBuilder`/`ResolvedSize` classes automatically.
- Filter out non-class string literals (e.g., URLs `https://`, MIME types `image/png`, version strings `1.2.0`, multi-word capitalized sentences, SVG path data, tokens containing `=` unless inside `[...]` arbitrary selectors like `[&>svg]:w-4` or `[data-state=open]:...`).
- **Verification:** Compare CSS output of a temporary `@source "../../TentoUI/tailwind/tentoui.classes.txt"`-only build against a source-direct `@source "../../TentoUI/**/*.razor"` + `@source "../../TentoUI/**/*.cs"` build using `@tailwindcss/cli` `4.3.3`, plus verify `npm run css:build` in `src/TentoUI.Docs` produces zero dropped utility classes vs baseline (`137,732` bytes).

### Pattern 2: Bounded Asynchronous Thumbnail Generation (`QUAL-02`)
**What:** Decouple file list registration from thumbnail generation in `FileDropzone.razor`:
1. In `HandleFileSelectionAsync`, validate `MaxFiles` / `MaxFileSize`, add all `UploadFileItem` entries to `Files` immediately (so UI renders file rows right away), and invoke `FilesChanged` / `OnFileSelected`.
2. Kick off bounded background thumbnail generation using `SemaphoreSlim(2, 2)` (max 2 concurrent `RequestImageFileAsync` calls) and a component-owned `CancellationTokenSource` (`_thumbCts`).
3. Cap the resized `OpenReadStream(MaxThumbnailReadBytes)` at `512 * 1024` bytes (a `120x120` PNG is typically 5–30 KB; `512 KB` prevents unbounded memory allocation if a browser returns an unresized stream).
4. Use `ms.TryGetBuffer(out var buffer)` with `Convert.ToBase64String(buffer)` instead of `ms.ToArray()` to avoid duplicating the byte buffer.
5. Call `await InvokeAsync(StateHasChanged)` as each thumbnail completes, and cancel + dispose `_thumbCts` and `_thumbSemaphore` in `ClearAllFilesAsync` / `DisposeAsync` (`@implements IAsyncDisposable`).

### Pattern 3: NuGet Vulnerability Pinning (`QUAL-03`)
**What:** Add `<PackageReference Include="AngleSharp" Version="1.11.0" />` to `tests/TentoUI.Tests/TentoUI.Tests.csproj` and remove `<NoWarn>$(NoWarn);NU1902;NU1903</NoWarn>`.
**When to use:** Resolving transitive advisory `GHSA-pgww-w46g-26qg` (`AngleSharp < 1.5.0`) without breaking `bunit 1.38.5`.

### Pattern 4: Public API XML Documentation (`QUAL-04`)
**What:** Remove `CS1591` from `<NoWarn>$(NoWarn);CS1591</NoWarn>` in `src/TentoUI/TentoUI.csproj` and document all public types, properties, methods, and enum members across the `68` `.cs` files emitting `1,070` `CS1591` warnings.
**Key details:**
- `Razor` `.razor` files emit `0` `CS1591` warnings because the Razor compiler inserts `#pragma warning disable 1591` in generated `.razor.g.cs` files.
- High-count files to batch cleanly:
  - `IconNames.cs` (`164` warnings — static `const string` icon identifiers)
  - `TableEnums.cs` (`89`), `INotificationService.cs` (`57`), `TentoTheme.cs` (`47`), `IModalService.cs` (`46`), `IMessageService.cs` (`46`), `Table.razor.cs` (`39`), `TabsEnums.cs` (`28`), `MenuEnums.cs` (`27`), `FlexEnums.cs` (`22`), `GridEnums.cs` (`21`), `FilterBuilderEnums.cs` (`20`), `TentoInputBase.cs` (`19`), `DropdownEnums.cs` (`19`), `TagEnums.cs` (`18`), `ButtonEnums.cs` (`17`), `StepsEnums.cs` (`16`), `LayoutContext.cs` (`16`), `UploadEnums.cs` (`14`), `FormContext.cs` (`14`), plus remaining 48 `.cs` files.
- Also check `IconNames.cs`: adding `/// <summary>Lucide "..." icon identifier.</summary>` (or equivalent concise XML docs) avoids any `#pragma warning disable CS1591` exception and satisfies strict `CS1591` enforcement.

### Anti-Patterns to Avoid
- **Verifying `QUAL-01` only via `TentoUI.Docs` `npm run css:build`:** `src/TentoUI.Docs/Styles/app.tailwind.css` includes `@source "../../TentoUI/**/*.razor"` and `@source "../../TentoUI/**/*.cs"`, which masks dropped classes in `tentoui.classes.txt`! Always test a manifest-only `@source` build.
- **Unbounded `Task.WhenAll` over `selectedFiles` in `FileDropzone`:** Running 50 `RequestImageFileAsync` calls concurrently will still spike browser memory and freeze the UI thread. Always gate with `SemaphoreSlim(2, 2)`.
- **Upgrading `bunit` to `2.x` in Phase 3:** Out of scope and breaks existing test syntax; `AngleSharp 1.11.0` fixes the CVE directly.

## Don't Hand-Roll

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| Image downscaling in browser | Custom JS `<canvas>` + `FileReader` + `URL.createObjectURL` lifecycle | `IBrowserFile.RequestImageFileAsync("image/png", 120, 120)` + `SemaphoreSlim` + `512 KB` stream cap | Blazor's built-in `RequestImageFileAsync` already uses `<canvas>` in JS, works with drag-and-drop `InputFile`, and degrades cleanly in bUnit. |
| Tailwind utility validation | Hardcoded list of all Tailwind v4 utility prefixes | Scoped attribute/string-literal extraction + `@tailwindcss/cli` diff against source-direct build | Tailwind v4 has dynamic arbitrary values (`text-[11px]`, `bg-primary-500/60`, `[&>svg]:w-4`); `@tailwindcss/cli` is the authoritative validator. |

## Common Pitfalls

### Pitfall 1: Masked Dropped Classes in `TentoUI.Docs`
**What goes wrong:** `npm run css:build` in `src/TentoUI.Docs` passes even if `tentoui.classes.txt` is empty, because `app.tailwind.css:7-8` also scans `../../TentoUI/**/*.razor` and `../../TentoUI/**/*.cs`.
**How to avoid:** Run a verification step that compiles a temporary CSS input containing only `@import "tailwindcss"; @import "../../TentoUI/tailwind/tentoui.theme.css"; @source "../../TentoUI/tailwind/tentoui.classes.txt";` and diffs its generated CSS rules against a source-direct build.

### Pitfall 2: Interpolated Strings & Nested Quotes in `generate-tentoui-classes.ps1`
**What goes wrong:** C# interpolated strings like `$"px-2 py-1 {(IsActive ? "bg-primary-500" : "")}"` or Razor attributes like `class="@(_isDragging ? "a" : "b")"` can lose outer tokens if `{...}` or `@(...)` isn't handled carefully.
**How to avoid:** Strip `{...}` interpolation expressions after extracting inner `"..."` literals, and extract both outer static `class="..."` values (with `@(...)` removed) and inner `"..."` literals.

### Pitfall 3: `FileDropzone` Disposal Race
**What goes wrong:** User clears files or navigates away while background thumbnail tasks are running, causing `ObjectDisposedException` on `SemaphoreSlim` or stale `StateHasChanged` calls.
**How to avoid:** Cancel `_thumbCts` before disposing it, guard `StateHasChanged` via `InvokeAsync` catching `ObjectDisposedException` / `OperationCanceledException`, and do not dispose `_thumbSemaphore` until tasks observe cancellation (or catch `ObjectDisposedException` when acquiring).

### Pitfall 4: PowerShell 5.1 vs 7+ Compatibility
**What goes wrong:** Using PowerShell 7-only operators (`??`, `?:`, `Get-Content -AsByteStream`) breaks local Windows PowerShell 5.1 runs.
**How to avoid:** Stick to PS 5.1-compatible syntax (`[regex]::Matches`, `if/else`, `Set-Content -Encoding utf8`).

## Code Examples

### Bounded Thumbnail Loop (`FileDropzone.razor`)
```csharp
private readonly SemaphoreSlim _thumbSemaphore = new(2, 2);
private CancellationTokenSource _thumbCts = new();
private const long MaxThumbnailSourceBytes = 5 * 1024 * 1024;
private const long MaxThumbnailReadBytes = 512 * 1024;

private async Task GenerateThumbnailAsync(UploadFileItem item, IBrowserFile file, CancellationToken ct)
{
    await _thumbSemaphore.WaitAsync(ct);
    try
    {
        ct.ThrowIfCancellationRequested();
        var resized = await file.RequestImageFileAsync("image/png", 120, 120);
        await using var stream = resized.OpenReadStream(MaxThumbnailReadBytes, ct);
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms, ct);
        if (ms.TryGetBuffer(out var buffer))
        {
            item.ThumbUrl = $"data:image/png;base64,{Convert.ToBase64String(buffer)}";
            await InvokeAsync(StateHasChanged);
        }
    }
    catch (OperationCanceledException) { }
    catch (Exception ex) when (ex is IOException or InvalidOperationException or JSException)
    {
        ServiceProvider?.GetService<ILoggerFactory>()?.CreateLogger<FileDropzone>()?
            .LogWarning(ex, "Thumbnail generation failed for {FileName}", file.Name);
    }
    finally
    {
        _thumbSemaphore.Release();
    }
}
```

### `AngleSharp` Pin (`TentoUI.Tests.csproj`)
```xml
<ItemGroup>
  <PackageReference Include="AngleSharp" Version="1.11.0" />
  <PackageReference Include="bunit" Version="1.38.5" />
  ...
</ItemGroup>
```

## Environment Availability

| Dependency | Required By | Available | Version | Fallback |
|------------|------------|-----------|---------|----------|
| .NET 10 SDK | `dotnet build`, `dotnet test`, `dotnet list package` | ✓ | `net10.0` (SDK `11.0.100`) | — |
| Node.js / npm | `npm run css:build` (`@tailwindcss/cli`) | ✓ | `v26.13.0` / `10.8.2` | — |
| `@tailwindcss/cli` | `QUAL-01` CSS baseline verification | ✓ | `4.3.3` | — |
| PowerShell | `scripts/generate-tentoui-classes.ps1` | ✓ | `5.1.26100.10068` | — |

## Validation Architecture

### Test Framework
| Property | Value |
|----------|-------|
| Framework | xUnit `2.9.2` + bUnit `1.38.5` + FluentAssertions `6.12.2` |
| Config file | `tests/TentoUI.Tests/TentoUI.Tests.csproj` |
| Quick run command | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore` |
| Full suite command | `dotnet test TentoUI.slnx` |

### Phase Requirements → Test Map
| Req ID | Behavior | Test Type | Automated Command | File Exists? |
|--------|----------|-----------|-------------------|-------------|
| QUAL-01 | `generate-tentoui-classes.ps1` emits only valid Tailwind candidates with zero dropped classes vs baseline | build/script smoke | `pwsh -File scripts/generate-tentoui-classes.ps1` (or `powershell -File ...`) + `npm --prefix src/TentoUI.Docs run css:build` + manifest-only CSS diff | ✅ script exists; manifest-only diff check in plan |
| QUAL-02 | `FileDropzone` generates thumbnails with bounded concurrency, memory cap, and cancellation on clear/dispose | bUnit unit | `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --filter "FullyQualifiedName~FileDropzoneTests"` | ❌ Wave 0 (`tests/TentoUI.Tests/FileDropzoneTests.cs`) |
| QUAL-03 | `NU1902;NU1903` removed and zero vulnerable packages across solution | NuGet audit + test | `dotnet list package --vulnerable --include-transitive` + `dotnet build tests/TentoUI.Tests/TentoUI.Tests.csproj --no-incremental` | ✅ |
| QUAL-04 | `CS1591` removed from `TentoUI.csproj` and build has zero `CS1591` warnings | compiler gate | `dotnet build src/TentoUI/TentoUI.csproj --no-incremental` | ✅ |

### Sampling Rate
- **Per task commit:** `dotnet test tests/TentoUI.Tests/TentoUI.Tests.csproj --no-restore`
- **Per wave merge:** `dotnet build src/TentoUI/TentoUI.csproj --no-incremental` + `dotnet list package --vulnerable --include-transitive` + `dotnet test TentoUI.slnx`
- **Phase gate:** All 4 gates green (`QUAL-01`..`QUAL-04`) + full test suite green before `/gsd-verify-work`

### Wave 0 Gaps
- [ ] `tests/TentoUI.Tests/FileDropzoneTests.cs` — covers `QUAL-02` (`FileDropzone` rendering, `IBrowserFile` mock thumbnail generation, concurrency bound <= 2, oversized thumbnail stream rejection, and cancellation on `ClearAllFilesAsync` / `DisposeAsync`).

## Security Domain

### Applicable ASVS Categories

| ASVS Category | Applies | Standard Control |
|---------------|---------|-----------------|
| V2 Authentication | no | — |
| V3 Session Management | no | — |
| V4 Access Control | no | — |
| V5 Input Validation | yes | `FileDropzone` `MaxFileSize`, `MaxThumbnailSourceBytes`, `MaxThumbnailReadBytes` stream caps |
| V6 Cryptography | no | — |
| V14 Configuration / Dependencies | yes | `dotnet list package --vulnerable --include-transitive` (eliminating `AngleSharp < 1.5.0` `GHSA-pgww-w46g-26qg` mXSS) |

### Known Threat Patterns for Blazor Component Library
| Pattern | STRIDE | Standard Mitigation |
|---------|--------|---------------------|
| Unbounded `IBrowserFile` stream read / memory exhaustion | Denial of Service | `SemaphoreSlim(2, 2)` concurrency cap + `OpenReadStream(MaxThumbnailReadBytes)` (`512 KB`) cap |
| Vulnerable transitive HTML parser (`AngleSharp 1.2.0` mXSS) | Tampering | Pin `AngleSharp 1.11.0` (`>= 1.5.0`) and remove `NU1902;NU1903` suppressions |

## Assumptions Log

| # | Claim | Section | Risk if Wrong |
|---|-------|---------|---------------|
| A1 | `bunit 1.38.5` tests all pass with `AngleSharp 1.11.0` at runtime | Standard Stack / Pattern 3 | Low — `bunit.web 1.38.5` specifies `>= 1.2.0` and `AngleSharp.Css` specifies `[1.0.0, 2.0.0)`; verified immediately by `dotnet test` in execution. |

## Sources

### Primary (HIGH confidence)
- `src/TentoUI/TentoUI.csproj` — `GenerateDocumentationFile` and `CS1591` suppression
- `tests/TentoUI.Tests/TentoUI.Tests.csproj` — `NU1902;NU1903` suppression and `bunit 1.38.5`
- `scripts/generate-tentoui-classes.ps1` & `src/TentoUI/tailwind/tentoui.classes.txt` — current raw regex and 9,889-token output
- `src/TentoUI/Components/DataEntry/Upload/FileDropzone.razor` — current thumbnail loop
- `dotnet list package --vulnerable --include-transitive` — `AngleSharp 1.2.0` (`GHSA-pgww-w46g-26qg`)
- `dotnet build src/TentoUI/TentoUI.csproj -p:NoWarn="" --no-incremental` — `1,070` unique `CS1591` warnings across `68` `.cs` files (`0` in `.razor`)
- `npm run css:build` in `src/TentoUI.Docs` — `137,732` bytes baseline `tailwind.min.css`

## Metadata

**Confidence breakdown:**
- Standard stack: HIGH - all tools, versions, and NuGet constraints verified directly in repo
- Architecture: HIGH - exact file line numbers, warning counts, and dependency constraints measured
- Pitfalls: HIGH - verified `app.tailwind.css` dual-source masking and PS 5.1 compatibility

**Research date:** 2026-11-25
**Valid until:** 2026-12-25
