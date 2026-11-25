namespace TentoUI;

/// <summary>
/// Specifies the visual variant of a button.
/// </summary>
public enum ButtonType
{
    /// <summary>Standard outlined button.</summary>
    Default,

    /// <summary>High-emphasis primary action button.</summary>
    Primary,

    /// <summary>Button with a dashed border.</summary>
    Dashed,

    /// <summary>Borderless text-only button.</summary>
    Text,

    /// <summary>Button styled as a hyperlink.</summary>
    Link
}

/// <summary>
/// Specifies the corner radius shape of a button.
/// </summary>
public enum ButtonShape
{
    /// <summary>Standard rounded-rectangle button shape.</summary>
    Default,

    /// <summary>Circular button shape, typically used for icon-only buttons.</summary>
    Circle,

    /// <summary>Pill-shaped button with fully rounded ends.</summary>
    Round
}

/// <summary>
/// Specifies the native HTML <c>type</c> attribute of a button element.
/// </summary>
public enum ButtonHtmlType
{
    /// <summary>Standard clickable button (<c>type="button"</c>).</summary>
    Button,

    /// <summary>Form submission button (<c>type="submit"</c>).</summary>
    Submit,

    /// <summary>Form reset button (<c>type="reset"</c>).</summary>
    Reset
}

/// <summary>
/// Specifies where an icon is placed relative to the button label.
/// </summary>
public enum IconPosition
{
    /// <summary>Places the icon before the button label.</summary>
    Start,

    /// <summary>Places the icon after the button label.</summary>
    End
}
