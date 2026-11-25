namespace TentoUI;

/// <summary>
/// Dark theme color variants and overrides.
/// </summary>
public class DarkThemeOptions
{
    /// <summary>Gets or sets the dark mode application background color.</summary>
    public string? AppBgColor { get; set; }
    /// <summary>Gets or sets the dark mode surface background color.</summary>
    public string? SurfaceBgColor { get; set; }
    /// <summary>Gets or sets the dark mode subtle background color.</summary>
    public string? SubtleBgColor { get; set; }
    /// <summary>Gets or sets the dark mode base text color.</summary>
    public string? BaseTextColor { get; set; }
    /// <summary>Gets or sets the dark mode muted text color.</summary>
    public string? MutedTextColor { get; set; }
    /// <summary>Gets or sets the dark mode base border color.</summary>
    public string? BaseBorderColor { get; set; }

    /// <summary>Gets or sets the dark mode primary accent color.</summary>
    public string? PrimaryColor { get; set; }
    /// <summary>Gets or sets the dark mode primary hover color.</summary>
    public string? PrimaryHoverColor { get; set; }
    /// <summary>Gets or sets the dark mode success semantic color.</summary>
    public string? SuccessColor { get; set; }
    /// <summary>Gets or sets the dark mode warning semantic color.</summary>
    public string? WarningColor { get; set; }
    /// <summary>Gets or sets the dark mode error semantic color.</summary>
    public string? ErrorColor { get; set; }
    /// <summary>Gets or sets the dark mode informational semantic color.</summary>
    public string? InfoColor { get; set; }

    /// <summary>Gets or sets custom CSS variable overrides applied in dark mode.</summary>
    public Dictionary<string, string> CustomTokens { get; set; } = new();
}

/// <summary>
/// Semantic design token configuration for TentoUI light and dark themes.
/// </summary>
public class TentoTheme
{
    private string _primaryColor = "#a855f7";
    private string? _primaryHoverColor;

    // Light / Default Colors
    /// <summary>Gets or sets the light mode application background color.</summary>
    public string AppBgColor { get; set; } = "#f8fafc";
    /// <summary>Gets or sets the light mode surface background color.</summary>
    public string SurfaceBgColor { get; set; } = "#ffffff";
    /// <summary>Gets or sets the light mode subtle background color.</summary>
    public string SubtleBgColor { get; set; } = "#f1f5f9";
    /// <summary>Gets or sets the light mode base text color.</summary>
    public string BaseTextColor { get; set; } = "#0f172a";
    /// <summary>Gets or sets the light mode muted text color.</summary>
    public string MutedTextColor { get; set; } = "#64748b";
    /// <summary>Gets or sets the light mode base border color.</summary>
    public string BaseBorderColor { get; set; } = "#e2e8f0";

    /// <summary>Gets or sets the primary brand color.</summary>
    public string PrimaryColor { get => _primaryColor; set => _primaryColor = value; }
    /// <summary>Gets or sets the primary brand color (alias for <see cref="PrimaryColor"/>).</summary>
    public string ColorPrimary { get => PrimaryColor; set => PrimaryColor = value; }

    /// <summary>Gets or sets the primary hover color, defaulting to a darkened shade of <see cref="PrimaryColor"/>.</summary>
    public string PrimaryHoverColor
    {
        get => _primaryHoverColor ?? (PrimaryColor == "#a855f7" ? "#9333ea" : $"color-mix(in srgb, {PrimaryColor} 88%, black)");
        set => _primaryHoverColor = value;
    }

    /// <summary>Gets or sets the success semantic color.</summary>
    public string SuccessColor { get; set; } = "#10b981";
    /// <summary>Gets or sets the warning semantic color.</summary>
    public string WarningColor { get; set; } = "#f59e0b";
    /// <summary>Gets or sets the error semantic color.</summary>
    public string ErrorColor { get; set; } = "#ef4444";
    /// <summary>Gets or sets the informational semantic color.</summary>
    public string InfoColor { get; set; } = "#0ea5e9";
    /// <summary>Gets or sets the default border radius CSS value.</summary>
    public string BorderRadius { get; set; } = "0.375rem";
    /// <summary>Gets or sets an optional custom font family CSS value.</summary>
    public string? FontFamily { get; set; }
    /// <summary>Gets or sets a value indicating whether dark mode is enabled by default.</summary>
    public bool DarkMode { get; set; } = false;
    /// <summary>Gets or sets custom CSS variable overrides.</summary>
    public Dictionary<string, string> CustomTokens { get; set; } = new();

    // Dark Theme Options
    /// <summary>Gets or sets the dark mode color overrides.</summary>
    public DarkThemeOptions Dark { get; set; } = new();

