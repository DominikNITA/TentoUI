# Stack Research

**Domain:** Blazor (.NET 10) RCL + WebAssembly Component Library Tooling (Playwright E2E, YAML Frontmatter Parsing, Tailwind v4 Runtime Theming, NuGet/CI Tooling)
**Researched:** 2026-11-25
**Confidence:** MEDIUM (versions and patterns verified via NuGet/official documentation searches and codebase inspection)

> **Scope Note:** TentoUI's core stack (`.NET 10`, `Microsoft.AspNetCore.Components.Web` `10.0.11`, `Microsoft.AspNetCore.Components.WebAssembly` `10.0.11`, `Tailwind CSS v4.3.3`, `bUnit` `1.38.5`, `xUnit` `2.9.2`, `QRCoder` `1.8.1`) is already established and out of scope for replacement. This document prescribes the **additions and upgrades** needed to resolve codebase concerns, add real-browser E2E testing, harden `DesignTokensParser`, and expand runtime theming.

## Recommended Stack

### Core Technologies (Additions)

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| `Microsoft.Playwright.Xunit` | `1.65.1` | Real-browser E2E testing for `tentoui.js` interop, focus traps, `Tour`, `AudioPlayer`, `CommandPalette`, and `TableOfContents` | First-party Microsoft/Playwright integration for xUnit (`PageTest` base class), built-in auto-waiting for Blazor WASM hydration/DOM updates, and native `dotnet test` execution without introducing a separate Node.js test runner. |
| `YamlDotNet` | `18.1.0` | Spec-compliant YAML 1.1/1.2 parsing for `Design.md` frontmatter in `DesignTokensParser` | Replaces the fragile hand-rolled line/indentation parser. Its `YamlStream` / `Parser` + `YamlMappingNode` DOM (or `StaticContext` source generation) handles arbitrary valid YAML (4-space indents, inline `#` comments, quoted colons, folded/literal scalars) while remaining Blazor WASM trim-safe. |
| CSS `color-mix()` + `light-dark()` + `@theme inline` | Native CSS (Tailwind v4.3.3) | Runtime palette shade derivation, dark mode switching, and semantic token mapping | Native browser primitives supported by Tailwind v4's CSS-first engine. Allows `tentoui.theme.css` to derive hover/alpha/shade tokens from `--tento-primary-*` at runtime without rebuilding CSS or emitting dozens of redundant inline style variables from `TentoConfigProvider`. |

### Supporting Libraries

| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| `Vecc.YamlDotNet.Analyzers.StaticGenerator` | `18.1.0` | Compile-time static YAML serializer/deserializer source generator | Use if `DesignTokensParser` deserializes directly into typed C# POCOs (`[YamlStaticContext]`) instead of traversing `YamlStream` / `YamlMappingNode`, ensuring zero runtime reflection under Blazor WASM trimming/AOT. |
| `Microsoft.AspNetCore.App` (FrameworkReference in E2E test project) | `10.0.x` | In-process Kestrel static-file host (`IHost` + `UseStaticFiles` + `MapFallbackToFile("index.html")`) | Use in `tests/TentoUI.E2E.Tests` via xUnit `IAsyncLifetime` / `ICollectionFixture<T>` bound to `http://127.0.0.1:0` to serve `TentoUI.Docs` `wwwroot` cleanly in local runs and GitHub Actions without external server scripts or port conflicts. |
| `bUnit` | `1.38.5` (current; latest `2.15.2` optional) | Fast in-memory Blazor component unit/integration tests | Keep `1.38.5` for the existing 307 tests and new `TentoUI.Docs` component tests (`DesignConverter`, `TableOfContents`, `MainLayout`); evaluate `2.x` upgrade separately only if needed. |

### Development & CI Tools

| Tool | Purpose | Notes |
|------|---------|-------|
| Playwright CLI (`playwright.ps1` / `Microsoft.Playwright.CLI`) | Installs headless Chromium browser binaries and OS dependencies in CI | Install only Chromium in CI (`playwright install chromium --with-deps`) to keep GitHub Actions runner setup fast unless cross-browser matrix testing is explicitly added. |
| .NET 10 `NuGetAudit` (`dotnet list package --vulnerable --include-transitive`) | Detects moderate/high/critical transitive NuGet vulnerabilities | `.NET 10` defaults `NuGetAuditMode` to `all`. Remove `<NoWarn>$(NoWarn);NU1902;NU1903</NoWarn>` from `TentoUI.Tests.csproj` and run vulnerability checks in CI; use `<NuGetAuditSuppress Include="https://github.com/advisories/..." />` only for specific verified false positives. |
| `CS1591` XML Doc Enforcement | Ensures NuGet consumers get full IntelliSense on public components and services | Incrementally document public APIs in `src/TentoUI/` and remove global `<NoWarn>$(NoWarn);CS1591</NoWarn>` from `TentoUI.csproj` (keep docs/test projects excluded). |
| Tightened `scripts/generate-tentoui-classes.ps1` + Tailwind `@source` | Generates a clean `tentoui.classes.txt` utility manifest | Restrict regex extraction to Razor `class="..."` attributes, `CssBuilder` string literals, and valid Tailwind utility tokens instead of scanning raw C# identifiers and XML doc comments. |

