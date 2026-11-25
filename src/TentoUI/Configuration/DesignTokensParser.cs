using System.Text;
using System.Text.RegularExpressions;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace TentoUI;

/// <summary>
/// Parsed design tokens extracted from a Design.md or YAML frontmatter file.
/// </summary>
public record DesignTokens(
    string? Name = null,
    string? Description = null,
    string? PrimaryColor = null,
    string? OnPrimaryColor = null,
    string? BackgroundColor = null,
    string? TextColor = null,
    string? TextMutedColor = null,
    string? AccentColor = null,
    string? SuccessColor = null,
    string? WarningColor = null,
    string? ErrorColor = null,
    string? DarkPrimaryColor = null,
    string? DarkBackgroundColor = null,
    string? DarkSurfaceColor = null,
    string? DarkTextColor = null,
    string? DarkTextMutedColor = null,
    string? DarkAccentColor = null,
    string? DarkSuccessColor = null,
    string? DarkWarningColor = null,
    string? DarkErrorColor = null,
    string? BorderRadius = null,
    string? FontFamily = null,
    Dictionary<string, string>? AdditionalTokens = null);

/// <summary>
/// Utility for parsing Design.md markdown specifications into TentoUI configurations and themes.
/// </summary>
public static class DesignTokensParser
{
    private static readonly Regex FrontmatterRegex = new(
        @"^---\s*\r?\n(.*?)\r?\n---",
        RegexOptions.Singleline | RegexOptions.Compiled);

    /// <summary>
    /// Parses a Design.md file (or raw YAML string) into a structured <see cref="DesignTokens"/> model.
    /// Returns an empty <see cref="DesignTokens"/> instance if the YAML frontmatter is malformed.
    /// </summary>
    public static DesignTokens Parse(string markdownOrYaml)
    {
        TryParse(markdownOrYaml, out var tokens, out _);
        return tokens;
    }

    /// <summary>
    /// Attempts to parse a Design.md file (or raw YAML string) into a structured <see cref="DesignTokens"/> model
    /// using a trim-safe <see cref="YamlStream"/> AST without reflection.
    /// </summary>
    /// <param name="markdownOrYaml">The Design.md markdown or raw YAML content.</param>
    /// <param name="tokens">When this method returns, contains the parsed <see cref="DesignTokens"/>, or an empty instance on failure.</param>
    /// <param name="error">When this method returns <c>false</c>, contains the YAML parse error message; otherwise <c>null</c>.</param>
    /// <returns><c>true</c> if parsing succeeded or the input was empty; <c>false</c> if the YAML syntax was invalid.</returns>
    public static bool TryParse(string markdownOrYaml, out DesignTokens tokens, out string? error)
    {
        if (string.IsNullOrWhiteSpace(markdownOrYaml))
        {
            tokens = new DesignTokens();
            error = null;
            return true;
        }

        var yamlContent = markdownOrYaml;
        var match = FrontmatterRegex.Match(markdownOrYaml);
        if (match.Success)
        {
            yamlContent = match.Groups[1].Value;
        }

        if (string.IsNullOrWhiteSpace(yamlContent))
        {
            tokens = new DesignTokens();
            error = null;
            return true;
        }

        YamlStream stream;
        try
        {
            using var reader = new StringReader(yamlContent);
            stream = new YamlStream();
            stream.Load(reader);
        }
        catch (YamlException ex)
        {
            tokens = new DesignTokens();
            error = ex.Message;
            return false;
        }

        if (stream.Documents.Count == 0)
        {
            tokens = new DesignTokens();
            error = null;
            return true;
        }

        var rootNode = stream.Documents[0].RootNode;
        if (rootNode is YamlScalarNode rootScalar && string.IsNullOrWhiteSpace(rootScalar.Value))
        {
            tokens = new DesignTokens();
            error = null;
            return true;
        }

        if (rootNode is not YamlMappingNode root)
        {
            tokens = new DesignTokens();
            error = "YAML frontmatter root must be a key-value mapping.";
            return false;
        }

        var state = new ParseState();
        foreach (var (keyNode, valueNode) in root.Children)
        {
            var key = NormalizeKey(keyNode);
            if (string.IsNullOrEmpty(key))
                continue;

            if (valueNode is YamlScalarNode scalar)
            {
                var val = scalar.Value?.Trim() ?? string.Empty;
                if (key == "name") state.Name = val;
                else if (key == "description") state.Description = val;
            }
            else if (valueNode is YamlMappingNode sectionMap)
            {
                if (key == "colors")
                    ParseColorsMapping(sectionMap, isDarkSection: false, state);
                else if (key == "dark")
                    ParseColorsMapping(sectionMap, isDarkSection: true, state);
                else
                    ParseSectionMapping(key, sectionMap, state);
            }
        }

        tokens = state.ToDesignTokens();
        error = null;
        return true;
    }

