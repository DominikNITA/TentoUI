---
last_mapped_commit: 3c18e3eca954113d394150878c6817cb987fa765
last_mapped_at: 2026-11-25
---
<!-- refreshed: 2026-11-25 -->
# Architecture

**Analysis Date:** 2026-11-25

## System Overview

```text
┌──────────────────────────────────────────────────────────────────────┐
│                   Consuming Blazor App / Docs Host                    │
├──────────────────────────┬───────────────────┬───────────────────────┤
│   TentoConfigProvider    │   Feedback Hosts  │   UI Pages / Layouts  │
│ `Configuration/          │ `Components/      │ `src/TentoUI.Docs/    │
│  TentoConfigProvider.    │  Feedback/        │  Layout/MainLayout.   │
│  razor`                  │  *Host.razor`     │  razor`               │
└────────────┬─────────────┴─────────┬─────────┴───────────┬───────────┘
             │ CascadingValue        │ Event-driven        │ Parameters &
             │ (TentoConfigContext)  │ DI Subscription     │ RenderFragments
             ▼                       ▼                     ▼
┌──────────────────────────────────────────────────────────────────────┐
│                     TentoUI Component Library                         │
├──────────────────────────┬───────────────────┬───────────────────────┤
│   Extensibility Base     │  6 UI Categories  │   DI Services         │
│ `Extensibility/          │ `Components/      │ `DependencyInjection/ │
│  TentoComponentBase.cs`  │  {General,Layout, │  ServiceCollection    │
│  TentoInputBase.cs`      │  Navigation,      │  Extensions.cs`       │
│  CssBuilder.cs`          │  DataEntry,       │ `IModalService`,      │
│  StyleBuilder.cs`        │  DataDisplay,     │ `IMessageService`,    │
│                          │  Feedback}`       │ `INotificationService`│
└────────────┬─────────────┴─────────┬─────────┴───────────┬───────────┘
             │ CSS Variables         │ JS Interop          │ MSBuild Asset Sync
             │ (--tento-*)           │ (IJSRuntime)        │ (TentoUI.targets)
             ▼                       ▼                     ▼
┌──────────────────────────────────────────────────────────────────────┐
│                 Browser Runtime & Styling Assets                      │
│  `wwwroot/tentoui.js` · `wwwroot/tentoui.min.css`                    │
│  `tailwind/tentoui.theme.css` · `tailwind/tentoui.classes.txt`       │
└──────────────────────────────────────────────────────────────────────┘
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

**Overall:** Razor Class Library (RCL) with Cascading Configuration, Service-Host Imperative Feedback, and CSS-Variable-Backed Tailwind v4 Theming.

