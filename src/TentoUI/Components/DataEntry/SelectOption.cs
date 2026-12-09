using Microsoft.AspNetCore.Components;

namespace TentoUI;

internal interface ISelectOptionHost<TValue>
{
    void RegisterOption(SelectOption<TValue> option);
    void UnregisterOption(SelectOption<TValue> option);
}

/// <summary>
/// Declarative option item nested inside a <see cref="Select{TValue, TItem}"/> or <see cref="SimpleSelect{TValue}"/> component.
/// </summary>
/// <typeparam name="TValue">The bound value type of the option.</typeparam>
[Since("1.0.15")]
public class SelectOption<TValue> : ComponentBase, IDisposable
{
    [CascadingParameter] private ISelectOptionHost<TValue>? ParentSelect { get; set; }

    /// <summary>Gets or sets the option value emitted when selected.</summary>
    [Parameter] public TValue Value { get; set; } = default!;

    /// <summary>Gets or sets the display label shown for this option. Defaults to <see cref="Value"/> formatted as text.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>Gets or sets whether this option is disabled and cannot be selected.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Gets or sets optional custom markup rendered for this option inside the dropdown list.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        ParentSelect?.RegisterOption(this);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        ParentSelect?.UnregisterOption(this);
    }
}

/// <summary>
/// Convenience single-type-parameter <see cref="Select{TValue, TItem}"/> where the item type matches the bound value type
/// (for example, string lists, enums, or declarative <see cref="SelectOption{TValue}"/> children) so Blazor can infer
/// <typeparamref name="TValue"/> directly from <c>@bind-Value</c> without repeating <c>TItem</c>, <c>ValueProperty</c>, or <c>LabelProperty</c>.
/// </summary>
/// <typeparam name="TValue">The type of both the selectable items and the bound value.</typeparam>
[Since("1.0.15")]
public class SimpleSelect<TValue> : Select<TValue, TValue>
{
}