    private static string NormalizeKey(YamlNode node) =>
        node is YamlScalarNode scalar && scalar.Value is not null
            ? scalar.Value.Trim().ToLowerInvariant().Replace('_', '-')
            : string.Empty;

    private static void ParseColorsMapping(YamlMappingNode mapping, bool isDarkSection, ParseState state)
    {
        foreach (var (keyNode, valueNode) in mapping.Children)
        {
            var key = NormalizeKey(keyNode);
            if (string.IsNullOrEmpty(key))
                continue;

            if (valueNode is YamlMappingNode nestedMap)
            {
                if (key == "dark")
                    ParseColorsMapping(nestedMap, isDarkSection: true, state);
                continue;
            }

            if (valueNode is not YamlScalarNode scalar)
                continue;

            var val = scalar.Value?.Trim() ?? string.Empty;
            var isDark = isDarkSection || key.StartsWith("dark-", StringComparison.Ordinal);
            var cleanKey = key.StartsWith("dark-", StringComparison.Ordinal) ? key[5..] : key;

            if (isDark)
            {
                switch (cleanKey)
                {
                    case "primary": state.DarkPrimary = val; break;
                    case "background": case "bg": case "app-bg": state.DarkBg = val; break;
                    case "surface": case "surface-bg": state.DarkSurface = val; break;
                    case "text": state.DarkText = val; break;
                    case "text-muted": state.DarkTextMuted = val; break;
                    case "accent": state.DarkAccent = val; break;
                    case "success": state.DarkSuccess = val; break;
                    case "warning": state.DarkWarning = val; break;
                    case "error": state.DarkError = val; break;
                    default:
                        if (!string.IsNullOrEmpty(val))
                            state.Additional[$"dark-color-{cleanKey}"] = val;
                        break;
                }
            }
            else
            {
                switch (cleanKey)
                {
                    case "primary": state.Primary = val; break;
                    case "on-primary": state.OnPrimary = val; break;
                    case "background": case "bg": state.Bg = val; break;
                    case "text": state.Text = val; break;
                    case "text-muted": state.TextMuted = val; break;
                    case "accent": state.Accent = val; break;
                    case "success": state.Success = val; break;
                    case "warning": state.Warning = val; break;
                    case "error": state.Error = val; break;
                    default:
                        if (!string.IsNullOrEmpty(val))
                            state.Additional[$"color-{cleanKey}"] = val;
                        break;
                }
            }
        }
    }

    private static void ParseSectionMapping(string section, YamlMappingNode mapping, ParseState state)
    {
        foreach (var (keyNode, valueNode) in mapping.Children)
        {
            var key = NormalizeKey(keyNode);
            if (string.IsNullOrEmpty(key))
                continue;

            if (valueNode is YamlMappingNode nestedMap)
            {
                ParseSectionMapping(section, nestedMap, state);
                continue;
            }

            if (valueNode is not YamlScalarNode scalar)
                continue;

            var val = scalar.Value?.Trim() ?? string.Empty;
            if (section == "radius" && (key == "sm" || key == "md" || key == "base"))
            {
                if (string.IsNullOrEmpty(state.Radius)) state.Radius = val;
            }
            else if (section == "typography" && key == "fontfamily")
            {
                if (string.IsNullOrEmpty(state.Font)) state.Font = val;
            }
            else if (!string.IsNullOrEmpty(val))
            {
                state.Additional[$"{section}-{key}"] = val;
            }
        }
    }