## Installation

```bash
# 1. Add YamlDotNet to TentoUI RCL (trim-safe usage via YamlStream or StaticContext)
dotnet add src/TentoUI/TentoUI.csproj package YamlDotNet --version 18.1.0
# Optional if using [YamlStaticContext] POCO deserialization:
dotnet add src/TentoUI/TentoUI.csproj package Vecc.YamlDotNet.Analyzers.StaticGenerator --version 18.1.0

# 2. Create Playwright E2E test project (separate from fast bUnit suite)
dotnet new xunit -n TentoUI.E2E.Tests -o tests/TentoUI.E2E.Tests -f net10.0
dotnet add tests/TentoUI.E2E.Tests/TentoUI.E2E.Tests.csproj package Microsoft.Playwright.Xunit --version 1.65.1

# 3. Build and install Chromium for local Playwright runs
dotnet build tests/TentoUI.E2E.Tests/TentoUI.E2E.Tests.csproj
pwsh tests/TentoUI.E2E.Tests/bin/Debug/net10.0/playwright.ps1 install chromium
```

## Alternatives Considered

| Recommended | Alternative | When to Use Alternative |
|-------------|-------------|-------------------------|
| `YamlDotNet` `18.1.0` | `VYaml` `1.6.1` | Use `VYaml` if parsing megabyte-scale YAML payloads on hot paths where UTF-8 zero-allocation speed matters. For `Design.md` frontmatter (<10 KB, infrequent), `YamlDotNet`'s mature DOM (`YamlStream`/`YamlMappingNode`) and full YAML 1.1/1.2 edge-case compatibility are more valuable. |
| `Microsoft.Playwright.Xunit` `1.65.1` | `@playwright/test` (Node.js/TS) | Use `@playwright/test` if the repository already has a TypeScript frontend test harness. In a `.NET 10` C# library, `Microsoft.Playwright.Xunit` keeps all tests in C#, shares solution types/URLs, and runs under `dotnet test`. |
| In-process Kestrel static-file `IHost` | `dotnet serve` / `WebApplicationFactory` | `WebApplicationFactory<Program>` works for ASP.NET Core hosted apps, but `TentoUI.Docs` is a standalone `Microsoft.NET.Sdk.BlazorWebAssembly` SPA without a server `Program.cs`. An in-process Kestrel `IHost` serving `TentoUI.Docs`'s `wwwroot` on `127.0.0.1:0` avoids external CLI tools (`dotnet-serve`). |
| `FluentAssertions` `6.12.2` (keep) | `Shouldly` or xUnit `Assert.*` | Migrate to xUnit `Assert.*` or `Shouldly` if you want to drop the `6.12.2` version pin without commercial licensing concerns. |

## What NOT to Use

| Avoid | Why | Use Instead |
|-------|-----|-------------|
| `FluentAssertions` `8.x+` | Introduces a commercial license requirement for non-OSS/enterprise use (explicitly out of scope in `PROJECT.md`). | Keep `FluentAssertions` `6.12.2` or use xUnit `Assert.*` / `Shouldly`. |
| Reflection-based `YamlDotNet` `DeserializerBuilder` without `StaticContext` or `YamlStream` | Runtime reflection breaks or bloats payloads under Blazor WebAssembly IL trimming / AOT. | `YamlDotNet` `YamlStream` / `YamlMappingNode` DOM traversal or `[YamlStaticContext]` with `Vecc.YamlDotNet.Analyzers.StaticGenerator`. |
| Standard `@theme` (without `inline`) in `tentoui.theme.css` | Tailwind v4 evaluates `@theme` values statically at CSS build time, breaking runtime `--tento-*` CSS variable overrides from `TentoConfigProvider`. | `@theme inline` so `var(--tento-...)` references are preserved in generated utility classes. |
| `Selenium.WebDriver` | Lacks native auto-waiting for Blazor WASM asynchronous rendering/hydration and requires brittle driver binary version matching. | `Microsoft.Playwright.Xunit` `1.65.1`. |
| Global `<NoWarn>$(NoWarn);NU1902;NU1903</NoWarn>` | Silences moderate and high-severity NuGet vulnerability warnings across all transitive packages. | Remove the `NoWarn` and use `dotnet list package --vulnerable --include-transitive` + targeted `<NuGetAuditSuppress>` if needed. |

