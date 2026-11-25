namespace TentoUI;

/// <summary>
/// Represents a mentionable suggestion item for <see cref="Mentions"/>.
/// </summary>
/// <param name="Value">The mention value inserted into the text.</param>
/// <param name="Label">Optional display label shown in the suggestion list.</param>
/// <param name="Avatar">Optional avatar image URL or text.</param>
/// <param name="Description">Optional secondary description text.</param>
/// <param name="Disabled">Whether the mention option is disabled.</param>
public record MentionOption(
    string Value,
    string? Label = null,
    string? Avatar = null,
    string? Description = null,
    bool Disabled = false)
{
    /// <summary>Gets <see cref="Label"/> when provided; otherwise <see cref="Value"/>.</summary>
    public string EffectiveLabel => string.IsNullOrWhiteSpace(Label) ? Value : Label;
}
