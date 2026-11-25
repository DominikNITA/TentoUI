---
last_mapped_commit: 3c18e3eca954113d394150878c6817cb987fa765
last_mapped_at: 2026-11-25
---
# Codebase Structure

**Analysis Date:** 2026-11-25

## Directory Layout

```text
TentoUI/
├── .github/workflows/          # CI/CD pipelines (docs deploy, NuGet release)
├── .planning/                  # GSD planning and codebase analysis documents
├── .skills/                    # Shipped AI agent skills (components, design-system, tailwind-setup)
├── artifacts/                  # Locally built .nupkg / .snupkg packages
├── scripts/                    # PowerShell generators (Tailwind manifest, llms-full.txt, sample audio)
├── src/
│   ├── TentoUI/                # Core Razor Class Library (NuGet package)
│   │   ├── build/              # MSBuild targets synced into NuGet consumers
│   │   ├── Components/         # 75+ Blazor components organized by 6 UI categories
│   │   ├── Configuration/      # Theme, design token parser, cascading config provider, enums
│   │   ├── DependencyInjection/# IServiceCollection extension methods
│   │   ├── Extensibility/      # Base classes (TentoComponentBase, TentoInputBase) & builders
│   │   ├── tailwind/           # Tailwind v4 @theme bridge & precompiled class manifest
│   │   └── wwwroot/            # Static assets (tentoui.js, tentoui.min.css)
│   └── TentoUI.Docs/           # Blazor WebAssembly documentation & showcase site
│       ├── Components/         # Docs UI helpers (DemoCard, ApiTable, PropsPlayground, ThemeCustomizerDrawer)
│       ├── Layout/             # MainLayout, NavMenu, and scoped CSS
│       ├── Pages/              # Routable doc pages (Components/, Overview/, Showcase/)
│       ├── Properties/         # launchSettings.json
│       ├── Services/           # ComponentApiRegistry, VersionService
│       ├── Styles/             # Tailwind v4 entry stylesheet (app.tailwind.css)
│       └── wwwroot/            # Static web assets, compiled CSS, llms.txt, llms-full.txt
├── tests/
│   └── TentoUI.Tests/          # xUnit + bUnit + FluentAssertions test suite
│       ├── Accessibility/      # WCAG / ARIA contract & keyboard interaction stress tests
│       ├── Components/         # Feature, audit remediation, and docs renderer tests
│       ├── DataDisplay/        # Table, QRCode, DataDisplay component tests
│       ├── DataEntry/          # Form and input component tests
│       ├── Feedback/           # Modal, message, notification, drawer tests
│       ├── General/            # Button, icon, typography tests
│       ├── Layout/             # Grid, Flex, Space, Splitter tests
│       ├── Navigation/         # Menu, Tabs, Pagination, CommandPalette tests
│       ├── Stress/             # High-volume / edge-case rendering tests
│       └── Theming/            # TentoTheme, DesignTokensParser, TentoConfigProvider tests
├── README.md                   # Project overview & consumer setup guide
└── TentoUI.slnx                # .NET solution file
```

## Directory Purposes

**`src/TentoUI/Components/`:**
- Purpose: Contains all public Blazor UI components grouped by functional domain.
- Contains: `.razor` component files, `.cs` enums/options/models, and service interfaces/implementations.
- Subdirectories:
  - `DataDisplay/` (56 files): `Calendar/`, `Carousel/`, `Chat/`, `CodeBlock/`, `DiffViewer/`, `Gauge/`, `Image/`, `Kanban/`, `Media/`, `QRCode/`, `Segmented/`, `Sparkline/`, `Table/`, `Tree/`, `Watermark/`, plus flat components (`Accordion`, `Avatar`, `Badge`, `Card`, `Descriptions`, `Empty`, `List`, `Statistic`, `Tag`, `Timeline`).
  - `DataEntry/` (54 files): `Cascader/`, `CronBuilder/`, `FilterBuilder/`, `FormWizard/`, `MarkdownEditor/`, `SignaturePad/`, `StepperForm/`, `Transfer/`, `TreeSelect/`, `Upload/`, plus core form controls (`AutoComplete`, `Checkbox`, `ColorPicker`, `DatePicker`, `DateRangePicker`, `Form`, `FormItem`, `Input`, `InputNumber`, `InputOTP`, `Radio`, `Rate`, `Select`, `Slider`, `Switch`, `TimePicker`).
  - `Feedback/` (23 files): `Tour/`, `Alert`, `Drawer`, `MessageHost`, `Modal`, `ModalHost`, `NotificationHost`, `Popconfirm`, `Progress`, `Result`, `Skeleton`, `Spin`, `Tooltip`, and `IModalService`/`IMessageService`/`INotificationService`.
  - `General/` (19 files): `Button/`, `Divider/`, `FloatButton/`, `Icons/` (`Icon.razor`, `IconNames.cs`, `LucideIcons.cs`), `Kbd/`, `Typography/`.
  - `Layout/` (16 files): `Flex/`, `Grid/`, `Space/`, `Splitter/`.
  - `Navigation/` (24 files): `Anchor/`, `Breadcrumb/`, `CommandPalette/`, `ContextMenu/`, `Dropdown/`, `Menu/`, `Pagination/`, `Steps/`, `Tabs/`.

