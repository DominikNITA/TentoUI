<!-- GSD:project-start source:PROJECT.md -->

## Project

**TentoUI**

TentoUI is an Ant Design-inspired Blazor component library targeting .NET 10 and Tailwind CSS v4, paired with an interactive Blazor WebAssembly documentation and showcase site (`TentoUI.Docs`). It provides 75+ accessible UI components across six categories (`General`, `Layout`, `Navigation`, `DataEntry`, `DataDisplay`, `Feedback`), imperative DI feedback services (`IModalService`, `IMessageService`, `INotificationService`), and zero-hex CSS-variable-backed runtime theming via `TentoConfigProvider` and `Design.md` token parsing.

**Core Value:** Provide Blazor developers with a rock-solid, Ant Design-caliber UI component library and theming engine whose components, JS interop, and documentation work reliably in real browsers without silent failures or regressions.

### Constraints

- **Tech stack**: .NET 10 (`net10.0`), Blazor RCL + WebAssembly, Tailwind CSS v4 (`@tailwindcss/cli` 4.3.3) — must preserve zero-hex semantic token architecture and NuGet consumer MSBuild asset sync (`TentoUI.targets`)
- **Testing**: All existing 307 bUnit tests must remain green; new JS interop behaviors must be verified in a real browser environment
- **Compatibility**: Keep `FluentAssertions` at `6.12.2` (MIT/Apache) or use xUnit assertions to avoid commercial licensing issues

<!-- GSD:project-end -->

<!-- GSD:stack-start source:codebase/STACK.md -->

## Technology Stack

## Languages

- C# (.NET 10, `<Nullable>enable</Nullable>`, `<ImplicitUsings>enable</ImplicitUsings>`) - Component library (`src/TentoUI/TentoUI.csproj`), Blazor WebAssembly docs app (`src/TentoUI.Docs/TentoUI.Docs.csproj`), and bUnit/xUnit test suite (`tests/TentoUI.Tests/TentoUI.Tests.csproj`)
- Razor / Blazor (`.razor`) - UI components (`src/TentoUI/Components/**/*.razor`), configuration provider (`src/TentoUI/Configuration/TentoConfigProvider.razor`), and documentation pages (`src/TentoUI.Docs/Pages/**/*.razor`)
- CSS (Tailwind CSS v4) - Theme bridge (`src/TentoUI/tailwind/tentoui.theme.css`), docs Tailwind entrypoint (`src/TentoUI.Docs/Styles/app.tailwind.css`), and scoped Razor CSS (`src/TentoUI.Docs/Layout/MainLayout.razor.css`, `src/TentoUI.Docs/Layout/NavMenu.razor.css`)
- JavaScript (ES6+) - Browser interop layer (`src/TentoUI/wwwroot/tentoui.js`) and GitHub Pages SPA redirect handler (`src/TentoUI.Docs/wwwroot/index.html`)
- PowerShell (`.ps1`) - Build/asset generation scripts (`scripts/generate-tentoui-classes.ps1`, `scripts/generate-llms-txt.ps1`, `scripts/generate-sample-audio.ps1`)
- HTML - Static host shell (`src/TentoUI.Docs/wwwroot/index.html`)

## Runtime

- .NET 10 (`net10.0` target framework across all `.csproj` files; local SDK `11.0.100`, CI configured for `.NET 10.0.x` in `.github/workflows/deploy-docs.yml` and `.github/workflows/release-nuget.yml`)
- Browser / Blazor WebAssembly (`<SupportedPlatform Include="browser" />` in `src/TentoUI/TentoUI.csproj`, `Microsoft.NET.Sdk.BlazorWebAssembly` in `src/TentoUI.Docs/TentoUI.Docs.csproj`)
- Node.js `20` (CI) / `v26.13.0` (local) - Used only at build time for Tailwind CSS v4 CLI compilation in `src/TentoUI.Docs/`
- NuGet (`dotnet restore` / `dotnet pack`) for .NET dependencies
- npm (`10.8.2` local) for Tailwind CSS v4 CLI in `src/TentoUI.Docs/package.json`
- Lockfile: `src/TentoUI.Docs/package-lock.json` present for npm; no `packages.lock.json` for NuGet