    private sealed class ParseState
    {
        public string Name = string.Empty;
        public string Description = string.Empty;
        public string Primary = string.Empty;
        public string OnPrimary = string.Empty;
        public string Bg = string.Empty;
        public string Text = string.Empty;
        public string TextMuted = string.Empty;
        public string Accent = string.Empty;
        public string Success = string.Empty;
        public string Warning = string.Empty;
        public string Error = string.Empty;
        public string DarkPrimary = string.Empty;
        public string DarkBg = string.Empty;
        public string DarkSurface = string.Empty;
        public string DarkText = string.Empty;
        public string DarkTextMuted = string.Empty;
        public string DarkAccent = string.Empty;
        public string DarkSuccess = string.Empty;
        public string DarkWarning = string.Empty;
        public string DarkError = string.Empty;
        public string Radius = string.Empty;
        public string Font = string.Empty;
        public Dictionary<string, string> Additional { get; } = new(StringComparer.OrdinalIgnoreCase);

        public DesignTokens ToDesignTokens() => new(
            Name: string.IsNullOrWhiteSpace(Name) ? null : Name,
            Description: string.IsNullOrWhiteSpace(Description) ? null : Description,
            PrimaryColor: string.IsNullOrWhiteSpace(Primary) ? null : Primary,
            OnPrimaryColor: string.IsNullOrWhiteSpace(OnPrimary) ? null : OnPrimary,
            BackgroundColor: string.IsNullOrWhiteSpace(Bg) ? null : Bg,
            TextColor: string.IsNullOrWhiteSpace(Text) ? null : Text,
            TextMutedColor: string.IsNullOrWhiteSpace(TextMuted) ? null : TextMuted,
            AccentColor: string.IsNullOrWhiteSpace(Accent) ? null : Accent,
            SuccessColor: string.IsNullOrWhiteSpace(Success) ? null : Success,
            WarningColor: string.IsNullOrWhiteSpace(Warning) ? null : Warning,
            ErrorColor: string.IsNullOrWhiteSpace(Error) ? null : Error,
            DarkPrimaryColor: string.IsNullOrWhiteSpace(DarkPrimary) ? null : DarkPrimary,
            DarkBackgroundColor: string.IsNullOrWhiteSpace(DarkBg) ? null : DarkBg,
            DarkSurfaceColor: string.IsNullOrWhiteSpace(DarkSurface) ? null : DarkSurface,
            DarkTextColor: string.IsNullOrWhiteSpace(DarkText) ? null : DarkText,
            DarkTextMutedColor: string.IsNullOrWhiteSpace(DarkTextMuted) ? null : DarkTextMuted,
            DarkAccentColor: string.IsNullOrWhiteSpace(DarkAccent) ? null : DarkAccent,
            DarkSuccessColor: string.IsNullOrWhiteSpace(DarkSuccess) ? null : DarkSuccess,
            DarkWarningColor: string.IsNullOrWhiteSpace(DarkWarning) ? null : DarkWarning,
            DarkErrorColor: string.IsNullOrWhiteSpace(DarkError) ? null : DarkError,
            BorderRadius: string.IsNullOrWhiteSpace(Radius) ? null : Radius,
            FontFamily: string.IsNullOrWhiteSpace(Font) ? null : Font,
            AdditionalTokens: Additional);
    }

