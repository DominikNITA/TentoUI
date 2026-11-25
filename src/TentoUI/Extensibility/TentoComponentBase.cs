using Microsoft.AspNetCore.Components;
using TentoUI.Configuration;

namespace TentoUI.Extensibility;

/// <summary>
/// Base class for TentoUI visual components providing configuration cascading, styling parameters, and attribute splatting.
/// </summary>
public abstract class TentoComponentBase : ComponentBase
{
    /// <summary>Gets or sets the cascaded TentoUI configuration context.</summary>
    [CascadingParameter] protected TentoConfigContext? ConfigContext { get; set; }

    /// <summary>Gets or sets additional CSS classes applied to the component root element.</summary>
    [Parameter] public string? Class { get; set; }
    /// <summary>Gets or sets inline CSS styles applied to the component root element.</summary>
    [Parameter] public string? Style { get; set; }
    /// <summary>Gets or sets unmatched HTML attributes splatted onto the component root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)] public Dictionary<string, object>? AdditionalAttributes { get; set; }

    /// <summary>Gets a unique DOM element identifier generated for this component instance.</summary>
    protected string ElementId { get; } = $"tento-{Guid.NewGuid():N}"[..14];
    /// <summary>Gets the active <see cref="TentoTheme"/> from <see cref="ConfigContext"/>, if present.</summary>
    protected TentoTheme? ResolvedTheme => ConfigContext?.Theme;
    /// <summary>Gets the effective <see cref="ComponentSize"/> resolved from <see cref="SizeOverride"/> and <see cref="ConfigContext"/>.</summary>
    protected ComponentSize CurrentSize => SizeOverride ?? ConfigContext?.ComponentSize ?? ComponentSize.Middle;
    /// <summary>Gets an optional component-level size override used by <see cref="CurrentSize"/>.</summary>
    protected virtual ComponentSize? SizeOverride => null;

    /// <summary>
    /// Resolves the effective <see cref="ComponentSize"/> from an explicit size or the cascaded configuration context.
    /// </summary>
    /// <param name="explicitSize">Optional explicit size parameter value.</param>
    /// <returns>The resolved <see cref="ComponentSize"/>.</returns>
    protected ComponentSize ResolvedSize(ComponentSize? explicitSize) =>
        explicitSize ?? ConfigContext?.ComponentSize ?? ComponentSize.Middle;
}