## Frameworks

- Microsoft.AspNetCore.Components.Web `10.0.11` (`src/TentoUI/TentoUI.csproj`) - Blazor Razor Class Library (`Microsoft.NET.Sdk.Razor`)
- Microsoft.AspNetCore.Components.WebAssembly `10.0.11` (`src/TentoUI.Docs/TentoUI.Docs.csproj`) - Client-side SPA documentation site
- Tailwind CSS v4 (`tailwindcss` `4.3.3`, `@tailwindcss/cli` `4.3.3` in `src/TentoUI.Docs/package.json`) - Utility-first CSS engine with `@theme inline` CSS custom property bridge (`src/TentoUI/tailwind/tentoui.theme.css`)
- xUnit `2.9.2` + `xunit.runner.visualstudio` `2.8.2` (`tests/TentoUI.Tests/TentoUI.Tests.csproj`) - Test runner
- bUnit `1.38.5` (`tests/TentoUI.Tests/TentoUI.Tests.csproj`) - Blazor component rendering and interaction testing
- FluentAssertions `6.12.2` (`tests/TentoUI.Tests/TentoUI.Tests.csproj`) - Assertion library
- Microsoft.NET.Test.Sdk `17.12.0` (`tests/TentoUI.Tests/TentoUI.Tests.csproj`) - Test host
- Microsoft.AspNetCore.Components.WebAssembly.DevServer `10.0.11` (`PrivateAssets="all"` in `src/TentoUI.Docs/TentoUI.Docs.csproj`) - Local WASM dev server
- MSBuild custom targets (`src/TentoUI/build/TentoUI.targets`) - Auto-syncs `tentoui.theme.css` and `tentoui.classes.txt` into consuming projects (`TentoUISyncTailwindAssets`) and installs bundled AI skills (`TentoUIInstallSkills`)

## Key Dependencies

- `QRCoder` `1.8.1` (`src/TentoUI/TentoUI.csproj`) - Generates QR code matrices rendered as inline SVG by `src/TentoUI/Components/DataDisplay/QRCode/QRCode.razor`
- `Microsoft.AspNetCore.Components.Web` `10.0.11` (`src/TentoUI/TentoUI.csproj`) - Core Blazor component model, `IJSRuntime`, `EventCallback`, `RenderFragment`
- `@tailwindcss/cli` `4.3.3` (`src/TentoUI.Docs/package.json`) - Compiles `src/TentoUI.Docs/Styles/app.tailwind.css` into `src/TentoUI.Docs/wwwroot/css/tailwind.min.css`

## Configuration

- No `.env` files detected; configuration is handled via MSBuild properties, `launchSettings.json`, and runtime DI (`AddTentoUI` in `src/TentoUI/DependencyInjection/ServiceCollectionExtensions.cs`)
- `src/TentoUI.Docs/Properties/launchSettings.json` sets `ASPNETCORE_ENVIRONMENT=Development` on `http://localhost:5001` and `https://localhost:7219`
- Consuming apps can configure MSBuild properties defined in `src/TentoUI/build/TentoUI.targets`: `TentoUISyncTailwind`, `TentoUITailwindTarget`, `TentoUISyncSkills`, `TentoUISkillsTarget`
- Solution file: `TentoUI.slnx` (XML solution format)
- Library packaging: `src/TentoUI/TentoUI.csproj` (version `1.0.9`, MIT license, packs `README.md`, `tailwind/**/*`, `build/TentoUI.targets`, and `.skills/*/SKILL.md`)
- Tailwind class manifest: `src/TentoUI/tailwind/tentoui.classes.txt` generated by `scripts/generate-tentoui-classes.ps1`
- Docs Tailwind build: `src/TentoUI.Docs/package.json` (`npm run css:build` / `npm run css:watch`)

## Platform Requirements

- .NET 10 SDK (`10.0.x` or newer)
- Node.js + npm (for rebuilding Tailwind CSS in `src/TentoUI.Docs`)
- PowerShell (`pwsh`) for running `scripts/generate-tentoui-classes.ps1` and `scripts/generate-llms-txt.ps1`
- NuGet package (`TentoUI`) targeting `net10.0` browser-compatible Blazor apps (Blazor WebAssembly, Blazor Server, or Blazor Web App)
- Static hosting (GitHub Pages) for `src/TentoUI.Docs` published as Blazor WebAssembly static assets