    /// <summary>
    /// Converts parsed <see cref="DesignTokens"/> into a <see cref="TentoTheme"/> instance.
    /// </summary>
    public static TentoTheme ToTentoTheme(this DesignTokens tokens)
    {
        var theme = new TentoTheme();

        // Light tokens
        if (!string.IsNullOrEmpty(tokens.PrimaryColor))
            theme.PrimaryColor = tokens.PrimaryColor;

        if (!string.IsNullOrEmpty(tokens.BackgroundColor))
        {
            theme.AppBgColor = tokens.BackgroundColor;
            theme.SurfaceBgColor = "#ffffff";
        }

        if (!string.IsNullOrEmpty(tokens.TextColor))
            theme.BaseTextColor = tokens.TextColor;

        if (!string.IsNullOrEmpty(tokens.TextMutedColor))
            theme.MutedTextColor = tokens.TextMutedColor;

        if (!string.IsNullOrEmpty(tokens.AccentColor))
            theme.InfoColor = tokens.AccentColor;

        if (!string.IsNullOrEmpty(tokens.SuccessColor))
            theme.SuccessColor = tokens.SuccessColor;

        if (!string.IsNullOrEmpty(tokens.WarningColor))
            theme.WarningColor = tokens.WarningColor;

        if (!string.IsNullOrEmpty(tokens.ErrorColor))
            theme.ErrorColor = tokens.ErrorColor;

        // Dark variants
        if (!string.IsNullOrEmpty(tokens.DarkPrimaryColor))
            theme.Dark.PrimaryColor = tokens.DarkPrimaryColor;

        if (!string.IsNullOrEmpty(tokens.DarkBackgroundColor))
            theme.Dark.AppBgColor = tokens.DarkBackgroundColor;

        if (!string.IsNullOrEmpty(tokens.DarkSurfaceColor))
            theme.Dark.SurfaceBgColor = tokens.DarkSurfaceColor;

        if (!string.IsNullOrEmpty(tokens.DarkTextColor))
            theme.Dark.BaseTextColor = tokens.DarkTextColor;

        if (!string.IsNullOrEmpty(tokens.DarkTextMutedColor))
            theme.Dark.MutedTextColor = tokens.DarkTextMutedColor;

        if (!string.IsNullOrEmpty(tokens.DarkAccentColor))
            theme.Dark.InfoColor = tokens.DarkAccentColor;

        if (!string.IsNullOrEmpty(tokens.DarkSuccessColor))
            theme.Dark.SuccessColor = tokens.DarkSuccessColor;

        if (!string.IsNullOrEmpty(tokens.DarkWarningColor))
            theme.Dark.WarningColor = tokens.DarkWarningColor;

        if (!string.IsNullOrEmpty(tokens.DarkErrorColor))
            theme.Dark.ErrorColor = tokens.DarkErrorColor;

        // Shared tokens
        if (!string.IsNullOrEmpty(tokens.BorderRadius))
            theme.BorderRadius = tokens.BorderRadius;

        if (!string.IsNullOrEmpty(tokens.FontFamily))
            theme.FontFamily = tokens.FontFamily;

        if (tokens.AdditionalTokens != null)
        {
            foreach (var (k, v) in tokens.AdditionalTokens)
            {
                if (k.StartsWith("dark-", StringComparison.OrdinalIgnoreCase))
                {
                    theme.Dark.CustomTokens[k[5..]] = v;
                }
                else
                {
                    theme.CustomTokens[k] = v;
                }
            }
        }

        return theme;
    }

