---
last_mapped_commit: 3c18e3eca954113d394150878c6817cb987fa765
last_mapped_at: 2026-11-25
---
# Coding Conventions

**Analysis Date:** 2026-11-25

## Naming Patterns

**Files:**
- Razor components use PascalCase matching the component name: `src/TentoUI/Components/General/Button/Button.razor`, `src/TentoUI/Components/DataDisplay/QRCode/QRCode.razor`.
- Component-specific enums live alongside their component in `{Component}Enums.cs` (e.g., `src/TentoUI/Components/General/Button/ButtonEnums.cs`, `src/TentoUI/Components/DataDisplay/QRCode/QRCodeEnums.cs`), or `{Feature}Type.cs` (e.g., `src/TentoUI/Components/General/Typography/TypographyType.cs`).
- Shared configuration enums and models live in `src/TentoUI/Configuration/` using PascalCase (e.g., `ComponentSize.cs`, `ComponentStatus.cs`, `TentoTheme.cs`).
- Interfaces use the `I` prefix: `IMessageService`, `IMessageRef` in `src/TentoUI/Components/Feedback/IMessageService.cs`, `IModalService`, `INotificationService`.
- Base classes use the `Base` suffix: `TentoComponentBase.cs`, `TentoInputBase.cs` in `src/TentoUI/Extensibility/`.

**Namespaces:**
- Declare `@namespace TentoUI` at the top of `.razor` components (e.g., `src/TentoUI/Components/General/Button/Button.razor`) and `namespace TentoUI;` in component enums and DI extensions so consumers only need a single `@using TentoUI`.
- Use sub-namespaces `TentoUI.Extensibility` for base classes/builders (`src/TentoUI/Extensibility/CssBuilder.cs`) and `TentoUI.Configuration` for core configuration enums (`src/TentoUI/Configuration/ComponentSize.cs`).

**Types & Classes:**
- Use PascalCase for classes, records, enums, enum members, and interfaces (`ButtonType`, `DesignTokens`, `CssBuilder`).
- Use file-scoped namespaces (`namespace TentoUI;`) across `.cs` files.
- Enable `<Nullable>enable</Nullable>` and `<ImplicitUsings>enable</ImplicitUsings>` in all `.csproj` files (`src/TentoUI/TentoUI.csproj`, `src/TentoUI.Docs/TentoUI.Docs.csproj`, `tests/TentoUI.Tests/TentoUI.Tests.csproj`).

**Functions & Methods:**
- Use PascalCase for public and private methods; append `Async` suffix to asynchronous methods (`HandleClickAsync`, `InitializeFocusTrapAsync`, `DisposeAsync`, `SetParametersAsync`).
- Event handler methods in Razor components use `Handle{Event}` or `Handle{Event}Async` (e.g., `HandleClickAsync` in `Button.razor`, `HandleCancel`, `HandleOk`, `HandleKeyDown` in `Modal.razor`).
- Computed CSS/style properties in components use `ComputedClass` and `ComputedWrapperStyle` / `ComputedStyle` (e.g., `QRCode.razor`, `Button.razor`).

**Variables & Fields:**
- Private fields use `_camelCase` with a leading underscore (`_sb` in `CssBuilder.cs`, `_matrixSize` and `_svgPathData` in `QRCode.razor`, `_itemLock` and `_cts` in `IMessageService.cs`).
- Local variables and parameters use `camelCase` (`initialClass`, `explicitSize`, `markdownOrYaml`).
- Component parameters use PascalCase `[Parameter]` auto-properties with explicit defaults (`[Parameter] public ButtonType Type { get; set; } = ButtonType.Default;`).

## Code Style