    // Direct property shortcuts for dark variants
    /// <summary>Gets or sets the dark mode application background color shortcut.</summary>
    public string? DarkAppBgColor { get => Dark.AppBgColor; set => Dark.AppBgColor = value; }
    /// <summary>Gets or sets the dark mode surface background color shortcut.</summary>
    public string? DarkSurfaceBgColor { get => Dark.SurfaceBgColor; set => Dark.SurfaceBgColor = value; }
    /// <summary>Gets or sets the dark mode subtle background color shortcut.</summary>
    public string? DarkSubtleBgColor { get => Dark.SubtleBgColor; set => Dark.SubtleBgColor = value; }
    /// <summary>Gets or sets the dark mode base text color shortcut.</summary>
    public string? DarkBaseTextColor { get => Dark.BaseTextColor; set => Dark.BaseTextColor = value; }
    /// <summary>Gets or sets the dark mode muted text color shortcut.</summary>
    public string? DarkMutedTextColor { get => Dark.MutedTextColor; set => Dark.MutedTextColor = value; }
    /// <summary>Gets or sets the dark mode base border color shortcut.</summary>
    public string? DarkBaseBorderColor { get => Dark.BaseBorderColor; set => Dark.BaseBorderColor = value; }
    /// <summary>Gets or sets the dark mode primary color shortcut.</summary>
    public string? DarkPrimaryColor { get => Dark.PrimaryColor; set => Dark.PrimaryColor = value; }
    /// <summary>Gets or sets the dark mode primary hover color shortcut.</summary>
    public string? DarkPrimaryHoverColor { get => Dark.PrimaryHoverColor; set => Dark.PrimaryHoverColor = value; }
    /// <summary>Gets or sets the dark mode success color shortcut.</summary>
    public string? DarkSuccessColor { get => Dark.SuccessColor; set => Dark.SuccessColor = value; }
    /// <summary>Gets or sets the dark mode warning color shortcut.</summary>
    public string? DarkWarningColor { get => Dark.WarningColor; set => Dark.WarningColor = value; }
    /// <summary>Gets or sets the dark mode error color shortcut.</summary>
    public string? DarkErrorColor { get => Dark.ErrorColor; set => Dark.ErrorColor = value; }
    /// <summary>Gets or sets the dark mode info color shortcut.</summary>
    public string? DarkInfoColor { get => Dark.InfoColor; set => Dark.InfoColor = value; }

    /// <summary>
    /// Creates a <see cref="TentoTheme"/> by parsing Design.md markdown or YAML frontmatter.
    /// </summary>
    /// <param name="markdown">The Design.md markdown or YAML content.</param>
    /// <returns>A configured <see cref="TentoTheme"/> instance.</returns>
    public static TentoTheme FromDesignMarkdown(string markdown) => DesignTokensParser.Parse(markdown).ToTentoTheme();

    /// <summary>
    /// Converts the theme tokens into an inline CSS custom property declaration string.
    /// </summary>
    /// <returns>A semicolon-delimited CSS custom property string.</returns>
    public string ToStyleString() => ToCssStyle();