## Stack Patterns by Variant

**If `DesignTokensParser` needs to preserve arbitrary unknown tokens (`AdditionalTokens`):**
- Use `YamlDotNet`'s `YamlStream` / `YamlMappingNode` after extracting the `---` frontmatter block.
- Because it inspects the parsed YAML node tree directly without reflection-based object mapping, it is naturally trim-safe in Blazor WASM and captures both known sections (`colors`, `dark`, `typography`, `radius`) and arbitrary nested keys.

**If running E2E tests in GitHub Actions (`.github/workflows/deploy-docs.yml` or PR CI):**
- Keep `TentoUI.Tests` (bUnit, fast, ~seconds) and `TentoUI.E2E.Tests` (Playwright, slower, requires browser binary) in **separate test projects** so `dotnet test tests/TentoUI.Tests` can run on every commit without Playwright overhead, and `TentoUI.E2E.Tests` runs in CI after `dotnet publish` / `dotnet build` of `TentoUI.Docs`.
- Ensure `deploy-docs.yml` runs `dotnet test` as a mandatory gate before pushing to `gh-pages`.

**If expanding runtime theming and dark mode in `tentoui.theme.css`:**
- Define semantic surface, border, and text tokens (`--tento-surface`, `--tento-surface-elevated`, `--tento-border`, `--tento-text`, `--tento-text-muted`) inside `@theme inline` alongside `--color-primary-*`.
- Pair `@custom-variant dark (&:where(.dark, .dark *, [data-theme="dark"], [data-theme="dark"] *));` with `color-scheme: light dark;` or `@variant dark` variable overrides so both OS-level preferences and explicit `<TentoConfigProvider DarkMode="true">` toggling work without FOUC.

## Version Compatibility

| Package A | Compatible With | Notes |
|-----------|-----------------|-------|
| `Microsoft.Playwright.Xunit` `1.65.1` | `xunit` `2.9.2` / `net10.0` | Use `Microsoft.Playwright.Xunit` for xUnit v2 (matching `TentoUI.Tests`). Only use `Microsoft.Playwright.Xunit.v3` if migrating to xUnit v3. |
| `YamlDotNet` `18.1.0` | `Vecc.YamlDotNet.Analyzers.StaticGenerator` `18.1.0` | Keep package and analyzer versions identical when using `StaticContext`. |
| `tailwindcss` / `@tailwindcss/cli` `4.3.3` | `Microsoft.AspNetCore.Components.Web` `10.0.11` | `tentoui.theme.css` `@theme inline` and `@custom-variant dark` are native Tailwind v4 syntax; no `tailwind.config.js` needed. |
| `FluentAssertions` `6.12.2` | `xunit` `2.9.2` / `net10.0` | Last MIT/Apache-licensed major line; do not auto-bump to `8.x`. |

## Sources

- NuGet / Playwright .NET docs (`Microsoft.Playwright.Xunit` `1.65.1`, `PageTest`, GitHub Actions `playwright install --with-deps`) — MEDIUM confidence (verified via web search)
- NuGet / YamlDotNet (`YamlDotNet` `18.1.0`, `Vecc.YamlDotNet.Analyzers.StaticGenerator` `18.1.0`, `StaticContext`, `YamlStream`, `VYaml` `1.6.1`) — MEDIUM confidence (verified via web search)
- Tailwind CSS v4 docs (`@theme inline`, `@custom-variant dark`, `@source`, `light-dark()`, `color-mix()`) — MEDIUM confidence (verified via web search)
- Microsoft .NET 10 NuGetAudit docs (`NuGetAuditMode=all`, `NU1902`/`NU1903`, `NuGetAuditSuppress`, `dotnet list package --vulnerable --include-transitive`) — MEDIUM confidence (verified via web search)
- Existing codebase inspection (`src/TentoUI/TentoUI.csproj`, `tests/TentoUI.Tests/TentoUI.Tests.csproj`, `src/TentoUI/tailwind/tentoui.theme.css`, `src/TentoUI/Configuration/DesignTokensParser.cs`) — HIGH confidence

---
*Stack research for: TentoUI (.NET 10 Blazor RCL + WASM & Tailwind v4)*
*Researched: 2026-11-25*
