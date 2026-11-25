using Microsoft.AspNetCore.Components;

namespace TentoUI;

/// <summary>
/// Specifies the completion state of an individual step in a <see cref="Steps"/> component.
/// </summary>
public enum StepStatus
{
    /// <summary>Step has not been started yet.</summary>
    Wait,
    /// <summary>Step is currently in progress.</summary>
    Process,
    /// <summary>Step has been completed.</summary>
    Finish,
    /// <summary>Step encountered an error.</summary>
    Error
}

/// <summary>
/// Specifies the layout direction of a <see cref="Steps"/> component.
/// </summary>
public enum StepsDirection
{
    /// <summary>Steps are arranged horizontally from left to right.</summary>
    Horizontal,
    /// <summary>Steps are arranged vertically from top to bottom.</summary>
    Vertical
}

/// <summary>
/// Describes a single step item rendered by <see cref="Steps"/>.
/// </summary>
public class StepItemInfo
{
    /// <summary>Gets or sets the primary step title.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the optional subtitle displayed next to the title.</summary>
    public string? SubTitle { get; set; }

    /// <summary>Gets or sets the descriptive text for the step.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the icon name for the step indicator.</summary>
    public string? Icon { get; set; }

    /// <summary>Gets or sets a custom icon render fragment for the step indicator.</summary>
    public RenderFragment? IconTemplate { get; set; }

    /// <summary>Gets or sets an explicit status override for this step.</summary>
    public StepStatus? Status { get; set; }

    /// <summary>Gets or sets a value indicating whether this step is disabled.</summary>
    public bool Disabled { get; set; }
}
