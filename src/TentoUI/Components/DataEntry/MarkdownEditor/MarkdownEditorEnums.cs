namespace TentoUI;

/// <summary>
/// Specifies the display and editing mode of a MarkdownEditor component.
/// </summary>
[Since("1.0.0")]
public enum MarkdownEditorMode
{
    /// <summary>Displays only the raw markdown editor.</summary>
    Write,
    /// <summary>Displays only the rendered markdown preview.</summary>
    Preview,
    /// <summary>Displays the editor and rendered preview side by side.</summary>
    Split
}