    /// <summary>
    /// Generates C# configuration code for Program.cs.
    /// </summary>
    public static string ToCSharpCode(this DesignTokens tokens)
    {
        var sb = new StringBuilder();
        sb.AppendLine("builder.Services.AddTentoUI(theme =>");
        sb.AppendLine("{");
        if (!string.IsNullOrEmpty(tokens.PrimaryColor))
            sb.AppendLine($"    theme.PrimaryColor = \"{tokens.PrimaryColor}\";");
        if (!string.IsNullOrEmpty(tokens.BackgroundColor))
            sb.AppendLine($"    theme.AppBgColor = \"{tokens.BackgroundColor}\";");
        if (!string.IsNullOrEmpty(tokens.TextColor))
            sb.AppendLine($"    theme.BaseTextColor = \"{tokens.TextColor}\";");
        if (!string.IsNullOrEmpty(tokens.TextMutedColor))
            sb.AppendLine($"    theme.MutedTextColor = \"{tokens.TextMutedColor}\";");
        if (!string.IsNullOrEmpty(tokens.AccentColor))
            sb.AppendLine($"    theme.InfoColor = \"{tokens.AccentColor}\";");
        if (!string.IsNullOrEmpty(tokens.BorderRadius))
            sb.AppendLine($"    theme.BorderRadius = \"{tokens.BorderRadius}\";");
        if (!string.IsNullOrEmpty(tokens.FontFamily))
            sb.AppendLine($"    theme.FontFamily = \"{tokens.FontFamily}\";");

        // Dark variants
        var hasDark = !string.IsNullOrEmpty(tokens.DarkPrimaryColor)
                   || !string.IsNullOrEmpty(tokens.DarkBackgroundColor)
                   || !string.IsNullOrEmpty(tokens.DarkSurfaceColor)
                   || !string.IsNullOrEmpty(tokens.DarkTextColor);

        if (hasDark)
        {
            sb.AppendLine();
            sb.AppendLine("    // Dark Theme Variants");
            if (!string.IsNullOrEmpty(tokens.DarkPrimaryColor))
                sb.AppendLine($"    theme.Dark.PrimaryColor = \"{tokens.DarkPrimaryColor}\";");
            if (!string.IsNullOrEmpty(tokens.DarkBackgroundColor))
                sb.AppendLine($"    theme.Dark.AppBgColor = \"{tokens.DarkBackgroundColor}\";");
            if (!string.IsNullOrEmpty(tokens.DarkSurfaceColor))
                sb.AppendLine($"    theme.Dark.SurfaceBgColor = \"{tokens.DarkSurfaceColor}\";");
            if (!string.IsNullOrEmpty(tokens.DarkTextColor))
                sb.AppendLine($"    theme.Dark.BaseTextColor = \"{tokens.DarkTextColor}\";");
            if (!string.IsNullOrEmpty(tokens.DarkTextMutedColor))
                sb.AppendLine($"    theme.Dark.MutedTextColor = \"{tokens.DarkTextMutedColor}\";");
        }

        sb.AppendLine("});");
        return sb.ToString();
    }

    /// <summary>
    /// Generates CSS variables stylesheet with both :root and .dark rules.
    /// </summary>
    public static string ToCssVariables(this DesignTokens tokens)
    {
        var sb = new StringBuilder();
        sb.AppendLine("/* Light Theme */");
        sb.AppendLine(":root {");
        if (!string.IsNullOrEmpty(tokens.PrimaryColor))
            sb.AppendLine($"  --tento-primary-500: {tokens.PrimaryColor};");
        if (!string.IsNullOrEmpty(tokens.BackgroundColor))
            sb.AppendLine($"  --tento-bg-app: {tokens.BackgroundColor};");
        if (!string.IsNullOrEmpty(tokens.TextColor))
            sb.AppendLine($"  --tento-text-base: {tokens.TextColor};");
        if (!string.IsNullOrEmpty(tokens.TextMutedColor))
            sb.AppendLine($"  --tento-text-muted: {tokens.TextMutedColor};");
        if (!string.IsNullOrEmpty(tokens.AccentColor))
            sb.AppendLine($"  --tento-info: {tokens.AccentColor};");
        if (!string.IsNullOrEmpty(tokens.BorderRadius))
            sb.AppendLine($"  --tento-radius-md: {tokens.BorderRadius};");
        if (!string.IsNullOrEmpty(tokens.FontFamily))
            sb.AppendLine($"  --tento-font-family: {tokens.FontFamily};");
        sb.AppendLine("}");

        sb.AppendLine();
        sb.AppendLine("/* Dark Theme Variants */");
        sb.AppendLine(".dark, [data-theme=\"dark\"] {");
        if (!string.IsNullOrEmpty(tokens.DarkPrimaryColor))
            sb.AppendLine($"  --tento-primary-500: {tokens.DarkPrimaryColor};");
        if (!string.IsNullOrEmpty(tokens.DarkBackgroundColor))
            sb.AppendLine($"  --tento-bg-app: {tokens.DarkBackgroundColor};");
        if (!string.IsNullOrEmpty(tokens.DarkSurfaceColor))
            sb.AppendLine($"  --tento-bg-surface: {tokens.DarkSurfaceColor};");
        if (!string.IsNullOrEmpty(tokens.DarkTextColor))
            sb.AppendLine($"  --tento-text-base: {tokens.DarkTextColor};");
        if (!string.IsNullOrEmpty(tokens.DarkTextMutedColor))
            sb.AppendLine($"  --tento-text-muted: {tokens.DarkTextMutedColor};");
        if (!string.IsNullOrEmpty(tokens.DarkAccentColor))
            sb.AppendLine($"  --tento-info: {tokens.DarkAccentColor};");
        sb.AppendLine("}");

        return sb.ToString();
    }