**Formatting:**
- No `.editorconfig`, Prettier, or StyleCop config is present in the repository; formatting relies on standard .NET SDK (`net10.0`) and Visual Studio / C# defaults (4-space indentation, Allman braces `{` on new lines for types/methods/blocks).
- Use target-typed `new()` for private readonly fields (`private readonly System.Text.StringBuilder _sb = new();` in `CssBuilder.cs`, `private readonly Regex FrontmatterRegex = new(...)` in `DesignTokensParser.cs`).
- Use expression-bodied members (`=>`) for single-expression methods and switch expressions (`GetHtmlTypeName()` in `Button.razor`, `ResolvedSize()` in `TentoComponentBase.cs`).

**Linting & Compiler Settings:**
- `<Nullable>enable</Nullable>` is enforced across all projects.
- `<GenerateDocumentationFile>true</GenerateDocumentationFile>` is enabled in `src/TentoUI/TentoUI.csproj` with `<NoWarn>$(NoWarn);CS1591</NoWarn>` suppressing missing XML doc warnings on undocumented members.
- `tests/TentoUI.Tests/TentoUI.Tests.csproj` suppresses `<NoWarn>$(NoWarn);NU1902;NU1903</NoWarn>`.

## Component & Styling Patterns

**Base Class Inheritance:**
- All visual components MUST inherit from `TentoComponentBase` (`@inherits TentoComponentBase`), which provides `Class`, `Style`, `AdditionalAttributes`, `ConfigContext`, `ElementId`, `ResolvedTheme`, `CurrentSize`, and `ResolvedSize(...)` (`src/TentoUI/Extensibility/TentoComponentBase.cs`).
- All form input components MUST inherit from `TentoInputBase<TValue>` (`src/TentoUI/Extensibility/TentoInputBase.cs`), which extends `InputBase<TValue>`, cascades `FormContext` and `FormItemContext`, synthesizes `ValueExpression` when omitted, and provides `EffectiveStatus` and `GetStatusBorderClass()`.

**CSS & Style Composition:**
- Build conditional CSS class strings using `CssBuilder` (`src/TentoUI/Extensibility/CssBuilder.cs`):
```csharp
return new CssBuilder("tento-btn inline-flex items-center justify-center font-medium select-none transition-all duration-150 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-offset-2")
    .AddClass(variantClass)
    .AddClass(typeClass)
    .AddClass(sizeClass)
    .AddClass(shapeClass)
    .AddClass("w-full", Block)
    .AddClass("opacity-50 cursor-not-allowed", Disabled || Loading)
    .AddClass(Class)
    .Build();
```
- Prefix component root classes with `tento-{component}` (e.g., `tento-btn`, `tento-btn-primary`, `tento-input-wrapper`, `tento-modal-backdrop`, `tento-datepicker`).
- Style components with Tailwind CSS utility classes and `--tento-*` CSS custom properties; include `dark:` variants alongside light classes. Do not hardcode inline hex colors in component markup (except configurable default parameters such as `QRCode.Color = "#000000"`).
- Always splat `@attributes="AdditionalAttributes"` onto the component's root element.

**Accessibility (WCAG 2.1 AA):**
- Include focus-visible ring classes (`focus-visible:outline-none focus-visible:ring-2`) on interactive elements.
- Provide explicit ARIA attributes (`role="dialog"`, `aria-modal="true"`, `aria-labelledby`, `aria-describedby`, `aria-busy`, `aria-disabled`, `role="alert"`, `aria-live="polite"`) and keyboard handlers (`Escape`, `Enter`, `Space`, arrow keys).

## Import Organization

**Order (`.cs` files):**
1. `System.*` namespaces (`using System.Text;`, `using System.Linq.Expressions;`)
2. `Microsoft.*` namespaces (`using Microsoft.AspNetCore.Components;`, `using Microsoft.Extensions.DependencyInjection;`)
3. `TentoUI.*` namespaces (`using TentoUI.Configuration;`)