<!-- GSD:stack-end -->

<!-- GSD:conventions-start source:CONVENTIONS.md -->

## Conventions

## Naming Patterns

- Razor components use PascalCase matching the component name: `src/TentoUI/Components/General/Button/Button.razor`, `src/TentoUI/Components/DataDisplay/QRCode/QRCode.razor`.
- Component-specific enums live alongside their component in `{Component}Enums.cs` (e.g., `src/TentoUI/Components/General/Button/ButtonEnums.cs`, `src/TentoUI/Components/DataDisplay/QRCode/QRCodeEnums.cs`), or `{Feature}Type.cs` (e.g., `src/TentoUI/Components/General/Typography/TypographyType.cs`).
- Shared configuration enums and models live in `src/TentoUI/Configuration/` using PascalCase (e.g., `ComponentSize.cs`, `ComponentStatus.cs`, `TentoTheme.cs`).
- Interfaces use the `I` prefix: `IMessageService`, `IMessageRef` in `src/TentoUI/Components/Feedback/IMessageService.cs`, `IModalService`, `INotificationService`.
- Base classes use the `Base` suffix: `TentoComponentBase.cs`, `TentoInputBase.cs` in `src/TentoUI/Extensibility/`.
- Declare `@namespace TentoUI` at the top of `.razor` components (e.g., `src/TentoUI/Components/General/Button/Button.razor`) and `namespace TentoUI;` in component enums and DI extensions so consumers only need a single `@using TentoUI`.
- Use sub-namespaces `TentoUI.Extensibility` for base classes/builders (`src/TentoUI/Extensibility/CssBuilder.cs`) and `TentoUI.Configuration` for core configuration enums (`src/TentoUI/Configuration/ComponentSize.cs`).
- Use PascalCase for classes, records, enums, enum members, and interfaces (`ButtonType`, `DesignTokens`, `CssBuilder`).
- Use file-scoped namespaces (`namespace TentoUI;`) across `.cs` files.
- Enable `<Nullable>enable</Nullable>` and `<ImplicitUsings>enable</ImplicitUsings>` in all `.csproj` files (`src/TentoUI/TentoUI.csproj`, `src/TentoUI.Docs/TentoUI.Docs.csproj`, `tests/TentoUI.Tests/TentoUI.Tests.csproj`).
- Use PascalCase for public and private methods; append `Async` suffix to asynchronous methods (`HandleClickAsync`, `InitializeFocusTrapAsync`, `DisposeAsync`, `SetParametersAsync`).
- Event handler methods in Razor components use `Handle{Event}` or `Handle{Event}Async` (e.g., `HandleClickAsync` in `Button.razor`, `HandleCancel`, `HandleOk`, `HandleKeyDown` in `Modal.razor`).
- Computed CSS/style properties in components use `ComputedClass` and `ComputedWrapperStyle` / `ComputedStyle` (e.g., `QRCode.razor`, `Button.razor`).
- Private fields use `_camelCase` with a leading underscore (`_sb` in `CssBuilder.cs`, `_matrixSize` and `_svgPathData` in `QRCode.razor`, `_itemLock` and `_cts` in `IMessageService.cs`).
- Local variables and parameters use `camelCase` (`initialClass`, `explicitSize`, `markdownOrYaml`).
- Component parameters use PascalCase `[Parameter]` auto-properties with explicit defaults (`[Parameter] public ButtonType Type { get; set; } = ButtonType.Default;`).

## Code Style