    /// <summary>
    /// Converts the theme tokens into an inline CSS custom property declaration string for the specified mode.
    /// </summary>
    /// <param name="darkMode">Optional override for dark mode; uses <see cref="DarkMode"/> when omitted.</param>
    /// <returns>A semicolon-delimited CSS custom property string.</returns>
    public string ToCssStyle(bool? darkMode = null)
    {
        var isDark = darkMode ?? DarkMode;
        var sb = new System.Text.StringBuilder();

        if (isDark)
        {
            sb.Append($"--tento-bg-app: {Dark.AppBgColor ?? "#090d16"}; ");
            sb.Append($"--tento-bg-surface: {Dark.SurfaceBgColor ?? "#111827"}; ");
            sb.Append($"--tento-bg-subtle: {Dark.SubtleBgColor ?? "#1f2937"}; ");
            sb.Append($"--tento-text-base: {Dark.BaseTextColor ?? "#f9fafb"}; ");
            sb.Append($"--tento-text-muted: {Dark.MutedTextColor ?? "#9ca3af"}; ");
            sb.Append($"--tento-text-inverse: {Dark.BaseTextColor ?? "#111827"}; ");
            sb.Append($"--tento-border-base: {Dark.BaseBorderColor ?? "#1f2937"}; ");

            var primary = Dark.PrimaryColor ?? PrimaryColor;
            var primaryHover = Dark.PrimaryHoverColor
                ?? (!string.IsNullOrWhiteSpace(_primaryHoverColor)
                    ? _primaryHoverColor
                    : (primary == "#a855f7" ? "#9333ea" : $"color-mix(in srgb, {primary} 88%, black)"));
            var success = Dark.SuccessColor ?? SuccessColor;
            var warning = Dark.WarningColor ?? WarningColor;
            var error = Dark.ErrorColor ?? ErrorColor;
            var info = Dark.InfoColor ?? InfoColor;

            if (!string.IsNullOrWhiteSpace(primary))
            {
                sb.Append($"--tento-primary-50: color-mix(in srgb, {primary} 12%, white); ");
                sb.Append($"--tento-primary-100: color-mix(in srgb, {primary} 22%, white); ");
                sb.Append($"--tento-primary-200: color-mix(in srgb, {primary} 38%, white); ");
                sb.Append($"--tento-primary-300: color-mix(in srgb, {primary} 58%, white); ");
                sb.Append($"--tento-primary-400: color-mix(in srgb, {primary} 78%, white); ");
                sb.Append($"--tento-primary-500: {primary}; ");
                sb.Append($"--tento-primary-700: color-mix(in srgb, {primary} 78%, black); ");
                sb.Append($"--tento-primary-800: color-mix(in srgb, {primary} 62%, black); ");
                sb.Append($"--tento-primary-900: color-mix(in srgb, {primary} 48%, black); ");
                sb.Append($"--tento-primary-950: color-mix(in srgb, {primary} 30%, black); ");
            }
            if (!string.IsNullOrWhiteSpace(primaryHover))
                sb.Append($"--tento-primary-600: {primaryHover}; ");
            if (!string.IsNullOrWhiteSpace(success))
                sb.Append($"--tento-success: {success}; ");
            if (!string.IsNullOrWhiteSpace(warning))
                sb.Append($"--tento-warning: {warning}; ");
            if (!string.IsNullOrWhiteSpace(error))
                sb.Append($"--tento-error: {error}; ");
            if (!string.IsNullOrWhiteSpace(info))
                sb.Append($"--tento-info: {info}; ");
        }
        else
        {
            sb.Append($"--tento-bg-app: {AppBgColor}; ");
            sb.Append($"--tento-bg-surface: {SurfaceBgColor}; ");
            sb.Append($"--tento-bg-subtle: {SubtleBgColor}; ");
            sb.Append($"--tento-text-base: {BaseTextColor}; ");
            sb.Append($"--tento-text-muted: {MutedTextColor}; ");
            sb.Append($"--tento-border-base: {BaseBorderColor}; ");

            if (!string.IsNullOrWhiteSpace(PrimaryColor))
            {
                sb.Append($"--tento-primary-50: color-mix(in srgb, {PrimaryColor} 10%, white); ");
                sb.Append($"--tento-primary-100: color-mix(in srgb, {PrimaryColor} 20%, white); ");
                sb.Append($"--tento-primary-200: color-mix(in srgb, {PrimaryColor} 35%, white); ");
                sb.Append($"--tento-primary-300: color-mix(in srgb, {PrimaryColor} 55%, white); ");
                sb.Append($"--tento-primary-400: color-mix(in srgb, {PrimaryColor} 75%, white); ");
                sb.Append($"--tento-primary-500: {PrimaryColor}; ");
                sb.Append($"--tento-primary-700: color-mix(in srgb, {PrimaryColor} 78%, black); ");
                sb.Append($"--tento-primary-800: color-mix(in srgb, {PrimaryColor} 62%, black); ");
                sb.Append($"--tento-primary-900: color-mix(in srgb, {PrimaryColor} 48%, black); ");
                sb.Append($"--tento-primary-950: color-mix(in srgb, {PrimaryColor} 30%, black); ");
            }
            if (!string.IsNullOrWhiteSpace(PrimaryHoverColor))
                sb.Append($"--tento-primary-600: {PrimaryHoverColor}; ");
            if (!string.IsNullOrWhiteSpace(SuccessColor))
                sb.Append($"--tento-success: {SuccessColor}; ");
            if (!string.IsNullOrWhiteSpace(WarningColor))
                sb.Append($"--tento-warning: {WarningColor}; ");
            if (!string.IsNullOrWhiteSpace(ErrorColor))
                sb.Append($"--tento-error: {ErrorColor}; ");
            if (!string.IsNullOrWhiteSpace(InfoColor))
                sb.Append($"--tento-info: {InfoColor}; ");
        }

        if (!string.IsNullOrWhiteSpace(BorderRadius))
            sb.Append($"--tento-radius-md: {BorderRadius}; ");
        if (!string.IsNullOrWhiteSpace(FontFamily))
            sb.Append($"--tento-font-family: {FontFamily}; ");

        var tokens = isDark && Dark.CustomTokens.Count > 0
            ? MergeTokens(CustomTokens, Dark.CustomTokens)
            : CustomTokens;

        foreach (var (key, value) in tokens)
        {
            var tokenKey = key.StartsWith("--") ? key : $"--{key}";
            sb.Append($"{tokenKey}: {value}; ");
        }

        return sb.ToString().TrimEnd();
    }

    private static Dictionary<string, string> MergeTokens(Dictionary<string, string> baseTokens, Dictionary<string, string> darkTokens)
    {
        var merged = new Dictionary<string, string>(baseTokens, StringComparer.OrdinalIgnoreCase);
        foreach (var (k, v) in darkTokens)
        {
            merged[k] = v;
        }
        return merged;
    }
}
