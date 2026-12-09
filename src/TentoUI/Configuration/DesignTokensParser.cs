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
    Dictionary<string, string>? AdditionalTokens = null,
    string? DarkOnPrimaryColor = null)
{
    /// <summary>
    /// Converts these design tokens into a fully configured <see cref="TentoTheme"/> instance.
    /// </summary>
    public TentoTheme ToTentoTheme() => DesignTokensParser.ToTentoTheme(this);
}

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
    /// Attempts to parse a Design.md file (YAML frontmatter, raw YAML, Markdown bullet list, or prose) into a structured <see cref="DesignTokens"/> model
    /// using a trim-safe <see cref="YamlStream"/> AST without reflection, with Markdown fallback.
    /// </summary>
    /// <param name="markdownOrYaml">The Design.md markdown or raw YAML content.</param>
    /// <param name="tokens">When this method returns, contains the parsed <see cref="DesignTokens"/>, or an empty instance on failure.</param>
    /// <param name="error">When this method returns <c>false</c>, contains the parse error message; otherwise <c>null</c>.</param>
    /// <returns><c>true</c> if parsing succeeded or the input was empty; <c>false</c> if the input syntax was invalid.</returns>
    public static bool TryParse(string markdownOrYaml, out DesignTokens tokens, out string? error)
        => TryParse(markdownOrYaml, out tokens, out error, out _);

    /// <summary>
    /// Attempts to parse a Design.md file (YAML frontmatter, raw YAML, Markdown bullet list, or prose) into a structured <see cref="DesignTokens"/> model
    /// and reports non-fatal warnings for unrecognized keys.
    /// </summary>
    /// <param name="markdownOrYaml">The Design.md markdown or raw YAML content.</param>
    /// <param name="tokens">When this method returns, contains the parsed <see cref="DesignTokens"/>, or an empty instance on failure.</param>
    /// <param name="error">When this method returns <c>false</c>, contains the parse error message; otherwise <c>null</c>.</param>
    /// <param name="warnings">When this method returns, contains any non-fatal warnings about unrecognized keys.</param>
    /// <returns><c>true</c> if parsing succeeded or the input was empty; <c>false</c> if the input syntax was invalid.</returns>
    public static bool TryParse(
        string markdownOrYaml,
        out DesignTokens tokens,
        out string? error,
        out IReadOnlyList<string> warnings)
    {
        var warningList = new List<string>();
        warnings = warningList;

        if (string.IsNullOrWhiteSpace(markdownOrYaml))
        {
            tokens = new DesignTokens();
            error = null;
            return true;
        }

        var match = FrontmatterRegex.Match(markdownOrYaml);
        var hasFrontmatter = match.Success;
        var yamlContent = hasFrontmatter ? match.Groups[1].Value : markdownOrYaml;

        if (string.IsNullOrWhiteSpace(yamlContent))
        {
            tokens = new DesignTokens();
            error = null;
            return true;
        }

        YamlStream? stream = null;
        string? yamlError = null;
        try
        {
            using var reader = new StringReader(yamlContent);
            stream = new YamlStream();
            stream.Load(reader);
        }
        catch (YamlException ex)
        {
            yamlError = ex.Message;
        }

        if (yamlError is not null || stream is null || stream.Documents.Count == 0 || stream.Documents[0].RootNode is not YamlMappingNode)
        {
            if (stream is not null && stream.Documents.Count == 0 && yamlError is null)
            {
                tokens = new DesignTokens();
                error = null;
                return true;
            }

            if (stream is not null && stream.Documents.Count > 0 && stream.Documents[0].RootNode is YamlScalarNode emptyScalar && string.IsNullOrWhiteSpace(emptyScalar.Value))
            {
                tokens = new DesignTokens();
                error = null;
                return true;
            }

            // Explicit YAML frontmatter that failed YAML parsing should report a YAML error
            if (hasFrontmatter)
            {
                tokens = new DesignTokens();
                error = yamlError ?? "YAML frontmatter root must be a key-value mapping.";
                return false;
            }

            // Fallback: parse Markdown bullet-list or prose DESIGN.md (e.g., skill sample, Google Stitch)
            if (TryParseMarkdownFallback(markdownOrYaml, out var mdTokens, warningList))
            {
                tokens = mdTokens;
                error = null;
                return true;
            }

            tokens = new DesignTokens();
            error = yamlError ?? "YAML frontmatter root must be a key-value mapping.";
            return false;
        }

        var root = (YamlMappingNode)stream.Documents[0].RootNode;
        var state = new ParseState();
        foreach (var (keyNode, valueNode) in root.Children)
        {
            var rawKey = keyNode is YamlScalarNode ks ? ks.Value?.Trim() ?? string.Empty : string.Empty;
            var key = NormalizeKey(keyNode);
            if (string.IsNullOrEmpty(key))
                continue;

            if (valueNode is YamlScalarNode scalar)
            {
                var val = scalar.Value?.Trim() ?? string.Empty;
                if (!ApplyRootScalar(key, val, state))
                {
                    if (key is not ("version" or "sourceurl" or "source-url" or "author" or "license" or "framework"))
                    {
                        if (!string.IsNullOrEmpty(val))
                            state.Additional[key] = val;
                        warningList.Add($"Unrecognized root key '{rawKey}' was stored in AdditionalTokens.");
                    }
                }
            }
            else if (valueNode is YamlMappingNode sectionMap)
            {
                if (key == "colors" || key == "color" || key == "palette")
                    ParseColorsMapping(sectionMap, isDarkSection: false, state);
                else if (key == "dark" || key == "dark-mode" || key == "darkmode")
                    ParseColorsMapping(sectionMap, isDarkSection: true, state);
                else
                    ParseSectionMapping(key, sectionMap, state);
            }
            else
            {
                warningList.Add($"Unsupported YAML structure for key '{rawKey}'.");
            }
        }

        tokens = state.ToDesignTokens();
        error = null;
        return true;
    }

    private static bool ApplyRootScalar(string key, string val, ParseState state)
    {
        switch (key)
        {
            case "name":
            case "title":
                state.Name = val;
                return true;
            case "description":
                state.Description = val;
                return true;
            case "border-radius":
            case "borderradius":
            case "radius":
                if (string.IsNullOrEmpty(state.Radius)) state.Radius = val;
                return true;
            case "font-family":
            case "fontfamily":
            case "font":
                if (string.IsNullOrEmpty(state.Font)) state.Font = val;
                return true;
            case "primary":
            case "primary-color":
            case "brand-primary":
            case "color-primary":
                state.Primary = val;
                return true;
            case "on-primary":
            case "onprimary":
                state.OnPrimary = val;
                return true;
            case "background":
            case "background-color":
            case "bg":
            case "app-bg":
                state.Bg = val;
                return true;
            case "text":
            case "text-color":
                state.Text = val;
                return true;
            case "text-muted":
            case "muted-text":
                state.TextMuted = val;
                return true;
            case "accent":
            case "accent-color":
            case "info":
            case "info-color":
                state.Accent = val;
                return true;
            case "success":
            case "success-color":
                state.Success = val;
                return true;
            case "warning":
            case "warning-color":
                state.Warning = val;
                return true;
            case "error":
            case "error-color":
            case "danger":
                state.Error = val;
                return true;
            case "dark-primary":
            case "dark-primary-color":
            case "dark-brand-primary":
                state.DarkPrimary = val;
                return true;
            case "dark-on-primary":
            case "dark-onprimary":
                state.DarkOnPrimary = val;
                return true;
            case "dark-background":
            case "dark-bg":
            case "dark-app-bg":
                state.DarkBg = val;
                return true;
            case "dark-surface":
            case "dark-surface-bg":
                state.DarkSurface = val;
                return true;
            case "dark-text":
            case "dark-text-color":
                state.DarkText = val;
                return true;
            case "dark-text-muted":
                state.DarkTextMuted = val;
                return true;
            case "dark-accent":
            case "dark-info":
                state.DarkAccent = val;
                return true;
            case "dark-success":
                state.DarkSuccess = val;
                return true;
            case "dark-warning":
                state.DarkWarning = val;
                return true;
            case "dark-error":
                state.DarkError = val;
                return true;
            default:
                return false;
        }
    }

    private static readonly Regex HeadingRegex = new(@"^(#{1,6})\s+(.+?)\s*$", RegexOptions.Compiled);
    private static readonly Regex BulletKeyValueRegex = new(
        @"^\s*[-*+]\s+(?:\*\*|__)?([^:*\r\n]+?)(?:\*\*|__)?\s*[:\-–—]\s*(.+?)\s*$",
        RegexOptions.Compiled);
    private static readonly Regex InlineParenHexRegex = new(
        @"^\s*[-*+]?\s*(?:\*\*|__)?([A-Za-z][A-Za-z0-9\s/_-]{1,40}?)(?:\*\*|__)?\s*\(\s*`?(#[0-9A-Fa-f]{3,8})`?\s*\)",
        RegexOptions.Compiled);
    private static readonly Regex HexColorRegex = new(@"#[0-9A-Fa-f]{3,8}\b", RegexOptions.Compiled);
    private static readonly Regex CssLengthRegex = new(@"\b\d+(?:\.\d+)?(?:px|rem|em|%)\b", RegexOptions.Compiled);

    private static bool TryParseMarkdownFallback(string markdown, out DesignTokens tokens, List<string> warnings)
    {
        var state = new ParseState();
        var inDarkSection = false;
        var matchedAny = false;

        foreach (var rawLine in markdown.Replace("\r\n", "\n").Split('\n'))
        {
            var line = rawLine.Trim();
            if (string.IsNullOrEmpty(line))
                continue;

            var headingMatch = HeadingRegex.Match(line);
            if (headingMatch.Success)
            {
                var level = headingMatch.Groups[1].Value.Length;
                var headingText = headingMatch.Groups[2].Value.Trim();
                if (level == 1 && string.IsNullOrEmpty(state.Name))
                {
                    state.Name = headingText;
                }
                var lowerHeading = headingText.ToLowerInvariant();
                if (lowerHeading.Contains("dark"))
                    inDarkSection = true;
                else if (lowerHeading.Contains("light") || lowerHeading.Contains("typography") || lowerHeading.Contains("spacing") || lowerHeading.Contains("radius") || lowerHeading.Contains("elevation"))
                    inDarkSection = false;
                continue;
            }

            string? label = null;
            string? rawValue = null;

            var bulletMatch = BulletKeyValueRegex.Match(line);
            if (bulletMatch.Success)
            {
                label = bulletMatch.Groups[1].Value.Trim();
                rawValue = bulletMatch.Groups[2].Value.Trim();
            }
            else
            {
                var parenMatch = InlineParenHexRegex.Match(line);
                if (parenMatch.Success)
                {
                    label = parenMatch.Groups[1].Value.Trim();
                    rawValue = parenMatch.Groups[2].Value.Trim();
                }
            }

            if (string.IsNullOrWhiteSpace(label) || string.IsNullOrWhiteSpace(rawValue))
            {
                if (TryApplyProseColorLine(line, inDarkSection, state))
                {
                    matchedAny = true;
                }
                continue;
            }

            var normalizedLabel = NormalizeMarkdownLabel(label);
            var cleanedValue = CleanMarkdownValue(rawValue, normalizedLabel);
            if (string.IsNullOrWhiteSpace(cleanedValue))
            {
                if (TryApplyProseColorLine(line, inDarkSection, state))
                {
                    matchedAny = true;
                }
                continue;
            }

            if (ApplyMarkdownToken(normalizedLabel, cleanedValue, inDarkSection, state))
            {
                matchedAny = true;
            }
            else if (TryApplyProseColorLine(line, inDarkSection, state))
            {
                matchedAny = true;
            }
            else
            {
                state.Additional[normalizedLabel] = cleanedValue;
                warnings.Add($"Unrecognized Markdown token '{label}' was stored in AdditionalTokens.");
            }
        }

        if (!matchedAny)
        {
            tokens = new DesignTokens();
            return false;
        }

        tokens = state.ToDesignTokens();
        return true;
    }

    private static string NormalizeMarkdownLabel(string label)
    {
        var cleaned = label.Replace("`", "").Replace("*", "").Replace("_", " ").Trim().ToLowerInvariant();
        return Regex.Replace(cleaned, @"\s+", "-");
    }

    private static string CleanMarkdownValue(string rawValue, string normalizedLabel)
    {
        // Strip backticks if present: "`#2563eb` (Blue 600)" -> "#2563eb"
        var backtickMatch = Regex.Match(rawValue, @"`([^`]+)`");
        if (backtickMatch.Success)
        {
            return backtickMatch.Groups[1].Value.Trim();
        }

        var hexMatch = HexColorRegex.Match(rawValue);
        if (hexMatch.Success)
        {
            return hexMatch.Value;
        }

        if (normalizedLabel.Contains("radius"))
        {
            var lenMatch = CssLengthRegex.Match(rawValue);
            if (lenMatch.Success)
                return lenMatch.Value;
        }

        // Strip trailing parenthetical commentary like "(Inter, fallback sans-serif)" only if leading token exists
        var stripped = Regex.Replace(rawValue, @"\s*\([^)]*\)\s*$", "").Trim().Trim('"', '\'');
        return stripped;
    }

    private static bool ApplyMarkdownToken(string key, string value, bool inDarkSection, ParseState state)
    {
        if (key.Contains("radius"))
        {
            if (string.IsNullOrEmpty(state.Radius)) state.Radius = value;
            return true;
        }

        if (key.Contains("font-family") || key == "font" || key == "typeface" || key == "primary-font" || key == "body-font")
        {
            if (string.IsNullOrEmpty(state.Font)) state.Font = value;
            return true;
        }

        var isDark = inDarkSection || key.StartsWith("dark-", StringComparison.Ordinal) || key.Contains("-dark");
        var cleanKey = key.Replace("dark-", "").Replace("-dark", "").Replace("-color", "").Replace("brand-", "");

        if (isDark)
        {
            switch (cleanKey)
            {
                case "primary": state.DarkPrimary = value; return true;
                case "on-primary": case "onprimary": state.DarkOnPrimary = value; return true;
                case "background": case "bg": case "app-bg": case "canvas": state.DarkBg = value; return true;
                case "surface": case "card": case "surface-bg": state.DarkSurface = value; return true;
                case "text": case "foreground": case "on-surface": state.DarkText = value; return true;
                case "text-muted": case "muted": case "secondary-text": state.DarkTextMuted = value; return true;
                case "accent": case "info": state.DarkAccent = value; return true;
                case "success": state.DarkSuccess = value; return true;
                case "warning": state.DarkWarning = value; return true;
                case "error": case "danger": state.DarkError = value; return true;
                default: return false;
            }
        }
        else
        {
            switch (cleanKey)
            {
                case "primary": state.Primary = value; return true;
                case "on-primary": state.OnPrimary = value; return true;
                case "background": case "bg": case "app-bg": case "canvas": state.Bg = value; return true;
                case "text": case "foreground": case "on-surface": state.Text = value; return true;
                case "text-muted": case "muted": case "secondary-text": state.TextMuted = value; return true;
                case "accent": case "info": case "secondary": state.Accent = value; return true;
                case "success": state.Success = value; return true;
                case "warning": state.Warning = value; return true;
                case "error": case "danger": state.Error = value; return true;
                default: return false;
            }
        }
    }

    private static bool TryApplyProseColorLine(string line, bool inDarkSection, ParseState state)
    {
        var hexMatch = HexColorRegex.Match(line);
        if (!hexMatch.Success)
            return false;

        var hex = hexMatch.Value;
        var beforeHex = line[..hexMatch.Index].ToLowerInvariant();
        var afterHex = line[(hexMatch.Index + hexMatch.Length)..].ToLowerInvariant();

        // Prefer role description after the hex code (e.g. "- **Deep Ocean Blue** (`#1e3a8a`) - Primary brand accent"),
        // then fall back to text before the hex code if no role keywords appear after it.
        if (TryMatchProseRole(afterHex, hex, inDarkSection || Regex.IsMatch(afterHex, @"\bdark\b"), state))
            return true;

        return TryMatchProseRole(beforeHex, hex, inDarkSection || Regex.IsMatch(beforeHex, @"\bdark\b"), state);
    }

    private static void SetIfEmpty(ref string target, string value)
    {
        if (string.IsNullOrEmpty(target))
            target = value;
    }

    private static bool TryMatchProseRole(string roleText, string hex, bool isDark, ParseState state)
    {
        if (string.IsNullOrWhiteSpace(roleText))
            return false;

        if (Regex.IsMatch(roleText, @"\bon[\s-]*primary\b"))
        {
            if (isDark) SetIfEmpty(ref state.DarkOnPrimary, hex);
            else SetIfEmpty(ref state.OnPrimary, hex);
            return true;
        }

        if (Regex.IsMatch(roleText, @"\b(muted|secondary\s+text|subtle\s+text|caption\s+text)\b"))
        {
            if (isDark) SetIfEmpty(ref state.DarkTextMuted, hex);
            else SetIfEmpty(ref state.TextMuted, hex);
            return true;
        }

        if (Regex.IsMatch(roleText, @"\b(text|foreground|on[\s-]*surface|body\s+copy)\b"))
        {
            if (isDark) SetIfEmpty(ref state.DarkText, hex);
            else SetIfEmpty(ref state.Text, hex);
            return true;
        }

        if (Regex.IsMatch(roleText, @"\b(surface|card|elevated)\b"))
        {
            if (isDark)
            {
                SetIfEmpty(ref state.DarkSurface, hex);
                return true;
            }

            if (Regex.IsMatch(roleText, @"\b(background|canvas|page|app)\b"))
            {
                SetIfEmpty(ref state.Bg, hex);
                return true;
            }

            state.Additional.TryAdd("surface", hex);
            return true;
        }

        if (Regex.IsMatch(roleText, @"\b(background|canvas|backdrop|app[\s-]*bg|page[\s-]*bg|bg)\b"))
        {
            if (isDark) SetIfEmpty(ref state.DarkBg, hex);
            else SetIfEmpty(ref state.Bg, hex);
            return true;
        }

        if (Regex.IsMatch(roleText, @"\b(success|positive)\b"))
        {
            if (isDark) SetIfEmpty(ref state.DarkSuccess, hex);
            else SetIfEmpty(ref state.Success, hex);
            return true;
        }

        if (Regex.IsMatch(roleText, @"\b(warning|caution)\b"))
        {
            if (isDark) SetIfEmpty(ref state.DarkWarning, hex);
            else SetIfEmpty(ref state.Warning, hex);
            return true;
        }

        if (Regex.IsMatch(roleText, @"\b(error|danger|destructive)\b"))
        {
            if (isDark) SetIfEmpty(ref state.DarkError, hex);
            else SetIfEmpty(ref state.Error, hex);
            return true;
        }

        if (Regex.IsMatch(roleText, @"\b(primary|brand)\b"))
        {
            if (isDark) SetIfEmpty(ref state.DarkPrimary, hex);
            else SetIfEmpty(ref state.Primary, hex);
            return true;
        }

        if (Regex.IsMatch(roleText, @"\b(accent|secondary|info)\b"))
        {
            if (isDark) SetIfEmpty(ref state.DarkAccent, hex);
            else SetIfEmpty(ref state.Accent, hex);
            return true;
        }

        return false;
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
                    case "on-primary": case "onprimary": state.DarkOnPrimary = val; break;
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
                    case "on-primary": case "onprimary": state.OnPrimary = val; break;
                    case "background": case "bg": state.Bg = val; break;
                    case "text": state.Text = val; break;
                    case "text-muted": case "textmuted": state.TextMuted = val; break;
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
        public string DarkOnPrimary = string.Empty;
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
            AdditionalTokens: Additional,
            DarkOnPrimaryColor: string.IsNullOrWhiteSpace(DarkOnPrimary) ? null : DarkOnPrimary);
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

        if (!string.IsNullOrEmpty(tokens.OnPrimaryColor))
            theme.OnPrimaryColor = tokens.OnPrimaryColor;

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

        if (!string.IsNullOrEmpty(tokens.DarkOnPrimaryColor))
            theme.Dark.OnPrimaryColor = tokens.DarkOnPrimaryColor;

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
        if (!string.IsNullOrEmpty(tokens.OnPrimaryColor))
            sb.AppendLine($"  --tento-on-primary: {tokens.OnPrimaryColor};");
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
        if (!string.IsNullOrEmpty(tokens.DarkOnPrimaryColor))
            sb.AppendLine($"  --tento-on-primary: {tokens.DarkOnPrimaryColor};");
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