**Key Characteristics:**
- **Zero-Hex Runtime Theming:** Components reference semantic Tailwind utility tokens (`primary-*`, `success`, `warning`, `error`, `info`) mapped via `@theme inline` in `src/TentoUI/tailwind/tentoui.theme.css` to `--tento-*` CSS custom properties emitted dynamically by `TentoConfigProvider`.
- **Dual Form Integration:** Data entry components inherit `TentoInputBase<TValue>` (extending Blazor's `InputBase<TValue>`), automatically synthesizing a fallback `ValueExpression` when used standalone without `<EditForm>` while integrating with `FormContext` and `FormItemContext` when nested inside `<Form>`.
- **Service-Host Feedback Pattern:** Modals, toasts, and notifications can be triggered imperatively from C# via scoped DI services (`IModalService`, `IMessageService`, `INotificationService`) backed by `TaskCompletionSource<bool>` / event notifications and rendered declaratively by root host components (`ModalHost`, `MessageHost`, `NotificationHost`).
- **Pre-Compiled Tailwind Class Manifest:** Because NuGet consumers reference compiled assemblies rather than `.razor` sources, `scripts/generate-tentoui-classes.ps1` extracts all utility candidates into `src/TentoUI/tailwind/tentoui.classes.txt`, which `src/TentoUI/build/TentoUI.targets` copies into consuming projects for `@source` scanning.

## Layers

**Configuration & DI Layer:**
- Purpose: Bootstraps library services, holds theme configuration, and cascades global UI settings (`Theme`, `DarkMode`, `ComponentSize`, `Direction`).
- Location: `src/TentoUI/DependencyInjection/`, `src/TentoUI/Configuration/`
- Contains: `ServiceCollectionExtensions`, `TentoTheme`, `DarkThemeOptions`, `DesignTokensParser`, `TentoConfigProvider`, `TentoConfigContext`, and shared enums (`ComponentSize`, `ComponentStatus`, `Align`, `Direction`, `BadgeStatus`).
- Depends on: `Microsoft.Extensions.DependencyInjection`, `Microsoft.JSInterop`.
- Used by: Consuming application startup (`Program.cs`), root layout (`MainLayout.razor`), and all components via `[CascadingParameter] TentoConfigContext?`.

**Extensibility & Base Layer:**
- Purpose: Standardizes parameter contracts, attribute splatting, sizing resolution, class/style composition, and form validation binding across all components.
- Location: `src/TentoUI/Extensibility/`
- Contains: `TentoComponentBase`, `TentoInputBase<TValue>`, `CssBuilder`, `StyleBuilder`, `SinceAttribute`.
- Depends on: `Microsoft.AspNetCore.Components`, `Microsoft.AspNetCore.Components.Forms`, `TentoUI.Configuration`.
- Used by: Every Razor component in `src/TentoUI/Components/`.

**Component Presentation Layer:**
- Purpose: Renders accessible, themed UI primitives and composite widgets across six functional domains (`General`, `Layout`, `Navigation`, `DataEntry`, `DataDisplay`, `Feedback`).
- Location: `src/TentoUI/Components/{Category}/`
- Contains: `.razor` components, companion `.cs` enums/models/options, and imperative feedback services (`IModalService`, `IMessageService`, `INotificationService`).
- Depends on: `TentoUI.Extensibility`, `TentoUI.Configuration`, `QRCoder` (for `QRCode`), `Microsoft.JSInterop` (for modals, audio, clipboard, tour, command palette).
- Used by: Consuming Blazor applications and `src/TentoUI.Docs/`.

**Browser Interop & Styling Asset Layer:**
- Purpose: Executes DOM-level behaviors impossible in pure Blazor (focus trapping, scroll lock, audio waveform/playback, bounding-box tour spotlighting, keyboard shortcuts) and provides Tailwind v4 theme bridges.
- Location: `src/TentoUI/wwwroot/`, `src/TentoUI/tailwind/`, `src/TentoUI/build/`
- Contains: `tentoui.js`, `tentoui.min.css`, `tentoui.theme.css`, `tentoui.classes.txt`, `TentoUI.targets`.
- Depends on: Browser DOM APIs and Tailwind CSS v4 CLI in consumer builds.
- Used by: `TentoConfigProvider`, `Modal`, `Tour`, `AudioPlayer`, `CommandPalette`, and consuming `.csproj` MSBuild pipelines.

**Documentation & Showcase Host:**
- Purpose: Interactive Blazor WebAssembly documentation portal, live theme/size customizer, API reference, and integration test bed.
- Location: `src/TentoUI.Docs/`
- Contains: `Program.cs`, `App.razor`, `Layout/`, `Pages/`, `Components/` (`DemoCard`, `ApiTable`, `PropsPlayground`, `ThemeCustomizerDrawer`), `Services/` (`ComponentApiRegistry`, `VersionService`).
- Depends on: `src/TentoUI/TentoUI.csproj`.

## Data Flow

### Primary Render & Theme Flow

1. Application registers services via `builder.Services.AddTentoUI()` (`src/TentoUI/DependencyInjection/ServiceCollectionExtensions.cs:8`).
2. Root layout wraps content in `<TentoConfigProvider>` (`src/TentoUI.Docs/Layout/MainLayout.razor:8`), which resolves `TentoTheme` (explicit parameter, DI singleton, or default) and calls `ActiveTheme.ToCssStyle(EffectiveDarkMode)` (`src/TentoUI/Configuration/TentoConfigProvider.razor:65-68`).
3. `TentoConfigProvider` renders a wrapper `<div>` with `--tento-*` inline CSS variables, `data-theme="dark|light"`, and `.dark` class, and cascades `TentoConfigContext` to all descendants (`src/TentoUI/Configuration/TentoConfigProvider.razor:8-16`).
4. Child components inherit `TentoComponentBase` (`src/TentoUI/Extensibility/TentoComponentBase.cs:6`) or `TentoInputBase<TValue>` (`src/TentoUI/Extensibility/TentoInputBase.cs:9`), reading `ConfigContext` for `ComponentSize` and composing Tailwind classes via `CssBuilder`.

### Imperative Feedback Flow (Modal / Message / Notification)

1. Caller injects `IModalService` (or `IMessageService` / `INotificationService`) and invokes e.g. `ConfirmAsync(...)` (`src/TentoUI/Components/Feedback/IModalService.cs:70`).
2. `ModalService` creates a `ModalInstance` with a `TaskCompletionSource<bool>`, appends it to `_activeModals`, and fires `OnModalChanged` (`src/TentoUI/Components/Feedback/IModalService.cs:72-75`).
3. `ModalHost` (subscribed to `OnModalChanged` in `OnInitialized`) calls `InvokeAsync(StateHasChanged)` and renders `<Modal>` instances (`src/TentoUI/Components/Feedback/ModalHost.razor:5-62`).
4. On user confirm/cancel, `ModalHost` calls `ModalService.ResolveModal(id, result)`, completing the `TaskCompletionSource<bool>` awaited by the caller (`src/TentoUI/Components/Feedback/ModalHost.razor:16-17`).

**State Management:**
- Global UI configuration (`Theme`, `DarkMode`, `ComponentSize`, `Direction`) is immutable per render via `public record TentoConfigContext` cascaded from `TentoConfigProvider`.
- Imperative feedback queues live in scoped DI services (`ModalService`, `MessageService`, `NotificationService`) per Blazor circuit/WASM session.
- Form state is coordinated via Blazor's `EditContext` paired with `FormContext` and `FormItemContext` (`src/TentoUI/Components/DataEntry/FormContext.cs`).

## Key Abstractions

**`TentoComponentBase`:**
- Purpose: Base class for non-input UI components providing `ConfigContext`, `Class`, `Style`, `AdditionalAttributes`, unique `ElementId`, and `ResolvedSize`.
- Examples: `src/TentoUI/Extensibility/TentoComponentBase.cs`, `src/TentoUI/Components/General/Button/Button.razor`, `src/TentoUI/Components/DataEntry/Form.razor`
- Pattern: Template base class with `[Parameter(CaptureUnmatchedValues = true)]` attribute splatting.

**`TentoInputBase<TValue>`:**
- Purpose: Base class for all form controls extending `InputBase<TValue>` with standalone `ValueExpression` fallback, `FormContext`/`FormItemContext` synchronization, `IsDisabled`, and `EffectiveStatus` validation border resolution.
- Examples: `src/TentoUI/Extensibility/TentoInputBase.cs`, `src/TentoUI/Components/DataEntry/Input.razor`
- Pattern: Intercepts `SetParametersAsync` to inject a fallback `ValueExpression` (`() => Value!`) when bound without an `EditForm` field expression.

**`TentoTheme` & `DesignTokensParser`:**
- Purpose: Programmatic and Markdown/YAML-driven theme configuration that computes `--tento-primary-50..950` palettes using CSS `color-mix(in srgb, ...)` and dark-mode overrides.
- Examples: `src/TentoUI/Configuration/TentoTheme.cs`, `src/TentoUI/Configuration/DesignTokensParser.cs`
- Pattern: Token model + static parser (`TentoTheme.FromDesignMarkdown(markdown)`).

**`CssBuilder` & `StyleBuilder`:**
- Purpose: Allocation-light `StringBuilder` wrappers for conditional Tailwind class lists and inline CSS styles.
- Examples: `src/TentoUI/Extensibility/CssBuilder.cs`, `src/TentoUI/Extensibility/StyleBuilder.cs`
- Pattern: Fluent builder with conditional overloads.

## Entry Points

**Library DI & Configuration:**
- Location: `src/TentoUI/DependencyInjection/ServiceCollectionExtensions.cs`
- Triggers: `builder.Services.AddTentoUI(...)` in consuming app `Program.cs`.
- Responsibilities: Registers `TentoTheme` singleton and scoped `IModalService`, `IMessageService`, `INotificationService`.

**MSBuild Build Integration:**
- Location: `src/TentoUI/build/TentoUI.targets`
- Triggers: Automatic on consumer `BeforeBuild;BeforeRebuild;TailwindBuild` targets.
- Responsibilities: Copies `tentoui.theme.css` and `tentoui.classes.txt` into consumer `tailwind/tentoui/`; optionally installs `.skills/` via `TentoUIInstallSkills`.

**Documentation App Entry Point:**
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

**What happens:** Using literal hex values (e.g., `bg-[#a855f7]`) or bypassing `primary-*` / semantic tokens in `.razor` files.
**Why it's wrong:** Breaks runtime theming via `TentoConfigProvider` and dark mode switching.
**Do this instead:** Use Tailwind semantic classes mapped in `src/TentoUI/tailwind/tentoui.theme.css` (`bg-primary-500`, `text-primary-600`, `border-primary-500`, `dark:*`) as in `src/TentoUI/Components/General/Button/Button.razor:70-74`.

### Inheriting `InputBase<T>` Directly Instead of `TentoInputBase<T>`

**What happens:** Creating a new form control by inheriting Microsoft's `InputBase<TValue>` directly.
**Why it's wrong:** Throws `InvalidOperationException` when used outside `<EditForm>` without an explicit `ValueExpression`, and loses `FormContext` disabled propagation, `FormItemContext` ID syncing, and `EffectiveStatus` validation styling.
**Do this instead:** Inherit `TentoInputBase<TValue>` (`src/TentoUI/Extensibility/TentoInputBase.cs:9`) as in `src/TentoUI/Components/DataEntry/Input.razor:2`.

### Using Imperative Services Without Host Components

**What happens:** Calling `IModalService.ConfirmAsync`, `IMessageService`, or `INotificationService` when `<ModalHost />`, `<MessageHost />`, or `<NotificationHost />` are absent from the layout.
**Why it's wrong:** The service queues the instance and fires `OnModalChanged`, but nothing renders it and `ConfirmAsync` tasks never resolve.
**Do this instead:** Mount `<MessageHost />`, `<NotificationHost />`, and `<ModalHost />` inside `<TentoConfigProvider>` in `MainLayout.razor` (`src/TentoUI.Docs/Layout/MainLayout.razor:171-173`).

## Error Handling

**Strategy:** Defensive JS interop guards and Blazor `EditContext` validation state propagation.

**Patterns:**
- JS interop calls in lifecycle hooks (`OnAfterRenderAsync`, `DisposeAsync`) are wrapped in `try { ... } catch { }` when invoked during optional or teardown phases (`src/TentoUI/Configuration/TentoConfigProvider.razor:51-55`, `src/TentoUI.Docs/Layout/MainLayout.razor:207-214`).
- `TentoInputBase<TValue>.EffectiveStatus` inspects `EditContext.GetValidationMessages(FieldIdentifier)` and falls back to `FormItemContext.ValidateStatus` to apply error/warning/success borders and `aria-invalid` attributes (`src/TentoUI/Extensibility/TentoInputBase.cs:96-116`, `src/TentoUI/Components/DataEntry/Input.razor:25-26`).

## Cross-Cutting Concerns

**Logging:** No external logging framework in the library; build/script diagnostics use MSBuild `<Message>` (`src/TentoUI/build/TentoUI.targets:36`) and PowerShell `Write-Host`.
**Validation:** Integrated with `Microsoft.AspNetCore.Components.Forms.DataAnnotationsValidator` via `<Form EnableDataAnnotations="true">` (`src/TentoUI/Components/DataEntry/Form.razor:11-14`) and `TentoInputBase<TValue>`.
**Accessibility:** WCAG 2.1 AA attributes (`role`, `aria-modal`, `aria-labelledby`, `aria-describedby`, `aria-invalid`, `aria-disabled`, `aria-busy`) and JS focus trapping (`tentoModal` in `src/TentoUI/wwwroot/tentoui.js:5-80`), verified by `tests/TentoUI.Tests/Accessibility/`.

---

*Architecture analysis: 2026-11-25*
