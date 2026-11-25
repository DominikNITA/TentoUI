# Phase 2: Monolithic Component Refactoring - Pattern Map

**Mapped:** 2026-11-25
**Files analyzed:** 11
**Analogs found:** 11 / 11

## File Classification

| New/Modified File | Role | Data Flow | Closest Analog | Match Quality |
|-------------------|------|-----------|----------------|---------------|
| `src/TentoUI/Components/DataDisplay/Table/TableState.cs` | model / state engine | transform | `src/TentoUI/Components/DataDisplay/Table/TableEnums.cs` + `Table.razor` | exact |
| `src/TentoUI/Components/DataDisplay/Table/TableEnums.cs` | model / descriptor | transform | `src/TentoUI/Components/DataDisplay/Table/TableEnums.cs` | exact |
| `src/TentoUI/Components/DataDisplay/Table/Table.razor.cs` | component code-behind | event-driven | `src/TentoUI/Extensibility/TentoComponentBase.cs` + `Table.razor` | role-match |
| `src/TentoUI/Components/DataDisplay/Table/Table.razor` | component template | event-driven | `src/TentoUI/Components/DataDisplay/Table/Table.razor` | exact |
| `src/TentoUI.Docs/Components/MarkupParser.cs` | utility / parser | transform | `src/TentoUI/Configuration/DesignTokensParser.cs` | exact |
| `src/TentoUI.Docs/Components/MarkupComponentRegistry.cs` | service / registry | transform | `src/TentoUI.Docs/Services/ComponentApiRegistry.cs` | exact |
| `src/TentoUI.Docs/Components/MarkupDemoDefaults.cs` | utility / adapter | transform | `src/TentoUI.Docs/Components/TentoMarkupRenderer.cs` | exact |
| `src/TentoUI.Docs/Components/TentoMarkupRenderer.cs` | component | transform / event-driven | `src/TentoUI.Docs/Components/TentoMarkupRenderer.cs` | exact |
| `tests/TentoUI.Tests/DataDisplay/TableStateTests.cs` | test | transform | `tests/TentoUI.Tests/Theming/DesignTokensParserTests.cs` | exact |
| `tests/TentoUI.Tests/Components/MarkupParserTests.cs` | test | transform | `tests/TentoUI.Tests/Theming/DesignTokensParserTests.cs` | exact |
| `tests/TentoUI.Tests/Components/MarkupComponentRegistryTests.cs` | test | transform | `tests/TentoUI.Tests/Theming/DesignTokensParserTests.cs` | exact |

---

## Pattern Assignments

### `src/TentoUI/Components/DataDisplay/Table/TableState.cs` (model / state engine, transform)

