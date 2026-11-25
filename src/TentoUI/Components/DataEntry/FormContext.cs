using Microsoft.AspNetCore.Components.Forms;

namespace TentoUI;

/// <summary>
/// Specifies the label and control arrangement for <see cref="Form"/>.
/// </summary>
public enum FormLayout
{
    /// <summary>Labels and controls are placed side by side.</summary>
    Horizontal,
    /// <summary>Labels are stacked above controls.</summary>
    Vertical,
    /// <summary>Form items are laid out inline on a single row.</summary>
    Inline
}

/// <summary>
/// Cascading state shared by a <see cref="Form"/> with its child <see cref="FormItem"/> and input components.
/// </summary>
public class FormContext
{
    /// <summary>Gets or sets the Blazor <see cref="Microsoft.AspNetCore.Components.Forms.EditContext"/> associated with the form.</summary>
    public EditContext? EditContext { get; set; }

    /// <summary>Gets or sets the form layout mode.</summary>
    public FormLayout Layout { get; set; } = FormLayout.Horizontal;

    /// <summary>Gets or sets the default CSS classes applied to form item label columns.</summary>
    public string? LabelColClass { get; set; } = "w-full sm:w-1/4 sm:text-right pr-4";

    /// <summary>Gets or sets the default CSS classes applied to form item control wrapper columns.</summary>
    public string? WrapperColClass { get; set; } = "w-full sm:w-3/4";

    /// <summary>Gets or sets whether all inputs within the form are disabled.</summary>
    public bool Disabled { get; set; }
}

/// <summary>
/// Cascading state provided by a <see cref="FormItem"/> to its nested input control.
/// </summary>
public class FormItemContext
{
    /// <summary>Gets or sets the HTML element identifier linking the label and control.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Gets or sets the form item label text.</summary>
    public string? Label { get; set; }

    /// <summary>Gets or sets the validation status for the form item.</summary>
    public ComponentStatus ValidateStatus { get; set; } = ComponentStatus.None;
}
