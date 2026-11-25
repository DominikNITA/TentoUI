namespace TentoUI;

/// <summary>Specifies the change type of a line in a diff view.</summary>
[Since("1.0.0")]
public enum DiffLineType
{
    /// <summary>Line is unchanged between old and new content.</summary>
    Unchanged,
    /// <summary>Line was added in the new content.</summary>
    Added,
    /// <summary>Line was removed from the old content.</summary>
    Removed
}

/// <summary>Represents a single line entry in a diff comparison.</summary>
/// <param name="Type">The change type of the diff line.</param>
/// <param name="OldLineNumber">The line number in the original content, if applicable.</param>
/// <param name="NewLineNumber">The line number in the updated content, if applicable.</param>
/// <param name="OldContent">The original line text, if applicable.</param>
/// <param name="NewContent">The updated line text, if applicable.</param>
[Since("1.0.0")]
public sealed record DiffLine(
    DiffLineType Type,
    int? OldLineNumber,
    int? NewLineNumber,
    string? OldContent,
    string? NewContent);