- No `.editorconfig`, Prettier, or StyleCop config is present in the repository; formatting relies on standard .NET SDK (`net10.0`) and Visual Studio / C# defaults (4-space indentation, Allman braces `{` on new lines for types/methods/blocks).
- Use target-typed `new()` for private readonly fields (`private readonly System.Text.StringBuilder _sb = new();` in `CssBuilder.cs`, `private readonly Regex FrontmatterRegex = new(...)` in `DesignTokensParser.cs`).
- Use expression-bodied members (`=>`) for single-expression methods and switch expressions (`GetHtmlTypeName()` in `Button.razor`, `ResolvedSize()` in `TentoComponentBase.cs`).
- `<Nullable>enable</Nullable>` is enforced across all projects.
- `<GenerateDocumentationFile>true</GenerateDocumentationFile>` is enabled in `src/TentoUI/TentoUI.csproj` with `<NoWarn>$(NoWarn);CS1591</NoWarn>` suppressing missing XML doc warnings on undocumented members.
- `tests/TentoUI.Tests/TentoUI.Tests.csproj` suppresses `<NoWarn>$(NoWarn);NU1902;NU1903</NoWarn>`.

## Component & Styling Patterns

- All visual components MUST inherit from `TentoComponentBase` (`@inherits TentoComponentBase`), which provides `Class`, `Style`, `AdditionalAttributes`, `ConfigContext`, `ElementId`, `ResolvedTheme`, `CurrentSize`, and `ResolvedSize(...)` (`src/TentoUI/Extensibility/TentoComponentBase.cs`).
- All form input components MUST inherit from `TentoInputBase<TValue>` (`src/TentoUI/Extensibility/TentoInputBase.cs`), which extends `InputBase<TValue>`, cascades `FormContext` and `FormItemContext`, synthesizes `ValueExpression` when omitted, and provides `EffectiveStatus` and `GetStatusBorderClass()`.
- Build conditional CSS class strings using `CssBuilder` (`src/TentoUI/Extensibility/CssBuilder.cs`):
- Prefix component root classes with `tento-{component}` (e.g., `tento-btn`, `tento-btn-primary`, `tento-input-wrapper`, `tento-modal-backdrop`, `tento-datepicker`).
- Style components with Tailwind CSS utility classes and `--tento-*` CSS custom properties; include `dark:` variants alongside light classes. Do not hardcode inline hex colors in component markup (except configurable default parameters such as `QRCode.Color = "#000000"`).
- Always splat `@attributes="AdditionalAttributes"` onto the component's root element.
- Include focus-visible ring classes (`focus-visible:outline-none focus-visible:ring-2`) on interactive elements.
- Provide explicit ARIA attributes (`role="dialog"`, `aria-modal="true"`, `aria-labelledby`, `aria-describedby`, `aria-busy`, `aria-disabled`, `role="alert"`, `aria-live="polite"`) and keyboard handlers (`Escape`, `Enter`, `Space`, arrow keys).

## Import Organization

- `src/TentoUI/_Imports.razor` imports `System.Net.Http`, `Microsoft.AspNetCore.Components.Forms`, `Microsoft.AspNetCore.Components.Routing`, `Microsoft.AspNetCore.Components.Web`, `Microsoft.JSInterop`, `TentoUI`, `TentoUI.Configuration`, and `TentoUI.Extensibility`.
- `tests/TentoUI.Tests/Usings.cs` defines `global using` directives for `Xunit`, `Bunit`, `FluentAssertions`, `Microsoft.AspNetCore.Components`, `Microsoft.AspNetCore.Components.Web`, `TentoUI`, `TentoUI.Configuration`, and `TentoUI.Extensibility`.

## Error Handling

- **Graceful JSInterop & SSR Fallback:** Components calling `IJSRuntime` wrap interop calls in `try/catch (JSException)` and `try/catch (Exception)` so components degrade safely during SSR pre-rendering, static rendering, or loose bUnit tests (see `src/TentoUI/Components/Feedback/Modal.razor:181-206`, `Tour.razor`, `AudioPlayer.razor`, `Voiceform.razor`).
- **Async Disposal:** Components holding `IJSObjectReference` implement `IAsyncDisposable` and wrap `_module.DisposeAsync()` in `try { await _module.DisposeAsync(); } catch { }` (`src/TentoUI/Components/Feedback/Modal.razor:247-254`).
- **Cancellation Handling:** Debounced or background tasks catch `OperationCanceledException` / `TaskCanceledException` separately from general exceptions (`Carousel.razor:129`, `AutoComplete.razor:211`).
- **Guard Clauses:** Validate required DI/configuration arguments with `ArgumentNullException.ThrowIfNull(theme);` (`src/TentoUI/DependencyInjection/ServiceCollectionExtensions.cs:17`). Return early for empty inputs (`DesignTokensParser.Parse`, `QRCode.RegenerateMatrix`).