**Global / Shared Imports:**
- `src/TentoUI/_Imports.razor` imports `System.Net.Http`, `Microsoft.AspNetCore.Components.Forms`, `Microsoft.AspNetCore.Components.Routing`, `Microsoft.AspNetCore.Components.Web`, `Microsoft.JSInterop`, `TentoUI`, `TentoUI.Configuration`, and `TentoUI.Extensibility`.
- `tests/TentoUI.Tests/Usings.cs` defines `global using` directives for `Xunit`, `Bunit`, `FluentAssertions`, `Microsoft.AspNetCore.Components`, `Microsoft.AspNetCore.Components.Web`, `TentoUI`, `TentoUI.Configuration`, and `TentoUI.Extensibility`.

## Error Handling

**Patterns:**
- **Graceful JSInterop & SSR Fallback:** Components calling `IJSRuntime` wrap interop calls in `try/catch (JSException)` and `try/catch (Exception)` so components degrade safely during SSR pre-rendering, static rendering, or loose bUnit tests (see `src/TentoUI/Components/Feedback/Modal.razor:181-206`, `Tour.razor`, `AudioPlayer.razor`, `Voiceform.razor`).
- **Async Disposal:** Components holding `IJSObjectReference` implement `IAsyncDisposable` and wrap `_module.DisposeAsync()` in `try { await _module.DisposeAsync(); } catch { }` (`src/TentoUI/Components/Feedback/Modal.razor:247-254`).
- **Cancellation Handling:** Debounced or background tasks catch `OperationCanceledException` / `TaskCanceledException` separately from general exceptions (`Carousel.razor:129`, `AutoComplete.razor:211`).
- **Guard Clauses:** Validate required DI/configuration arguments with `ArgumentNullException.ThrowIfNull(theme);` (`src/TentoUI/DependencyInjection/ServiceCollectionExtensions.cs:17`). Return early for empty inputs (`DesignTokensParser.Parse`, `QRCode.RegenerateMatrix`).

## Logging

**Framework:** None. `ILogger` and `Console.*` are not used in `src/TentoUI/`; components operate as self-contained Blazor UI primitives without logging dependencies.

## Comments

**When to Comment:**
- Use brief inline comments to explain non-obvious behavior or workarounds (e.g., `/* Graceful SSR / test fallback */` in `Modal.razor:194`, `<!-- Cutout behind icon so modules don't clash -->` in `QRCode.razor:23`).

**XML Documentation:**
- Public configuration, parsing, and utility APIs include `/// <summary>` XML doc comments (`src/TentoUI/Configuration/DesignTokensParser.cs`, `TentoTheme.cs`, `SinceAttribute.cs`).
- Razor component `.razor` parameters generally omit XML doc comments (permitted by `<NoWarn>$(NoWarn);CS1591</NoWarn>` in `src/TentoUI/TentoUI.csproj`).

## Function & Component Design

**Parameters:**
- Place `[Parameter]` and `[CascadingParameter]` properties at the top of the `@code` block in `.razor` files, followed by private state fields, lifecycle overrides (`OnInitialized`, `OnParametersSet`, `OnAfterRenderAsync`), event handlers, computed properties, and `DisposeAsync`.
- Use `EventCallback` / `EventCallback<T>` for component events and check `if (Callback.HasDelegate) await Callback.InvokeAsync(...)` before invoking.

**Thread Safety in Services:**
- Singleton/scoped UI state services (`MessageService`, `NotificationService`, `ModalService`) synchronize mutable collections and `CancellationTokenSource` timers with `lock (_itemLock)` and invoke callbacks outside locks (`src/TentoUI/Components/Feedback/IMessageService.cs:74-94`).

## Module Design

**Dependency Injection:**
- Expose registration via `IServiceCollection` extension methods in `src/TentoUI/DependencyInjection/ServiceCollectionExtensions.cs` (`AddTentoUI`) using `TryAddSingleton` for `TentoTheme` and `TryAddScoped` for `IModalService`, `IMessageService`, and `INotificationService`.

**Tailwind Integration:**
- Maintain `src/TentoUI/tailwind/` theme bridge and class manifest; regenerate the class manifest via `./scripts/generate-tentoui-classes.ps1` when adding or changing component utility classes.

---

*Convention analysis: 2026-11-25*