**`src/TentoUI/Configuration/`:**
- Purpose: Global theming, runtime token generation, and cascading configuration.
- Key files: `TentoConfigProvider.razor`, `TentoConfigContext.cs`, `TentoTheme.cs`, `DesignTokensParser.cs`, `ComponentSize.cs`, `ComponentStatus.cs`, `Direction.cs`, `Align.cs`, `BadgeStatus.cs`.

**`src/TentoUI/Extensibility/`:**
- Purpose: Base abstractions and utility builders for component authors and consumers extending TentoUI.
- Key files: `TentoComponentBase.cs`, `TentoInputBase.cs`, `CssBuilder.cs`, `StyleBuilder.cs`, `SinceAttribute.cs`.

**`src/TentoUI/tailwind/` & `src/TentoUI/build/`:**
- Purpose: Bridges TentoUI's runtime `--tento-*` tokens into Tailwind CSS v4 and distributes assets via NuGet MSBuild targets.
- Key files: `src/TentoUI/tailwind/tentoui.theme.css`, `src/TentoUI/tailwind/tentoui.classes.txt`, `src/TentoUI/build/TentoUI.targets`.

**`src/TentoUI.Docs/`:**
- Purpose: Blazor WebAssembly documentation site and interactive component playground.
- Key files: `src/TentoUI.Docs/Program.cs`, `src/TentoUI.Docs/App.razor`, `src/TentoUI.Docs/Layout/MainLayout.razor`, `src/TentoUI.Docs/Services/ComponentApiRegistry.cs`, `src/TentoUI.Docs/Styles/app.tailwind.css`.

**`tests/TentoUI.Tests/`:**
- Purpose: Unit, component, accessibility, and theming verification using bUnit and xUnit.
- Key files: `tests/TentoUI.Tests/TentoUI.Tests.csproj`, `tests/TentoUI.Tests/Usings.cs`, `tests/TentoUI.Tests/Accessibility/A11yContractTests.cs`.

## Key File Locations

**Entry Points:**
- `src/TentoUI/DependencyInjection/ServiceCollectionExtensions.cs`: `AddTentoUI()` DI registration.
- `src/TentoUI.Docs/Program.cs`: Blazor WebAssembly docs host startup.
- `src/TentoUI.Docs/wwwroot/index.html`: Browser HTML shell loading `_content/TentoUI/tentoui.min.css` and `_content/TentoUI/tentoui.js`.

**Configuration:**
- `TentoUI.slnx`: Solution file referencing `TentoUI`, `TentoUI.Docs`, and `TentoUI.Tests`.
- `src/TentoUI/TentoUI.csproj`: Library metadata, NuGet pack rules, `net10.0` target.
- `src/TentoUI/build/TentoUI.targets`: MSBuild `TentoUISyncTailwindAssets` and `TentoUIInstallSkills` targets.
- `src/TentoUI.Docs/Styles/app.tailwind.css`: Tailwind v4 CSS entry importing `tentoui.theme.css` and scanning `tentoui.classes.txt`.

**Core Logic:**
- `src/TentoUI/Configuration/TentoConfigProvider.razor`: Root cascading provider and dark mode/CSS variable emitter.
- `src/TentoUI/Configuration/TentoTheme.cs`: Theme token definitions and `color-mix` CSS variable generator.
- `src/TentoUI/Extensibility/TentoComponentBase.cs`: Standard component base class.
- `src/TentoUI/Extensibility/TentoInputBase.cs`: Form-aware input base class.
- `src/TentoUI/wwwroot/tentoui.js`: Core JS interop (`tentoModal`, `tentoClipboard`, `tentoTour`, `tentoAudio`, `tentoCommandPalette`, `tentoToc`, `tentoTheme`).