## Logging

## Comments

- Use brief inline comments to explain non-obvious behavior or workarounds (e.g., `/* Graceful SSR / test fallback */` in `Modal.razor:194`, `<!-- Cutout behind icon so modules don't clash -->` in `QRCode.razor:23`).
- Public configuration, parsing, and utility APIs include `/// <summary>` XML doc comments (`src/TentoUI/Configuration/DesignTokensParser.cs`, `TentoTheme.cs`, `SinceAttribute.cs`).
- Razor component `.razor` parameters generally omit XML doc comments (permitted by `<NoWarn>$(NoWarn);CS1591</NoWarn>` in `src/TentoUI/TentoUI.csproj`).

## Function & Component Design

- Place `[Parameter]` and `[CascadingParameter]` properties at the top of the `@code` block in `.razor` files, followed by private state fields, lifecycle overrides (`OnInitialized`, `OnParametersSet`, `OnAfterRenderAsync`), event handlers, computed properties, and `DisposeAsync`.
- Use `EventCallback` / `EventCallback<T>` for component events and check `if (Callback.HasDelegate) await Callback.InvokeAsync(...)` before invoking.
- Singleton/scoped UI state services (`MessageService`, `NotificationService`, `ModalService`) synchronize mutable collections and `CancellationTokenSource` timers with `lock (_itemLock)` and invoke callbacks outside locks (`src/TentoUI/Components/Feedback/IMessageService.cs:74-94`).

## Module Design

- Expose registration via `IServiceCollection` extension methods in `src/TentoUI/DependencyInjection/ServiceCollectionExtensions.cs` (`AddTentoUI`) using `TryAddSingleton` for `TentoTheme` and `TryAddScoped` for `IModalService`, `IMessageService`, and `INotificationService`.
- Maintain `src/TentoUI/tailwind/` theme bridge and class manifest; regenerate the class manifest via `./scripts/generate-tentoui-classes.ps1` when adding or changing component utility classes.

<!-- GSD:conventions-end -->

<!-- GSD:architecture-start source:ARCHITECTURE.md -->

## Architecture

## System Overview

```text

```

## Component Responsibilities

| Component | Responsibility | File |
|-----------|----------------|------|
| DI Registration | Registers singleton `TentoTheme` and scoped feedback services (`IModalService`, `IMessageService`, `INotificationService`) | `src/TentoUI/DependencyInjection/ServiceCollectionExtensions.cs` |
| Theme & Token Engine | Defines light/dark semantic tokens, parses `Design.md` YAML frontmatter, emits `--tento-*` CSS variables | `src/TentoUI/Configuration/TentoTheme.cs`, `src/TentoUI/Configuration/DesignTokensParser.cs` |
| Config Cascading Provider | Cascades `TentoConfigContext` (`Theme`, `DarkMode`, `ComponentSize`, `Direction`), applies `.dark`/`[data-theme="dark"]` and inline CSS variables | `src/TentoUI/Configuration/TentoConfigProvider.razor` |
| Component Base Classes | Provides `ElementId`, `Class`, `Style`, `AdditionalAttributes`, `ResolvedSize`, `EditContext`/`FormContext` integration | `src/TentoUI/Extensibility/TentoComponentBase.cs`, `src/TentoUI/Extensibility/TentoInputBase.cs` |
| Fluent Class/Style Builders | Composes conditional Tailwind utility classes and inline CSS declarations | `src/TentoUI/Extensibility/CssBuilder.cs`, `src/TentoUI/Extensibility/StyleBuilder.cs` |
| UI Component Categories | Implements 75+ Razor components across `General`, `Layout`, `Navigation`, `DataEntry`, `DataDisplay`, `Feedback` | `src/TentoUI/Components/` |
| Imperative Feedback Hosts | Subscribes to DI service events and renders active modals, messages, and notifications in the layout root | `src/TentoUI/Components/Feedback/ModalHost.razor`, `MessageHost.razor`, `NotificationHost.razor` |
| JS Interop Layer | Handles focus trapping, scroll locking, clipboard, tour positioning, audio playback, command palette shortcuts, TOC, and body theme sync | `src/TentoUI/wwwroot/tentoui.js` |
| Tailwind v4 Bridge & MSBuild | Maps `--tento-*` CSS variables to Tailwind `@theme inline` tokens and syncs `tentoui.theme.css` + `tentoui.classes.txt` into consumers on build | `src/TentoUI/tailwind/tentoui.theme.css`, `src/TentoUI/build/TentoUI.targets` |
| Documentation & Showcase App | Blazor WebAssembly interactive docs site with live theme customizer, API registry, command palette, and component showcases | `src/TentoUI.Docs/Program.cs`, `src/TentoUI.Docs/Layout/MainLayout.razor` |

