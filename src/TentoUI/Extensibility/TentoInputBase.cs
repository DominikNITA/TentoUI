using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using TentoUI;
using TentoUI.Configuration;

namespace TentoUI.Extensibility;

/// <summary>
/// Base class for TentoUI form input components integrating Blazor <see cref="InputBase{TValue}"/> with <see cref="FormContext"/> and <see cref="FormItemContext"/>.
/// </summary>
/// <typeparam name="TValue">The type of the bound input value.</typeparam>
public abstract class TentoInputBase<TValue> : InputBase<TValue>
{
    /// <summary>Gets or sets an explicit DOM element identifier for the input.</summary>
    [Parameter] public string? Id { get; set; }
    /// <summary>Gets or sets additional CSS classes applied to the input element.</summary>
    [Parameter] public string? Class { get; set; }
    /// <summary>Gets or sets inline CSS styles applied to the input element.</summary>
    [Parameter] public string? Style { get; set; }
    /// <summary>Gets or sets an explicit size override for the input.</summary>
    [Parameter] public ComponentSize? Size { get; set; }
    /// <summary>Gets or sets a value indicating whether the input is disabled.</summary>
    [Parameter] public bool Disabled { get; set; }
    /// <summary>Gets or sets a value indicating whether the input is read-only.</summary>
    [Parameter] public bool ReadOnly { get; set; }
    /// <summary>Gets or sets the explicit validation status override for the input.</summary>
    [Parameter] public ComponentStatus Status { get; set; } = ComponentStatus.None;

    /// <summary>Gets or sets the cascaded TentoUI configuration context.</summary>
    [CascadingParameter] public TentoConfigContext? ConfigContext { get; set; }
    /// <summary>Gets or sets the cascaded parent form context.</summary>
    [CascadingParameter] public FormContext? FormContext { get; set; }
    /// <summary>Gets or sets the cascaded parent form item context.</summary>
    [CascadingParameter] public FormItemContext? FormItemContext { get; set; }

    /// <summary>Gets or sets the synchronized DOM element identifier.</summary>
    protected string ElementId { get; set; } = string.Empty;
    /// <summary>Gets a value indicating whether the input is disabled directly or by its parent <see cref="FormContext"/>.</summary>
    protected bool IsDisabled => Disabled || (FormContext?.Disabled ?? false);

    /// <summary>
    /// Resolves the effective <see cref="ComponentSize"/> from an explicit size or the cascaded configuration context.
    /// </summary>
    /// <param name="explicitSize">Optional explicit size parameter value.</param>
    /// <returns>The resolved <see cref="ComponentSize"/>.</returns>
    protected ComponentSize ResolvedSize(ComponentSize? explicitSize) =>
        explicitSize ?? ConfigContext?.ComponentSize ?? ComponentSize.Middle;

    /// <inheritdoc />
    public override Task SetParametersAsync(ParameterView parameters)
    {
        if (parameters.TryGetValue<FormItemContext>(nameof(FormItemContext), out var formItemCtx))
        {
            FormItemContext = formItemCtx;
        }
        if (parameters.TryGetValue<FormContext>(nameof(FormContext), out var formCtx))
        {
            FormContext = formCtx;
        }
        if (parameters.TryGetValue<TentoConfigContext>(nameof(ConfigContext), out var configCtx))
        {
            ConfigContext = configCtx;
        }

        if (parameters.TryGetValue<Expression<Func<TValue>>>(nameof(ValueExpression), out var expr) && expr != null)
        {
            return base.SetParametersAsync(parameters);
        }

        var dict = new Dictionary<string, object?>();
        foreach (var param in parameters)
        {
            dict[param.Name] = param.Value;
        }

        dict[nameof(ValueExpression)] = (Expression<Func<TValue>>)(() => Value!);
        dict.Remove(nameof(FormItemContext));
        dict.Remove(nameof(FormContext));
        dict.Remove(nameof(ConfigContext));

        return base.SetParametersAsync(ParameterView.FromDictionary(dict!));
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        SyncElementId();
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        SyncElementId();
    }

    private void SyncElementId()
    {
        if (!string.IsNullOrEmpty(Id))
        {
            ElementId = Id;
        }
        else if (FormItemContext != null && !string.IsNullOrEmpty(FormItemContext.Id))
        {
            ElementId = FormItemContext.Id;
        }
        else if (string.IsNullOrEmpty(ElementId))
        {
            ElementId = $"tento-input-{Guid.NewGuid():N}";
        }

        if (FormItemContext != null && string.IsNullOrEmpty(FormItemContext.Id))
        {
            FormItemContext.Id = ElementId;
        }
    }

    /// <summary>Gets the effective validation status from <see cref="Status"/>, <see cref="InputBase{TValue}.EditContext"/>, or <see cref="FormItemContext"/>.</summary>
    protected ComponentStatus EffectiveStatus
    {
        get
        {
            if (Status != ComponentStatus.None) return Status;
            if (EditContext != null && FieldIdentifier.FieldName != null)
            {
                var messages = EditContext.GetValidationMessages(FieldIdentifier);
                if (messages.Any()) return ComponentStatus.Error;
            }
            return FormItemContext?.ValidateStatus ?? ComponentStatus.None;
        }
    }

    /// <summary>
    /// Returns the Tailwind border and focus-ring classes corresponding to <see cref="EffectiveStatus"/>.
    /// </summary>
    /// <returns>A space-delimited CSS class string for the current validation status.</returns>
    protected string GetStatusBorderClass() => EffectiveStatus switch
    {
        ComponentStatus.Error => "border-red-500 focus:border-red-500 focus:ring-red-500/20 text-red-900 placeholder-red-300",
        ComponentStatus.Warning => "border-amber-500 focus:border-amber-500 focus:ring-amber-500/20 text-amber-900",
        ComponentStatus.Success => "border-emerald-500 focus:border-emerald-500 focus:ring-emerald-500/20",
        _ => "border-slate-300 dark:border-slate-600 focus:border-primary-500 focus:ring-primary-500/20"
    };
}
