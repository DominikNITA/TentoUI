namespace TentoUI;

/// <summary>
/// Defines validation and feedback status states for form and display components.
/// </summary>
public enum ComponentStatus
{
    /// <summary>No special validation status.</summary>
    None,
    /// <summary>Validation succeeded.</summary>
    Success,
    /// <summary>Validation produced a warning.</summary>
    Warning,
    /// <summary>Validation failed with an error.</summary>
    Error,
    /// <summary>Validation is currently in progress.</summary>
    Validating
}