## Pattern Overview

- **Zero-Hex Runtime Theming:** Components reference semantic Tailwind utility tokens (`primary-*`, `success`, `warning`, `error`, `info`) mapped via `@theme inline` in `src/TentoUI/tailwind/tentoui.theme.css` to `--tento-*` CSS custom properties emitted dynamically by `TentoConfigProvider`.
- **Dual Form Integration:** Data entry components inherit `TentoInputBase<TValue>` (extending Blazor's `InputBase<TValue>`), automatically synthesizing a fallback `ValueExpression` when used standalone without `<EditForm>` while integrating with `FormContext` and `FormItemContext` when nested inside `<Form>`.
- **Service-Host Feedback Pattern:** Modals, toasts, and notifications can be triggered imperatively from C# via scoped DI services (`IModalService`, `IMessageService`, `INotificationService`) backed by `TaskCompletionSource<bool>` / event notifications and rendered declaratively by root host components (`ModalHost`, `MessageHost`, `NotificationHost`).
- **Pre-Compiled Tailwind Class Manifest:** Because NuGet consumers reference compiled assemblies rather than `.razor` sources, `scripts/generate-tentoui-classes.ps1` extracts all utility candidates into `src/TentoUI/tailwind/tentoui.classes.txt`, which `src/TentoUI/build/TentoUI.targets` copies into consuming projects for `@source` scanning.

## Layers

- Purpose: Bootstraps library services, holds theme configuration, and cascades global UI settings (`Theme`, `DarkMode`, `ComponentSize`, `Direction`).
- Location: `src/TentoUI/DependencyInjection/`, `src/TentoUI/Configuration/`
- Contains: `ServiceCollectionExtensions`, `TentoTheme`, `DarkThemeOptions`, `DesignTokensParser`, `TentoConfigProvider`, `TentoConfigContext`, and shared enums (`ComponentSize`, `ComponentStatus`, `Align`, `Direction`, `BadgeStatus`).
- Depends on: `Microsoft.Extensions.DependencyInjection`, `Microsoft.JSInterop`.
- Used by: Consuming application startup (`Program.cs`), root layout (`MainLayout.razor`), and all components via `[CascadingParameter] TentoConfigContext?`.
- Purpose: Standardizes parameter contracts, attribute splatting, sizing resolution, class/style composition, and form validation binding across all components.
- Location: `src/TentoUI/Extensibility/`
- Contains: `TentoComponentBase`, `TentoInputBase<TValue>`, `CssBuilder`, `StyleBuilder`, `SinceAttribute`.
- Depends on: `Microsoft.AspNetCore.Components`, `Microsoft.AspNetCore.Components.Forms`, `TentoUI.Configuration`.
- Used by: Every Razor component in `src/TentoUI/Components/`.
- Purpose: Renders accessible, themed UI primitives and composite widgets across six functional domains (`General`, `Layout`, `Navigation`, `DataEntry`, `DataDisplay`, `Feedback`).
- Location: `src/TentoUI/Components/{Category}/`
- Contains: `.razor` components, companion `.cs` enums/models/options, and imperative feedback services (`IModalService`, `IMessageService`, `INotificationService`).
- Depends on: `TentoUI.Extensibility`, `TentoUI.Configuration`, `QRCoder` (for `QRCode`), `Microsoft.JSInterop` (for modals, audio, clipboard, tour, command palette).
- Used by: Consuming Blazor applications and `src/TentoUI.Docs/`.
- Purpose: Executes DOM-level behaviors impossible in pure Blazor (focus trapping, scroll lock, audio waveform/playback, bounding-box tour spotlighting, keyboard shortcuts) and provides Tailwind v4 theme bridges.
- Location: `src/TentoUI/wwwroot/`, `src/TentoUI/tailwind/`, `src/TentoUI/build/`
- Contains: `tentoui.js`, `tentoui.min.css`, `tentoui.theme.css`, `tentoui.classes.txt`, `TentoUI.targets`.
- Depends on: Browser DOM APIs and Tailwind CSS v4 CLI in consumer builds.
- Used by: `TentoConfigProvider`, `Modal`, `Tour`, `AudioPlayer`, `CommandPalette`, and consuming `.csproj` MSBuild pipelines.
- Purpose: Interactive Blazor WebAssembly documentation portal, live theme/size customizer, API reference, and integration test bed.
- Location: `src/TentoUI.Docs/`
- Contains: `Program.cs`, `App.razor`, `Layout/`, `Pages/`, `Components/` (`DemoCard`, `ApiTable`, `PropsPlayground`, `ThemeCustomizerDrawer`), `Services/` (`ComponentApiRegistry`, `VersionService`).
- Depends on: `src/TentoUI/TentoUI.csproj`.

## Data Flow

### Primary Render & Theme Flow

### Imperative Feedback Flow (Modal / Message / Notification)

- Global UI configuration (`Theme`, `DarkMode`, `ComponentSize`, `Direction`) is immutable per render via `public record TentoConfigContext` cascaded from `TentoConfigProvider`.
- Imperative feedback queues live in scoped DI services (`ModalService`, `MessageService`, `NotificationService`) per Blazor circuit/WASM session.
- Form state is coordinated via Blazor's `EditContext` paired with `FormContext` and `FormItemContext` (`src/TentoUI/Components/DataEntry/FormContext.cs`).

## Key Abstractions

- Purpose: Base class for non-input UI components providing `ConfigContext`, `Class`, `Style`, `AdditionalAttributes`, unique `ElementId`, and `ResolvedSize`.
- Examples: `src/TentoUI/Extensibility/TentoComponentBase.cs`, `src/TentoUI/Components/General/Button/Button.razor`, `src/TentoUI/Components/DataEntry/Form.razor`
- Pattern: Template base class with `[Parameter(CaptureUnmatchedValues = true)]` attribute splatting.
- Purpose: Base class for all form controls extending `InputBase<TValue>` with standalone `ValueExpression` fallback, `FormContext`/`FormItemContext` synchronization, `IsDisabled`, and `EffectiveStatus` validation border resolution.
- Examples: `src/TentoUI/Extensibility/TentoInputBase.cs`, `src/TentoUI/Components/DataEntry/Input.razor`
- Pattern: Intercepts `SetParametersAsync` to inject a fallback `ValueExpression` (`() => Value!`) when bound without an `EditForm` field expression.
- Purpose: Programmatic and Markdown/YAML-driven theme configuration that computes `--tento-primary-50..950` palettes using CSS `color-mix(in srgb, ...)` and dark-mode overrides.
- Examples: `src/TentoUI/Configuration/TentoTheme.cs`, `src/TentoUI/Configuration/DesignTokensParser.cs`
- Pattern: Token model + static parser (`TentoTheme.FromDesignMarkdown(markdown)`).
- Purpose: Allocation-light `StringBuilder` wrappers for conditional Tailwind class lists and inline CSS styles.
- Examples: `src/TentoUI/Extensibility/CssBuilder.cs`, `src/TentoUI/Extensibility/StyleBuilder.cs`
- Pattern: Fluent builder with conditional overloads.

## Entry Points

- Location: `src/TentoUI/DependencyInjection/ServiceCollectionExtensions.cs`
- Triggers: `builder.Services.AddTentoUI(...)` in consuming app `Program.cs`.
- Responsibilities: Registers `TentoTheme` singleton and scoped `IModalService`, `IMessageService`, `INotificationService`.
- Location: `src/TentoUI/build/TentoUI.targets`
- Triggers: Automatic on consumer `BeforeBuild;BeforeRebuild;TailwindBuild` targets.
- Responsibilities: Copies `tentoui.theme.css` and `tentoui.classes.txt` into consumer `tailwind/tentoui/`; optionally installs `.skills/` via `TentoUIInstallSkills`.
- Location: `src/TentoUI.Docs/Program.cs`, `src/TentoUI.Docs/wwwroot/index.html`
- Triggers: Blazor WebAssembly browser boot (`#app`).
- Responsibilities: Configures `HttpClient`, `VersionService`, and `AddTentoUI()`, then mounts `App` (`src/TentoUI.Docs/App.razor`).

## Architectural Constraints

- **Single-Threaded Browser/Circuit Execution:** Component rendering and JS interop run on Blazor's synchronization context; `ModalHost` wraps `StateHasChanged` in `InvokeAsync` (`src/TentoUI/Components/Feedback/ModalHost.razor:62`) for thread safety.
- **Compiled RCL Tailwind Scanning:** Tailwind CSS v4 cannot scan compiled `.dll` resources directly; any new Tailwind utility class added to `.razor` or `.cs` files requires regenerating `src/TentoUI/tailwind/tentoui.classes.txt` via `scripts/generate-tentoui-classes.ps1`.
- **JS Interop Lifecycle:** Components using `tentoui.js` (`Modal`, `AudioPlayer`, `Tour`, `CommandPalette`, `TentoConfigProvider`) must guard `IJSRuntime` calls in `OnAfterRenderAsync` and `DisposeAsync` against prerendering or disconnected circuits (e.g. `try/catch` in `TentoConfigProvider.razor:51-55`).
- **Namespace Consolidation:** Almost all components declare `@namespace TentoUI` regardless of subfolder (`Components/General/Button`, `Components/DataEntry`, etc.) so consumers only need `@using TentoUI`.

## Anti-Patterns

### Hardcoding Hex Colors in Component Markup

### Inheriting `InputBase<T>` Directly Instead of `TentoInputBase<T>`

### Using Imperative Services Without Host Components

## Error Handling

- JS interop calls in lifecycle hooks (`OnAfterRenderAsync`, `DisposeAsync`) are wrapped in `try { ... } catch { }` when invoked during optional or teardown phases (`src/TentoUI/Configuration/TentoConfigProvider.razor:51-55`, `src/TentoUI.Docs/Layout/MainLayout.razor:207-214`).
- `TentoInputBase<TValue>.EffectiveStatus` inspects `EditContext.GetValidationMessages(FieldIdentifier)` and falls back to `FormItemContext.ValidateStatus` to apply error/warning/success borders and `aria-invalid` attributes (`src/TentoUI/Extensibility/TentoInputBase.cs:96-116`, `src/TentoUI/Components/DataEntry/Input.razor:25-26`).

## Cross-Cutting Concerns

<!-- GSD:architecture-end -->

<!-- GSD:skills-start source:skills/ -->

## Project Skills

No project skills found. Add skills to any of: `.agents/skills/`, `.agents/skills/`, `.cursor/skills/`, `.github/skills/`, or `.codex/skills/` with a `SKILL.md` index file.
<!-- GSD:skills-end -->

<!-- GSD:workflow-start source:GSD defaults -->

## GSD Workflow Enforcement

Before using Edit, Write, or other file-changing tools, start work through a GSD command so planning artifacts and execution context stay in sync.

Use these entry points:
- `/gsd-fast` for a trivial task inline, with no subagents and no PLAN.md
- `/gsd-quick` for small fixes, doc updates, and ad-hoc tasks
- `/gsd-debug` for investigation and bug fixing
- `/gsd-execute-phase` for planned phase work

Do not make direct repo edits outside a GSD workflow unless the user explicitly asks to bypass it.
<!-- GSD:workflow-end -->

<!-- GSD:profile-start -->

## Developer Profile

> Profile not yet configured. Run `/gsd-profile-user` to generate your developer profile.
> This section is managed by `generate-claude-profile` -- do not edit manually.
<!-- GSD:profile-end -->