    /// <summary>
    /// Generates appsettings.json configuration fragment.
    /// </summary>
    public static string ToJsonConfig(this DesignTokens tokens)
    {
        var sb = new StringBuilder();
        sb.AppendLine("  \"TentoTheme\": {");
        var items = new System.Collections.Generic.List<string>();
        if (!string.IsNullOrEmpty(tokens.PrimaryColor))
            items.Add($"    \"PrimaryColor\": \"{tokens.PrimaryColor}\"");
        if (!string.IsNullOrEmpty(tokens.BackgroundColor))
            items.Add($"    \"AppBgColor\": \"{tokens.BackgroundColor}\"");
        if (!string.IsNullOrEmpty(tokens.TextColor))
            items.Add($"    \"BaseTextColor\": \"{tokens.TextColor}\"");
        if (!string.IsNullOrEmpty(tokens.TextMutedColor))
            items.Add($"    \"MutedTextColor\": \"{tokens.TextMutedColor}\"");
        if (!string.IsNullOrEmpty(tokens.AccentColor))
            items.Add($"    \"InfoColor\": \"{tokens.AccentColor}\"");
        if (!string.IsNullOrEmpty(tokens.BorderRadius))
            items.Add($"    \"BorderRadius\": \"{tokens.BorderRadius}\"");
        if (!string.IsNullOrEmpty(tokens.FontFamily))
            items.Add($"    \"FontFamily\": \"{tokens.FontFamily}\"");

        var darkItems = new System.Collections.Generic.List<string>();
        if (!string.IsNullOrEmpty(tokens.DarkPrimaryColor))
            darkItems.Add($"      \"PrimaryColor\": \"{tokens.DarkPrimaryColor}\"");
        if (!string.IsNullOrEmpty(tokens.DarkBackgroundColor))
            darkItems.Add($"      \"AppBgColor\": \"{tokens.DarkBackgroundColor}\"");
        if (!string.IsNullOrEmpty(tokens.DarkSurfaceColor))
            darkItems.Add($"      \"SurfaceBgColor\": \"{tokens.DarkSurfaceColor}\"");
        if (!string.IsNullOrEmpty(tokens.DarkTextColor))
            darkItems.Add($"      \"BaseTextColor\": \"{tokens.DarkTextColor}\"");

        if (darkItems.Count > 0)
        {
            var darkSection = "    \"Dark\": {\n" + string.Join(",\n", darkItems) + "\n    }";
            items.Add(darkSection);
        }

        sb.AppendLine(string.Join(",\n", items));
        sb.AppendLine("  }");
        return sb.ToString();
    }
}
