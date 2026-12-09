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
    /// <summary>Gets or sets the dark mode inverse text color.</summary>
    public string? TextInverseColor { get; set; }
    /// <summary>Gets or sets the dark mode base border color.</summary>
    public string? BaseBorderColor { get; set; }
    /// <summary>Gets or sets the dark mode elevated surface background color.</summary>
    public string? ElevatedSurfaceBgColor { get; set; }
    /// <summary>Gets or sets the dark mode subtle border color.</summary>
    public string? SubtleBorderColor { get; set; }

    /// <summary>Gets or sets the dark mode extra-small shadow value.</summary>
    public string? ShadowXs { get; set; }
    /// <summary>Gets or sets the dark mode small shadow value.</summary>
    public string? ShadowSm { get; set; }
    /// <summary>Gets or sets the dark mode medium shadow value.</summary>
    public string? ShadowMd { get; set; }
    /// <summary>Gets or sets the dark mode large shadow value.</summary>
    public string? ShadowLg { get; set; }

    /// <summary>Gets or sets the dark mode primary accent color.</summary>
    public string? PrimaryColor { get; set; }
    /// <summary>Gets or sets the dark mode foreground color used on primary-colored fills.</summary>
    [Since("1.0.15")]
    public string? OnPrimaryColor { get; set; }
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
    private static readonly TentoTheme DefaultBaseline = new();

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
    /// <summary>Gets or sets the light mode elevated surface background color.</summary>
    public string ElevatedSurfaceBgColor { get; set; } = "#ffffff";
    /// <summary>Gets or sets the light mode subtle border color.</summary>
    public string SubtleBorderColor { get; set; } = "#f1f5f9";
    /// <summary>Gets or sets the inverse text color used on high-contrast fills.</summary>
    public string TextInverseColor { get; set; } = "#ffffff";

    /// <summary>Gets or sets the primary brand color.</summary>
    public string PrimaryColor { get => _primaryColor; set => _primaryColor = value; }

    /// <summary>
    /// Gets or sets the foreground color used on primary-colored fills (for example, primary buttons).
    /// When omitted, automatically resolves to <c>#ffffff</c> or <c>#0f172a</c> for WCAG 2.1 AA contrast against <see cref="PrimaryColor"/>.
    /// </summary>
    [Since("1.0.15")]
    public string? OnPrimaryColor { get; set; }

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
    /// <summary>Gets or sets the extra-small border radius CSS value.</summary>
    public string BorderRadiusXs { get; set; } = "0.125rem";
    /// <summary>Gets or sets the small border radius CSS value.</summary>
    public string BorderRadiusSm { get; set; } = "0.25rem";
    /// <summary>Gets or sets the large border radius CSS value.</summary>
    public string BorderRadiusLg { get; set; } = "0.5rem";
    /// <summary>Gets or sets the extra-large border radius CSS value.</summary>
    public string BorderRadiusXl { get; set; } = "0.75rem";
    /// <summary>Gets or sets the pill/full border radius CSS value.</summary>
    public string BorderRadiusFull { get; set; } = "9999px";

    /// <summary>Gets or sets the extra-small shadow CSS value.</summary>
    public string ShadowXs { get; set; } = "0 1px 2px 0 rgb(0 0 0 / 0.05)";
    /// <summary>Gets or sets the small shadow CSS value.</summary>
    public string ShadowSm { get; set; } = "0 1px 3px 0 rgb(0 0 0 / 0.1), 0 1px 2px -1px rgb(0 0 0 / 0.1)";
    /// <summary>Gets or sets the medium shadow CSS value.</summary>
    public string ShadowMd { get; set; } = "0 4px 6px -1px rgb(0 0 0 / 0.1), 0 2px 4px -2px rgb(0 0 0 / 0.1)";
    /// <summary>Gets or sets the large shadow CSS value.</summary>
    public string ShadowLg { get; set; } = "0 10px 15px -3px rgb(0 0 0 / 0.1), 0 4px 6px -4px rgb(0 0 0 / 0.1)";

    /// <summary>Gets or sets the small control height CSS value.</summary>
    public string ControlHeightSm { get; set; } = "1.75rem";
    /// <summary>Gets or sets the medium control height CSS value.</summary>
    public string ControlHeightMd { get; set; } = "2.25rem";
    /// <summary>Gets or sets the large control height CSS value.</summary>
    public string ControlHeightLg { get; set; } = "2.75rem";

    /// <summary>Gets or sets the small control horizontal padding CSS value.</summary>
    public string ControlPaddingXSm { get; set; } = "0.625rem";
    /// <summary>Gets or sets the medium control horizontal padding CSS value.</summary>
    public string ControlPaddingXMd { get; set; } = "0.875rem";
    /// <summary>Gets or sets the large control horizontal padding CSS value.</summary>
    public string ControlPaddingXLg { get; set; } = "1.125rem";

    /// <summary>Gets or sets the extra-small font size CSS value.</summary>
    public string FontSizeXs { get; set; } = "0.75rem";
    /// <summary>Gets or sets the small font size CSS value.</summary>
    public string FontSizeSm { get; set; } = "0.875rem";
    /// <summary>Gets or sets the medium (body) font size CSS value.</summary>
    public string FontSizeMd { get; set; } = "0.875rem";
    /// <summary>Gets or sets the large (heading) font size CSS value.</summary>
    public string FontSizeLg { get; set; } = "1.25rem";
    /// <summary>Gets or sets the extra-large (display) font size CSS value.</summary>
    public string FontSizeXl { get; set; } = "1.75rem";

    /// <summary>Gets or sets the fast motion duration CSS value.</summary>
    public string MotionDurationFast { get; set; } = "150ms";
    /// <summary>Gets or sets the normal motion duration CSS value.</summary>
    public string MotionDurationNormal { get; set; } = "200ms";
    /// <summary>Gets or sets the slow motion duration CSS value.</summary>
    public string MotionDurationSlow { get; set; } = "300ms";
    /// <summary>Gets or sets the motion easing function CSS value.</summary>
    public string MotionEasing { get; set; } = "cubic-bezier(0.16, 1, 0.3, 1)";

    /// <summary>Gets or sets an optional custom font family CSS value.</summary>
    public string? FontFamily { get; set; }
    /// <summary>Gets or sets a value indicating whether dark mode is enabled by default.</summary>
    public bool DarkMode { get; set; } = false;
    /// <summary>Gets or sets custom CSS variable overrides.</summary>
    public Dictionary<string, string> CustomTokens { get; set; } = new();

    // Dark Theme Options
    /// <summary>Gets or sets the dark mode color overrides.</summary>
    public DarkThemeOptions Dark { get; set; } = new();

    /// <summary>Gets or sets component-level token overrides for Button, Input, Table, Card, and Modal.</summary>
    public ComponentTokensOptions ComponentTokens { get; set; } = new();

    /// <summary>
    /// Creates a <see cref="TentoTheme"/> by parsing Design.md markdown or YAML frontmatter.
    /// </summary>
    /// <param name="markdown">The Design.md markdown or YAML content.</param>
    /// <returns>A configured <see cref="TentoTheme"/> instance.</returns>
    public static TentoTheme FromDesignMarkdown(string markdown) => DesignTokensParser.Parse(markdown).ToTentoTheme();

    /// <summary>
    /// Creates a new <see cref="TentoTheme"/> by merging this theme's non-default overrides onto <paramref name="parent"/>.
    /// </summary>
    /// <param name="parent">The parent theme providing baseline values for unspecified properties.</param>
    /// <returns>A merged <see cref="TentoTheme"/> instance.</returns>
    public TentoTheme MergeOnto(TentoTheme parent)
    {
        ArgumentNullException.ThrowIfNull(parent);

        static string Pick(string childVal, string baselineVal, string parentVal) =>
            !string.Equals(childVal, baselineVal, StringComparison.Ordinal) ? childVal : parentVal;

        var merged = new TentoTheme
        {
            AppBgColor = Pick(AppBgColor, DefaultBaseline.AppBgColor, parent.AppBgColor),
            SurfaceBgColor = Pick(SurfaceBgColor, DefaultBaseline.SurfaceBgColor, parent.SurfaceBgColor),
            SubtleBgColor = Pick(SubtleBgColor, DefaultBaseline.SubtleBgColor, parent.SubtleBgColor),
            BaseTextColor = Pick(BaseTextColor, DefaultBaseline.BaseTextColor, parent.BaseTextColor),
            MutedTextColor = Pick(MutedTextColor, DefaultBaseline.MutedTextColor, parent.MutedTextColor),
            BaseBorderColor = Pick(BaseBorderColor, DefaultBaseline.BaseBorderColor, parent.BaseBorderColor),
            ElevatedSurfaceBgColor = Pick(ElevatedSurfaceBgColor, DefaultBaseline.ElevatedSurfaceBgColor, parent.ElevatedSurfaceBgColor),
            SubtleBorderColor = Pick(SubtleBorderColor, DefaultBaseline.SubtleBorderColor, parent.SubtleBorderColor),
            TextInverseColor = Pick(TextInverseColor, DefaultBaseline.TextInverseColor, parent.TextInverseColor),
            PrimaryColor = Pick(PrimaryColor, DefaultBaseline.PrimaryColor, parent.PrimaryColor),
            OnPrimaryColor = !string.IsNullOrWhiteSpace(OnPrimaryColor) ? OnPrimaryColor : parent.OnPrimaryColor,
            _primaryHoverColor = !string.IsNullOrWhiteSpace(_primaryHoverColor) ? _primaryHoverColor : parent._primaryHoverColor,
            SuccessColor = Pick(SuccessColor, DefaultBaseline.SuccessColor, parent.SuccessColor),
            WarningColor = Pick(WarningColor, DefaultBaseline.WarningColor, parent.WarningColor),
            ErrorColor = Pick(ErrorColor, DefaultBaseline.ErrorColor, parent.ErrorColor),
            InfoColor = Pick(InfoColor, DefaultBaseline.InfoColor, parent.InfoColor),
            BorderRadius = Pick(BorderRadius, DefaultBaseline.BorderRadius, parent.BorderRadius),
            BorderRadiusXs = Pick(BorderRadiusXs, DefaultBaseline.BorderRadiusXs, parent.BorderRadiusXs),
            BorderRadiusSm = Pick(BorderRadiusSm, DefaultBaseline.BorderRadiusSm, parent.BorderRadiusSm),
            BorderRadiusLg = Pick(BorderRadiusLg, DefaultBaseline.BorderRadiusLg, parent.BorderRadiusLg),
            BorderRadiusXl = Pick(BorderRadiusXl, DefaultBaseline.BorderRadiusXl, parent.BorderRadiusXl),
            BorderRadiusFull = Pick(BorderRadiusFull, DefaultBaseline.BorderRadiusFull, parent.BorderRadiusFull),
            ShadowXs = Pick(ShadowXs, DefaultBaseline.ShadowXs, parent.ShadowXs),
            ShadowSm = Pick(ShadowSm, DefaultBaseline.ShadowSm, parent.ShadowSm),
            ShadowMd = Pick(ShadowMd, DefaultBaseline.ShadowMd, parent.ShadowMd),
            ShadowLg = Pick(ShadowLg, DefaultBaseline.ShadowLg, parent.ShadowLg),
            ControlHeightSm = Pick(ControlHeightSm, DefaultBaseline.ControlHeightSm, parent.ControlHeightSm),
            ControlHeightMd = Pick(ControlHeightMd, DefaultBaseline.ControlHeightMd, parent.ControlHeightMd),
            ControlHeightLg = Pick(ControlHeightLg, DefaultBaseline.ControlHeightLg, parent.ControlHeightLg),
            ControlPaddingXSm = Pick(ControlPaddingXSm, DefaultBaseline.ControlPaddingXSm, parent.ControlPaddingXSm),
            ControlPaddingXMd = Pick(ControlPaddingXMd, DefaultBaseline.ControlPaddingXMd, parent.ControlPaddingXMd),
            ControlPaddingXLg = Pick(ControlPaddingXLg, DefaultBaseline.ControlPaddingXLg, parent.ControlPaddingXLg),
            FontSizeXs = Pick(FontSizeXs, DefaultBaseline.FontSizeXs, parent.FontSizeXs),
            FontSizeSm = Pick(FontSizeSm, DefaultBaseline.FontSizeSm, parent.FontSizeSm),
            FontSizeMd = Pick(FontSizeMd, DefaultBaseline.FontSizeMd, parent.FontSizeMd),
            FontSizeLg = Pick(FontSizeLg, DefaultBaseline.FontSizeLg, parent.FontSizeLg),
            FontSizeXl = Pick(FontSizeXl, DefaultBaseline.FontSizeXl, parent.FontSizeXl),
            MotionDurationFast = Pick(MotionDurationFast, DefaultBaseline.MotionDurationFast, parent.MotionDurationFast),
            MotionDurationNormal = Pick(MotionDurationNormal, DefaultBaseline.MotionDurationNormal, parent.MotionDurationNormal),
            MotionDurationSlow = Pick(MotionDurationSlow, DefaultBaseline.MotionDurationSlow, parent.MotionDurationSlow),
            MotionEasing = Pick(MotionEasing, DefaultBaseline.MotionEasing, parent.MotionEasing),
            FontFamily = !string.IsNullOrWhiteSpace(FontFamily) ? FontFamily : parent.FontFamily,
            DarkMode = DarkMode != DefaultBaseline.DarkMode ? DarkMode : parent.DarkMode,
            CustomTokens = MergeTokens(parent.CustomTokens, CustomTokens),
            Dark = new DarkThemeOptions
            {
                AppBgColor = Dark.AppBgColor ?? parent.Dark.AppBgColor,
                SurfaceBgColor = Dark.SurfaceBgColor ?? parent.Dark.SurfaceBgColor,
                SubtleBgColor = Dark.SubtleBgColor ?? parent.Dark.SubtleBgColor,
                BaseTextColor = Dark.BaseTextColor ?? parent.Dark.BaseTextColor,
                MutedTextColor = Dark.MutedTextColor ?? parent.Dark.MutedTextColor,
                TextInverseColor = Dark.TextInverseColor ?? parent.Dark.TextInverseColor,
                BaseBorderColor = Dark.BaseBorderColor ?? parent.Dark.BaseBorderColor,
                ElevatedSurfaceBgColor = Dark.ElevatedSurfaceBgColor ?? parent.Dark.ElevatedSurfaceBgColor,
                SubtleBorderColor = Dark.SubtleBorderColor ?? parent.Dark.SubtleBorderColor,
                ShadowXs = Dark.ShadowXs ?? parent.Dark.ShadowXs,
                ShadowSm = Dark.ShadowSm ?? parent.Dark.ShadowSm,
                ShadowMd = Dark.ShadowMd ?? parent.Dark.ShadowMd,
                ShadowLg = Dark.ShadowLg ?? parent.Dark.ShadowLg,
                PrimaryColor = Dark.PrimaryColor ?? parent.Dark.PrimaryColor,
                OnPrimaryColor = Dark.OnPrimaryColor ?? parent.Dark.OnPrimaryColor,
                PrimaryHoverColor = Dark.PrimaryHoverColor ?? parent.Dark.PrimaryHoverColor,
                SuccessColor = Dark.SuccessColor ?? parent.Dark.SuccessColor,
                WarningColor = Dark.WarningColor ?? parent.Dark.WarningColor,
                ErrorColor = Dark.ErrorColor ?? parent.Dark.ErrorColor,
                InfoColor = Dark.InfoColor ?? parent.Dark.InfoColor,
                CustomTokens = MergeTokens(parent.Dark.CustomTokens, Dark.CustomTokens)
            },
            ComponentTokens = ComponentTokens.MergeOnto(parent.ComponentTokens)
        };

        return merged;
    }

    /// <summary>
    /// Converts the theme tokens into an inline CSS custom property declaration string.
    /// </summary>
    /// <returns>A semicolon-delimited CSS custom property string.</returns>
    public string ToStyleString() => ToCssStyle();

    /// <summary>
    /// Converts the theme tokens into an inline CSS custom property declaration string for the specified mode and density.
    /// </summary>
    /// <param name="darkMode">Optional override for dark mode; uses <see cref="DarkMode"/> when omitted.</param>
    /// <param name="density">Optional density preset; scales control heights, paddings, and gaps when <see cref="DensityMode.Compact"/>.</param>
    /// <returns>A semicolon-delimited CSS custom property string.</returns>
    public string ToCssStyle(bool? darkMode = null, DensityMode? density = null)
    {
        var isDark = darkMode ?? DarkMode;
        var sb = new System.Text.StringBuilder();

        if (isDark)
        {
            var darkElevated = Dark.ElevatedSurfaceBgColor ?? "#1f2937";
            sb.Append($"--tento-bg-app: {Dark.AppBgColor ?? "#090d16"}; ");
            sb.Append($"--tento-bg-surface: {Dark.SurfaceBgColor ?? "#111827"}; ");
            sb.Append($"--tento-bg-surface-elevated: {darkElevated}; ");
            sb.Append($"--tento-bg-elevated: {darkElevated}; ");
            sb.Append($"--tento-bg-subtle: {Dark.SubtleBgColor ?? "#1f2937"}; ");
            sb.Append($"--tento-text-base: {Dark.BaseTextColor ?? "#f9fafb"}; ");
            sb.Append($"--tento-text-muted: {Dark.MutedTextColor ?? "#9ca3af"}; ");
            sb.Append($"--tento-text-inverse: {Dark.TextInverseColor ?? "#111827"}; ");
            sb.Append($"--tento-border-base: {Dark.BaseBorderColor ?? "#1f2937"}; ");
            sb.Append($"--tento-border-subtle: {Dark.SubtleBorderColor ?? "#374151"}; ");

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
            var usesDistinctDarkPrimary = !string.IsNullOrWhiteSpace(Dark.PrimaryColor)
                && !string.Equals(Dark.PrimaryColor, PrimaryColor, StringComparison.OrdinalIgnoreCase);
            var explicitDarkOnPrimary = Dark.OnPrimaryColor ?? (usesDistinctDarkPrimary ? null : OnPrimaryColor);
            var darkOnPrimary = ResolveOnPrimaryColor(explicitDarkOnPrimary, primary);
            sb.Append($"--tento-on-primary: {darkOnPrimary}; ");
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
            sb.Append($"--tento-bg-surface-elevated: {ElevatedSurfaceBgColor}; ");
            sb.Append($"--tento-bg-elevated: {ElevatedSurfaceBgColor}; ");
            sb.Append($"--tento-bg-subtle: {SubtleBgColor}; ");
            sb.Append($"--tento-text-base: {BaseTextColor}; ");
            sb.Append($"--tento-text-muted: {MutedTextColor}; ");
            sb.Append($"--tento-text-inverse: {TextInverseColor}; ");
            sb.Append($"--tento-border-base: {BaseBorderColor}; ");
            sb.Append($"--tento-border-subtle: {SubtleBorderColor}; ");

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
            var lightOnPrimary = ResolveOnPrimaryColor(OnPrimaryColor, PrimaryColor);
            sb.Append($"--tento-on-primary: {lightOnPrimary}; ");
            if (!string.IsNullOrWhiteSpace(SuccessColor))
                sb.Append($"--tento-success: {SuccessColor}; ");
            if (!string.IsNullOrWhiteSpace(WarningColor))
                sb.Append($"--tento-warning: {WarningColor}; ");
            if (!string.IsNullOrWhiteSpace(ErrorColor))
                sb.Append($"--tento-error: {ErrorColor}; ");
            if (!string.IsNullOrWhiteSpace(InfoColor))
                sb.Append($"--tento-info: {InfoColor}; ");
        }

        AppendIfPresent(sb, "--tento-radius-xs", BorderRadiusXs);
        AppendIfPresent(sb, "--tento-radius-sm", BorderRadiusSm);
        AppendIfPresent(sb, "--tento-radius-md", BorderRadius);
        AppendIfPresent(sb, "--tento-radius-lg", BorderRadiusLg);
        AppendIfPresent(sb, "--tento-radius-xl", BorderRadiusXl);
        AppendIfPresent(sb, "--tento-radius-full", BorderRadiusFull);

        AppendIfPresent(sb, "--tento-shadow-xs", isDark ? (Dark.ShadowXs ?? "0 1px 2px 0 rgb(0 0 0 / 0.35)") : ShadowXs);
        AppendIfPresent(sb, "--tento-shadow-sm", isDark ? (Dark.ShadowSm ?? "0 1px 3px 0 rgb(0 0 0 / 0.4), 0 1px 2px -1px rgb(0 0 0 / 0.4)") : ShadowSm);
        AppendIfPresent(sb, "--tento-shadow-md", isDark ? (Dark.ShadowMd ?? "0 4px 6px -1px rgb(0 0 0 / 0.45), 0 2px 4px -2px rgb(0 0 0 / 0.45)") : ShadowMd);
        AppendIfPresent(sb, "--tento-shadow-lg", isDark ? (Dark.ShadowLg ?? "0 10px 15px -3px rgb(0 0 0 / 0.5), 0 4px 6px -4px rgb(0 0 0 / 0.5)") : ShadowLg);

        var isCompact = density == DensityMode.Compact;
        AppendIfPresent(sb, "--tento-control-height-sm", isCompact ? "1.5rem" : ControlHeightSm);
        AppendIfPresent(sb, "--tento-control-height-md", isCompact ? "1.75rem" : ControlHeightMd);
        AppendIfPresent(sb, "--tento-control-height-lg", isCompact ? "2rem" : ControlHeightLg);

        AppendIfPresent(sb, "--tento-control-padding-x-sm", isCompact ? "0.5rem" : ControlPaddingXSm);
        AppendIfPresent(sb, "--tento-control-padding-x-md", isCompact ? "0.625rem" : ControlPaddingXMd);
        AppendIfPresent(sb, "--tento-control-padding-x-lg", isCompact ? "0.875rem" : ControlPaddingXLg);
        AppendIfPresent(sb, "--tento-control-gap", isCompact ? "0.375rem" : "0.5rem");

        AppendIfPresent(sb, "--tento-font-size-xs", FontSizeXs);
        AppendIfPresent(sb, "--tento-font-size-sm", FontSizeSm);
        AppendIfPresent(sb, "--tento-font-size-md", FontSizeMd);
        AppendIfPresent(sb, "--tento-font-size-lg", FontSizeLg);
        AppendIfPresent(sb, "--tento-font-size-xl", FontSizeXl);

        AppendIfPresent(sb, "--tento-motion-duration-fast", MotionDurationFast);
        AppendIfPresent(sb, "--tento-motion-duration-normal", MotionDurationNormal);
        AppendIfPresent(sb, "--tento-motion-duration-slow", MotionDurationSlow);
        AppendIfPresent(sb, "--tento-motion-easing", MotionEasing);

        AppendIfPresent(sb, "--tento-font-family", FontFamily);

        ComponentTokens.AppendCssVariables(sb);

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

    private static string ResolveOnPrimaryColor(string? explicitOnPrimary, string? primaryHex)
    {
        if (!string.IsNullOrWhiteSpace(explicitOnPrimary))
            return explicitOnPrimary.Trim();

        if (string.IsNullOrWhiteSpace(primaryHex))
            return "#ffffff";

        var trimmed = primaryHex.Trim();
        if (!trimmed.StartsWith('#'))
            return "#ffffff";

        // Default purple uses #9333ea as --tento-primary-600 (5.41:1 with white); custom colors scale by 88% (color-mix with black)
        var effectiveHex = string.Equals(trimmed, "#a855f7", StringComparison.OrdinalIgnoreCase)
            ? "#9333ea"
            : trimmed;
        var scale = string.Equals(trimmed, "#a855f7", StringComparison.OrdinalIgnoreCase) ? 1.0 : 0.88;

        if (!TryParseHexRgb(effectiveHex, out var r, out var g, out var b))
            return "#ffffff";

        var sr = (byte)Math.Clamp((int)Math.Round(r * scale), 0, 255);
        var sg = (byte)Math.Clamp((int)Math.Round(g * scale), 0, 255);
        var sb = (byte)Math.Clamp((int)Math.Round(b * scale), 0, 255);

        var lum = ComputeRelativeLuminance(sr, sg, sb);
        var whiteContrast = (1.0 + 0.05) / (lum + 0.05);
        if (whiteContrast >= 4.5)
            return "#ffffff";

        var darkContrast = (lum + 0.05) / (0.011 + 0.05);
        return darkContrast > whiteContrast ? "#0f172a" : "#ffffff";
    }

    private static bool TryParseHexRgb(string hex, out byte r, out byte g, out byte b)
    {
        r = g = b = 0;
        var normalized = hex.Length == 4
            ? $"#{hex[1]}{hex[1]}{hex[2]}{hex[2]}{hex[3]}{hex[3]}"
            : hex;

        if (normalized.Length < 7)
            return false;

        return byte.TryParse(normalized.AsSpan(1, 2), System.Globalization.NumberStyles.HexNumber, null, out r)
            && byte.TryParse(normalized.AsSpan(3, 2), System.Globalization.NumberStyles.HexNumber, null, out g)
            && byte.TryParse(normalized.AsSpan(5, 2), System.Globalization.NumberStyles.HexNumber, null, out b);
    }

    private static double ComputeRelativeLuminance(byte r, byte g, byte b)
    {
        static double Linearize(byte c)
        {
            var s = c / 255.0;
            return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4);
        }

        return 0.2126 * Linearize(r) + 0.7152 * Linearize(g) + 0.0722 * Linearize(b);
    }

    private static void AppendIfPresent(System.Text.StringBuilder sb, string cssVariable, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            sb.Append($"{cssVariable}: {value}; ");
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