**Testing:**
- `tests/TentoUI.Tests/TentoUI.Tests.csproj`: Test project configuration (`bunit`, `xunit`, `FluentAssertions`).
- `tests/TentoUI.Tests/Accessibility/`: Accessibility contract and interaction stress tests.
- `tests/TentoUI.Tests/Theming/`: Theme and token parser tests.

## Naming Conventions

**Files:**
- Razor components: PascalCase matching component name (`Button.razor`, `ModalHost.razor`, `DataGridVirtual.razor`).
- Companion enums/models/options: `<Component>Enums.cs`, `<Component>Models.cs`, `<Component>Options.cs`, or `<Component>Context.cs` (e.g., `InputEnums.cs`, `DrawerEnums.cs`, `FormContext.cs`).
- Service interfaces and implementations: `I<Name>Service.cs` (often co-located with the implementation class, e.g., `IModalService.cs` defines both `IModalService` and `ModalService`).
- Test files: `<FeatureOrCategory>Tests.cs` (e.g., `FormAndInputTests.cs`, `A11yContractTests.cs`).

**Directories:**
- Component categories and multi-file components: PascalCase (`Components/DataDisplay/DataGridVirtual/`, `Components/General/Button/`).
- Infrastructure folders: PascalCase (`DependencyInjection/`, `Configuration/`, `Extensibility/`).
- Web/build asset folders: lowercase (`build/`, `tailwind/`, `wwwroot/`, `scripts/`).

## Where to Add New Code

**New UI Component:**
- Primary code: `src/TentoUI/Components/<Category>/<ComponentName>/<ComponentName>.razor` (or directly in `Components/<Category>/` for single-file primitives); declare `@namespace TentoUI` and inherit `TentoComponentBase` or `TentoInputBase<TValue>`.
- Companion types: `src/TentoUI/Components/<Category>/<ComponentName>/<ComponentName>Enums.cs` (or `Models.cs`).
- Tailwind manifest update: Run `scripts/generate-tentoui-classes.ps1` so new utility classes are added to `src/TentoUI/tailwind/tentoui.classes.txt`.
- Documentation page: `src/TentoUI.Docs/Pages/Components/<ComponentName>Page.razor` and register navigation/API metadata in `src/TentoUI.Docs/Layout/NavMenu.razor` and `src/TentoUI.Docs/Services/ComponentApiRegistry.cs`.
- Tests: `tests/TentoUI.Tests/<Category>/<ComponentName>Tests.cs` (plus accessibility assertions in `tests/TentoUI.Tests/Accessibility/` if interactive).

**New Theme Token or Configuration Option:**
- Model & CSS emission: `src/TentoUI/Configuration/TentoTheme.cs` and `src/TentoUI/Configuration/DesignTokensParser.cs`.
- Tailwind mapping: `src/TentoUI/tailwind/tentoui.theme.css`.
- Tests: `tests/TentoUI.Tests/Theming/`.

**New JS Interop Behavior:**
- Implementation: Add a namespaced object (`const tento<Feature> = { ... }`) in `src/TentoUI/wwwroot/tentoui.js`.

## Special Directories

**`.skills/`:**
- Purpose: Shipped AI agent skill guides (`tentoui-components`, `tentoui-design-system`, `tentoui-tailwind-setup`) packed into the NuGet package and consumed by `scripts/generate-llms-txt.ps1`.
- Generated: No
- Committed: Yes

**`artifacts/`:**
- Purpose: Holds locally packed `.nupkg` and `.snupkg` NuGet artifacts.
- Generated: Yes (`dotnet pack`)
- Committed: Yes (selected release packages)

**`scripts/`:**
- Purpose: Developer maintenance scripts for regenerating `tentoui.classes.txt`, `llms-full.txt`, and sample audio assets.
- Generated: No
- Committed: Yes

**`bin/`, `obj/`, `src/TentoUI.Docs/node_modules/`:**
- Purpose: Build outputs and Tailwind CLI npm dependencies.
- Generated: Yes
- Committed: No (excluded via `.gitignore`)

---

*Structure analysis: 2026-11-25*