**Analog:** `src/TentoUI/Components/DataDisplay/Table/TableEnums.cs` (pure C# models) + `src/TentoUI/Components/DataDisplay/Table/Table.razor` (state & pipeline extracted from lines 361–837)

**Namespace & Imports pattern** (`TableEnums.cs` lines 1–5):
```csharp
using System.Globalization;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;

namespace TentoUI;
```
> Note: `TableState.cs` must **not** import `Microsoft.AspNetCore.Components` so `TableState<TItem>` and `ITableColumnDescriptor<TItem>` remain 100% Blazor-independent (`REFAC-01`, `REFAC-02`).

**Core State & Descriptor Contract** (`Table.razor` lines 361–371):
```csharp
private readonly System.Collections.Generic.List<ColumnBase<TItem>> _columns = new();
private readonly Dictionary<string, string?> _columnFilters = new(StringComparer.OrdinalIgnoreCase);
private readonly HashSet<TItem> _expandedRows = new();
private ColumnBase<TItem>? _sortColumn;
private SortDirection _sortDirection = SortDirection.None;
```
Replace `ColumnBase<TItem>` references with `ITableColumnDescriptor<TItem>` inside `TableState<TItem>`.

**XML Documentation pattern** (`DesignTokensParser.cs` lines 6–9):
```csharp
/// <summary>
/// Parsed design tokens extracted from a Design.md or YAML frontmatter file.
/// </summary>
```
Apply `/// <summary>` to `ITableColumnDescriptor<TItem>` and public members of `TableState<TItem>` (preparing for Phase 3 `CS1591` enforcement).

---

### `src/TentoUI/Components/DataDisplay/Table/TableEnums.cs` (model / descriptor, transform)

**Analog:** `src/TentoUI/Components/DataDisplay/Table/TableEnums.cs` (self-modification, lines 69–175)

**Interface Implementation pattern** (`TableEnums.cs` lines 69–71, 111–154):
```csharp
public abstract class ColumnBase<TItem> : ComponentBase, ITableColumnDescriptor<TItem>, IDisposable
{
    ...
    public string EffectiveKey => !string.IsNullOrWhiteSpace(Key)
        ? Key!
        : (!string.IsNullOrWhiteSpace(Title) ? Title! : GetHashCode().ToString(CultureInfo.InvariantCulture));
    ...
    public virtual object? GetSortValue(TItem item) ...
    public virtual object? GetFilterValue(TItem item) ...
    public virtual bool MatchesFilter(TItem item, string? filterText) ...
}
```
All 11 members of `ITableColumnDescriptor<TItem>` already exist with matching signatures on `ColumnBase<TItem>`.

---

### `src/TentoUI/Components/DataDisplay/Table/Table.razor.cs` (component code-behind, event-driven)

**Analog:** `src/TentoUI/Extensibility/TentoComponentBase.cs` (lines 1–21) + `src/TentoUI/Components/DataDisplay/Table/Table.razor` (lines 325–410)

> Note: No other `.razor.cs` code-behind files currently exist in `src/TentoUI/Components/`; follow standard Blazor `public partial class Table<TItem> : TentoComponentBase` matching `@namespace TentoUI` and `@typeparam TItem`.

**Class & Namespace pattern** (`TentoComponentBase.cs` lines 1–8):
```csharp
using Microsoft.AspNetCore.Components;
using TentoUI.Configuration;
using TentoUI.Extensibility;

namespace TentoUI;

public partial class Table<TItem> : TentoComponentBase
{
```

**Parameter & Lifecycle pattern** (`Table.razor` lines 325–360):
```csharp
[Parameter] public RenderFragment? Columns { get; set; }
[Parameter] public RenderFragment? ChildContent { get; set; }
...
[Parameter] public int PageSize { get; set; } = 10;
[Parameter] public EventCallback<int> PageSizeChanged { get; set; }
...
[Parameter] public int PageIndex { get; set; } = 1;
[Parameter] public EventCallback<int> PageIndexChanged { get; set; }
```
Sync `[Parameter]` changes into `TableState<TItem>` inside `OnParametersSet()` with change-tracking (`_lastPageIndex` / `_lastPageSize`) so parent re-renders do not overwrite internal page resets.

**Internal Column Registration pattern** (`Table.razor` lines 373–407):
```csharp
internal void AddColumn(ColumnBase<TItem> column)
{
    if (!_columns.Contains(column))
    {
        _columns.Add(column);
        ...
        StateHasChanged();
    }
}
```
Delegate filter/sort state updates to `_state`, then call `StateHasChanged()`.

---

### `src/TentoUI/Components/DataDisplay/Table/Table.razor` (component template, event-driven)

**Analog:** `src/TentoUI/Components/DataDisplay/Table/Table.razor` (self-modification, lines 1–35, 200–295)

**Header & CascadingValue pattern** (`Table.razor` lines 1–16):
```razor
@namespace TentoUI
@typeparam TItem
@inherits TentoComponentBase

<CascadingValue Value="@this" IsFixed="true">
    <div class="hidden">
        @if (Columns != null)
        {
            @Columns
        }
        else
        {
            @ChildContent
        }
    </div>
</CascadingValue>
```

**Row Rendering & `@key` pattern** (`Table.razor` lines 209–210, 243–244, 278–285):
```razor
<tr @key="item"
    class="@ComputeRowClass(isSelected, currentRowNum)"
    @onclick="@(() => HandleRowClickAsync(item))">
...
@if (ExpandedRowTemplate != null && isExpanded)
{
    <tr @key="@((item, "expanded"))"
        class="tento-table-expanded-row bg-slate-50/70 dark:bg-slate-800/40">
        <td colspan="@TotalRenderedColumns" class="px-6 py-4">
            @ExpandedRowTemplate(item)
        </td>
    </tr>
}
```
Use `@key="item"` on primary data `<tr>` (both `@foreach` and `<Virtualize>`) and `@key="@((item, "expanded"))"` on expanded `<tr>` to prevent duplicate sibling key exceptions.

---

### `src/TentoUI.Docs/Components/MarkupParser.cs` (utility / parser, transform)

**Analog:** `src/TentoUI/Configuration/DesignTokensParser.cs` (lines 1–60) + `src/TentoUI.Docs/Components/TentoMarkupRenderer.cs` (lines 304–465)

**Stateless Parser Class & Namespace pattern** (`DesignTokensParser.cs` lines 1–49):
```csharp
using System.Text;
using System.Text.RegularExpressions;

namespace TentoUI.Docs.Components;

public static class MarkupParser
{
    public static List<MarkupNode> ParseNodes(string markup)
    {
        if (string.IsNullOrWhiteSpace(markup))
            return [];
        ...
    }
}
```

**Model Record / Node pattern** (`DesignTokensParser.cs` lines 9–32):
Keep `MarkupNode` in `namespace TentoUI.Docs.Components;` as a clean POCO with zero Blazor/`RenderTreeBuilder` dependencies.

---

### `src/TentoUI.Docs/Components/MarkupComponentRegistry.cs` (service / registry, transform)

**Analog:** `src/TentoUI.Docs/Services/ComponentApiRegistry.cs` (lines 12–37) + `src/TentoUI.Docs/Components/TentoMarkupRenderer.cs` (lines 32–89, 593–695)

**Static Assembly Scan & Cache pattern** (`ComponentApiRegistry.cs` lines 12–19, `TentoMarkupRenderer.cs` lines 32–89):
```csharp
using System.Globalization;
using System.Reflection;
using Microsoft.AspNetCore.Components;
using TentoUI;

namespace TentoUI.Docs.Components;

public static class MarkupComponentRegistry
{
    private static readonly Dictionary<string, Type> s_componentMap = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<Type, Dictionary<string, PropertyInfo>> s_parameterCache = new();
    ...
}
```

**Pure Attribute Coercion pattern** (extracted from `TentoMarkupRenderer.cs` lines 593–695):
```csharp
public static bool TryCoerceAttributeValue(Type propertyType, string rawVal, out object? value)
```
Handles `Nullable.GetUnderlyingType`, `string`, `bool`, `int`, `double`, `decimal`, `DateTime`, `DateOnly`, `TimeOnly`, `Enum` (using `MarkupParser.NormalizeEnumString`), and `object`. Leaves `RenderFragment` and `EventCallback` binding in `TentoMarkupRenderer`.

---

### `src/TentoUI.Docs/Components/MarkupDemoDefaults.cs` (utility / adapter, transform)

**Analog:** `src/TentoUI.Docs/Components/TentoMarkupRenderer.cs` (lines 700, 1550–1610)

**Defaults Adapter pattern** (`TentoMarkupRenderer.cs` lines 1557–1588):
```csharp
namespace TentoUI.Docs.Components;

internal static class MarkupDemoDefaults
{
    public static void ApplyDefaults(Type compType, MarkupNode node, RenderTreeBuilder builder, ref int seq)
    {
        ...
    }
}
```
Preserves all 54 component fallback cases and `node.Children` mutations (e.g., `ContextMenu`, `ImagePreviewGroup`) invoked immediately before `ChildContent` binding in `TentoMarkupRenderer`.

---

### `src/TentoUI.Docs/Components/TentoMarkupRenderer.cs` (component, transform / event-driven)

**Analog:** `src/TentoUI.Docs/Components/TentoMarkupRenderer.cs` (self-modification, lines 1–31, 580–715)

**Slim ComponentBase & DI Injection pattern** (`TentoMarkupRenderer.cs` lines 17–30):
```csharp
namespace TentoUI.Docs.Components;

public class TentoMarkupRenderer : ComponentBase
{
    [Inject] private IServiceProvider ServiceProvider { get; set; } = default!;

    private IMessageService? MessageService => ServiceProvider.GetService(typeof(IMessageService)) as IMessageService;
    private INotificationService? NotificationService => ServiceProvider.GetService(typeof(INotificationService)) as INotificationService;
    private IModalService? ModalService => ServiceProvider.GetService(typeof(IModalService)) as IModalService;

    [Parameter] public string? Markup { get; set; }
    [Parameter] public RenderFragment? Fallback { get; set; }

    public string? ParseError { get; private set; }
    private bool _overlayOpen;
```
Delegates parsing to `MarkupParser.ParseNodes`, type/parameter/coercion resolution to `MarkupComponentRegistry`, and sample fallbacks to `MarkupDemoDefaults.ApplyDefaults`.

---

### `tests/TentoUI.Tests/DataDisplay/TableStateTests.cs` (test, transform)

**Analog:** `tests/TentoUI.Tests/Theming/DesignTokensParserTests.cs` (lines 1–70)

**Pure xUnit Test Class pattern** (`DesignTokensParserTests.cs` lines 1–6, 49–55):
```csharp
using TentoUI;
using Xunit;

namespace TentoUI.Tests.DataDisplay;

public class TableStateTests
{
    [Fact]
    public void Filter_Resets_PageIndex_ToOne()
    {
        ...
    }
}
```
Does **not** inherit `TestContext` (`bunit`). Uses a private POCO implementing `ITableColumnDescriptor<TItem>`.

---

### `tests/TentoUI.Tests/Components/MarkupParserTests.cs` (test, transform)

**Analog:** `tests/TentoUI.Tests/Theming/DesignTokensParserTests.cs` (lines 1–70)

**Pure xUnit Test Class pattern** (`DesignTokensParserTests.cs` lines 1–6, 49–55):
```csharp
using TentoUI.Docs.Components;
using Xunit;

namespace TentoUI.Tests.Components;

public class MarkupParserTests
{
    [Fact]
    public void ParseNodes_Handles_LambdaAttributes_WithoutEarlyTermination()
    {
        ...
    }
}
```
Does **not** inherit `TestContext` or use `RenderTreeBuilder`.

---

### `tests/TentoUI.Tests/Components/MarkupComponentRegistryTests.cs` (test, transform)

**Analog:** `tests/TentoUI.Tests/Theming/DesignTokensParserTests.cs` (lines 1–70)

**Pure xUnit Test Class pattern** (`DesignTokensParserTests.cs` lines 1–6, 49–55):
```csharp
using TentoUI.Docs.Components;
using Xunit;

namespace TentoUI.Tests.Components;

public class MarkupComponentRegistryTests
{
    [Fact]
    public void TryResolveComponent_Resolves_ClosedGenericDefaults()
    {
        ...
    }
}
```
Does **not** inherit `TestContext` or use `RenderTreeBuilder`.

---

## Shared Patterns

### File-Scoped Namespaces & Nullability
**Source:** `src/TentoUI/Components/DataDisplay/Table/TableEnums.cs` (lines 1–5), `src/TentoUI/Configuration/DesignTokensParser.cs` (lines 1–4)
**Apply to:** All 11 new/modified C# files
- `TentoUI` library files (`TableState.cs`, `TableEnums.cs`, `Table.razor.cs`) use `namespace TentoUI;`.
- `TentoUI.Docs` files (`MarkupParser.cs`, `MarkupComponentRegistry.cs`, `MarkupDemoDefaults.cs`, `TentoMarkupRenderer.cs`) use `namespace TentoUI.Docs.Components;`.
- Test files use `namespace TentoUI.Tests.DataDisplay;` / `namespace TentoUI.Tests.Components;`.
- Private fields use `_camelCase` (`_columns`, `_expandedRows`), static fields use `s_camelCase` (`s_componentMap`, `s_parameterCache`).

### CSS & Style Composition
**Source:** `src/TentoUI/Extensibility/CssBuilder.cs`, `src/TentoUI/Extensibility/StyleBuilder.cs`
**Apply to:** `src/TentoUI/Components/DataDisplay/Table/Table.razor.cs`
- Compose conditional Tailwind utility classes via `CssBuilder` and inline styles via `StyleBuilder`; never concatenate raw hex colors in component markup.

### Pure xUnit Unit Testing (No `TestContext`)
**Source:** `tests/TentoUI.Tests/Theming/DesignTokensParserTests.cs` (lines 1–55)
**Apply to:** `TableStateTests.cs`, `MarkupParserTests.cs`, `MarkupComponentRegistryTests.cs`
- Plain `[Fact]` / `[Theory]` classes with xUnit `Assert.*` or `FluentAssertions` (`6.12.2`). No `Bunit.TestContext` inheritance or `RenderTreeBuilder` instantiation.

---

## No Analog Found

All 11 files have direct or role-matched analogs in the tracked codebase.

---

## Metadata

**Analog search scope:** `src/TentoUI/`, `src/TentoUI.Docs/`, `tests/TentoUI.Tests/`
**Files scanned:** 10 tracked source/test files verified via `git ls-files`
**Pattern extraction date:** 2026-11-25
