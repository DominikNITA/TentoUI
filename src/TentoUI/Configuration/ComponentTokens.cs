using System.Text;

namespace TentoUI;

/// <summary>
/// Component-level design token overrides for specific TentoUI component families.
/// </summary>
public class ComponentTokensOptions
{
    /// <summary>Gets or sets token overrides for <c>Button</c> components.</summary>
    public ButtonTokenOptions Button { get; set; } = new();

    /// <summary>Gets or sets token overrides for <c>Input</c> components.</summary>
    public InputTokenOptions Input { get; set; } = new();

    /// <summary>Gets or sets token overrides for <c>Table</c> components.</summary>
    public TableTokenOptions Table { get; set; } = new();

    /// <summary>Gets or sets token overrides for <c>Card</c> components.</summary>
    public CardTokenOptions Card { get; set; } = new();

    /// <summary>Gets or sets token overrides for <c>Modal</c> components.</summary>
    public ModalTokenOptions Modal { get; set; } = new();

    internal void AppendCssVariables(StringBuilder sb)
    {
        Button.AppendCssVariables(sb);
        Input.AppendCssVariables(sb);
        Table.AppendCssVariables(sb);
        Card.AppendCssVariables(sb);
        Modal.AppendCssVariables(sb);
    }

    internal ComponentTokensOptions MergeOnto(ComponentTokensOptions parent) => new()
    {
        Button = Button.MergeOnto(parent.Button),
        Input = Input.MergeOnto(parent.Input),
        Table = Table.MergeOnto(parent.Table),
        Card = Card.MergeOnto(parent.Card),
        Modal = Modal.MergeOnto(parent.Modal)
    };

    internal static void AppendIfPresent(StringBuilder sb, string cssVariable, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            sb.Append($"{cssVariable}: {value}; ");
    }

    internal static void AppendCustomTokens(StringBuilder sb, string componentPrefix, Dictionary<string, string> customTokens)
    {
        foreach (var (key, value) in customTokens)
        {
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(value))
                continue;

            var tokenKey = key.StartsWith("--", StringComparison.Ordinal)
                ? key
                : $"--tento-{componentPrefix}-{key}";
            sb.Append($"{tokenKey}: {value}; ");
        }
    }

    internal static Dictionary<string, string> MergeCustomTokens(
        Dictionary<string, string> parentTokens,
        Dictionary<string, string> childTokens)
    {
        var merged = new Dictionary<string, string>(parentTokens, StringComparer.OrdinalIgnoreCase);
        foreach (var (k, v) in childTokens)
        {
            merged[k] = v;
        }
        return merged;
    }
}

/// <summary>
/// Design token overrides for <c>Button</c> components.
/// </summary>
public class ButtonTokenOptions
{
    /// <summary>Gets or sets the button border radius CSS value.</summary>
    public string? BorderRadius { get; set; }

    /// <summary>Gets or sets the small button height CSS value.</summary>
    public string? HeightSm { get; set; }

    /// <summary>Gets or sets the medium button height CSS value.</summary>
    public string? HeightMd { get; set; }

    /// <summary>Gets or sets the large button height CSS value.</summary>
    public string? HeightLg { get; set; }

    /// <summary>Gets or sets the small button horizontal padding CSS value.</summary>
    public string? PaddingXSm { get; set; }

    /// <summary>Gets or sets the medium button horizontal padding CSS value.</summary>
    public string? PaddingXMd { get; set; }

    /// <summary>Gets or sets the large button horizontal padding CSS value.</summary>
    public string? PaddingXLg { get; set; }

    /// <summary>Gets or sets the button background color CSS value.</summary>
    public string? BackgroundColor { get; set; }

    /// <summary>Gets or sets the button text color CSS value.</summary>
    public string? TextColor { get; set; }

    /// <summary>Gets or sets the button border color CSS value.</summary>
    public string? BorderColor { get; set; }

    /// <summary>Gets or sets custom CSS variable overrides scoped to buttons.</summary>
    public Dictionary<string, string> CustomTokens { get; set; } = new();

    internal void AppendCssVariables(StringBuilder sb)
    {
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-button-radius", BorderRadius);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-button-height-sm", HeightSm);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-button-height-md", HeightMd);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-button-height-lg", HeightLg);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-button-padding-x-sm", PaddingXSm);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-button-padding-x-md", PaddingXMd);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-button-padding-x-lg", PaddingXLg);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-button-bg", BackgroundColor);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-button-text", TextColor);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-button-border", BorderColor);
        ComponentTokensOptions.AppendCustomTokens(sb, "button", CustomTokens);
    }

    internal ButtonTokenOptions MergeOnto(ButtonTokenOptions parent) => new()
    {
        BorderRadius = BorderRadius ?? parent.BorderRadius,
        HeightSm = HeightSm ?? parent.HeightSm,
        HeightMd = HeightMd ?? parent.HeightMd,
        HeightLg = HeightLg ?? parent.HeightLg,
        PaddingXSm = PaddingXSm ?? parent.PaddingXSm,
        PaddingXMd = PaddingXMd ?? parent.PaddingXMd,
        PaddingXLg = PaddingXLg ?? parent.PaddingXLg,
        BackgroundColor = BackgroundColor ?? parent.BackgroundColor,
        TextColor = TextColor ?? parent.TextColor,
        BorderColor = BorderColor ?? parent.BorderColor,
        CustomTokens = ComponentTokensOptions.MergeCustomTokens(parent.CustomTokens, CustomTokens)
    };
}

/// <summary>
/// Design token overrides for <c>Input</c> components.
/// </summary>
public class InputTokenOptions
{
    /// <summary>Gets or sets the input border radius CSS value.</summary>
    public string? BorderRadius { get; set; }

    /// <summary>Gets or sets the small input height CSS value.</summary>
    public string? HeightSm { get; set; }

    /// <summary>Gets or sets the medium input height CSS value.</summary>
    public string? HeightMd { get; set; }

    /// <summary>Gets or sets the large input height CSS value.</summary>
    public string? HeightLg { get; set; }

    /// <summary>Gets or sets the input horizontal padding CSS value.</summary>
    public string? PaddingX { get; set; }

    /// <summary>Gets or sets the input background color CSS value.</summary>
    public string? BackgroundColor { get; set; }

    /// <summary>Gets or sets the input text color CSS value.</summary>
    public string? TextColor { get; set; }

    /// <summary>Gets or sets the input border color CSS value.</summary>
    public string? BorderColor { get; set; }

    /// <summary>Gets or sets custom CSS variable overrides scoped to inputs.</summary>
    public Dictionary<string, string> CustomTokens { get; set; } = new();

    internal void AppendCssVariables(StringBuilder sb)
    {
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-input-radius", BorderRadius);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-input-height-sm", HeightSm);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-input-height-md", HeightMd);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-input-height-lg", HeightLg);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-input-padding-x", PaddingX);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-input-bg", BackgroundColor);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-input-text", TextColor);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-input-border", BorderColor);
        ComponentTokensOptions.AppendCustomTokens(sb, "input", CustomTokens);
    }

    internal InputTokenOptions MergeOnto(InputTokenOptions parent) => new()
    {
        BorderRadius = BorderRadius ?? parent.BorderRadius,
        HeightSm = HeightSm ?? parent.HeightSm,
        HeightMd = HeightMd ?? parent.HeightMd,
        HeightLg = HeightLg ?? parent.HeightLg,
        PaddingX = PaddingX ?? parent.PaddingX,
        BackgroundColor = BackgroundColor ?? parent.BackgroundColor,
        TextColor = TextColor ?? parent.TextColor,
        BorderColor = BorderColor ?? parent.BorderColor,
        CustomTokens = ComponentTokensOptions.MergeCustomTokens(parent.CustomTokens, CustomTokens)
    };
}

/// <summary>
/// Design token overrides for <c>Table</c> components.
/// </summary>
public class TableTokenOptions
{
    /// <summary>Gets or sets the table background color CSS value.</summary>
    public string? BackgroundColor { get; set; }

    /// <summary>Gets or sets the table header background color CSS value.</summary>
    public string? HeaderBackgroundColor { get; set; }

    /// <summary>Gets or sets the table header text color CSS value.</summary>
    public string? HeaderTextColor { get; set; }

    /// <summary>Gets or sets the table border color CSS value.</summary>
    public string? BorderColor { get; set; }

    /// <summary>Gets or sets the table row hover background color CSS value.</summary>
    public string? RowHoverBackgroundColor { get; set; }

    /// <summary>Gets or sets the table cell horizontal padding CSS value.</summary>
    public string? CellPaddingX { get; set; }

    /// <summary>Gets or sets the table cell vertical padding CSS value.</summary>
    public string? CellPaddingY { get; set; }

    /// <summary>Gets or sets the table border radius CSS value.</summary>
    public string? BorderRadius { get; set; }

    /// <summary>Gets or sets custom CSS variable overrides scoped to tables.</summary>
    public Dictionary<string, string> CustomTokens { get; set; } = new();

    internal void AppendCssVariables(StringBuilder sb)
    {
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-table-bg", BackgroundColor);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-table-header-bg", HeaderBackgroundColor);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-table-header-text", HeaderTextColor);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-table-border", BorderColor);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-table-row-hover-bg", RowHoverBackgroundColor);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-table-cell-padding-x", CellPaddingX);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-table-cell-padding-y", CellPaddingY);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-table-radius", BorderRadius);
        ComponentTokensOptions.AppendCustomTokens(sb, "table", CustomTokens);
    }

    internal TableTokenOptions MergeOnto(TableTokenOptions parent) => new()
    {
        BackgroundColor = BackgroundColor ?? parent.BackgroundColor,
        HeaderBackgroundColor = HeaderBackgroundColor ?? parent.HeaderBackgroundColor,
        HeaderTextColor = HeaderTextColor ?? parent.HeaderTextColor,
        BorderColor = BorderColor ?? parent.BorderColor,
        RowHoverBackgroundColor = RowHoverBackgroundColor ?? parent.RowHoverBackgroundColor,
        CellPaddingX = CellPaddingX ?? parent.CellPaddingX,
        CellPaddingY = CellPaddingY ?? parent.CellPaddingY,
        BorderRadius = BorderRadius ?? parent.BorderRadius,
        CustomTokens = ComponentTokensOptions.MergeCustomTokens(parent.CustomTokens, CustomTokens)
    };
}

/// <summary>
/// Design token overrides for <c>Card</c> components.
/// </summary>
public class CardTokenOptions
{
    /// <summary>Gets or sets the card background color CSS value.</summary>
    public string? BackgroundColor { get; set; }

    /// <summary>Gets or sets the card border color CSS value.</summary>
    public string? BorderColor { get; set; }

    /// <summary>Gets or sets the card border radius CSS value.</summary>
    public string? BorderRadius { get; set; }

    /// <summary>Gets or sets the card body padding CSS value.</summary>
    public string? Padding { get; set; }

    /// <summary>Gets or sets the card box-shadow CSS value.</summary>
    public string? Shadow { get; set; }

    /// <summary>Gets or sets custom CSS variable overrides scoped to cards.</summary>
    public Dictionary<string, string> CustomTokens { get; set; } = new();

    internal void AppendCssVariables(StringBuilder sb)
    {
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-card-bg", BackgroundColor);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-card-border", BorderColor);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-card-radius", BorderRadius);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-card-padding", Padding);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-card-shadow", Shadow);
        ComponentTokensOptions.AppendCustomTokens(sb, "card", CustomTokens);
    }

    internal CardTokenOptions MergeOnto(CardTokenOptions parent) => new()
    {
        BackgroundColor = BackgroundColor ?? parent.BackgroundColor,
        BorderColor = BorderColor ?? parent.BorderColor,
        BorderRadius = BorderRadius ?? parent.BorderRadius,
        Padding = Padding ?? parent.Padding,
        Shadow = Shadow ?? parent.Shadow,
        CustomTokens = ComponentTokensOptions.MergeCustomTokens(parent.CustomTokens, CustomTokens)
    };
}

/// <summary>
/// Design token overrides for <c>Modal</c> components.
/// </summary>
public class ModalTokenOptions
{
    /// <summary>Gets or sets the modal background color CSS value.</summary>
    public string? BackgroundColor { get; set; }

    /// <summary>Gets or sets the modal border color CSS value.</summary>
    public string? BorderColor { get; set; }

    /// <summary>Gets or sets the modal border radius CSS value.</summary>
    public string? BorderRadius { get; set; }

    /// <summary>Gets or sets the modal header padding CSS value.</summary>
    public string? HeaderPadding { get; set; }

    /// <summary>Gets or sets the modal body padding CSS value.</summary>
    public string? BodyPadding { get; set; }

    /// <summary>Gets or sets the modal footer padding CSS value.</summary>
    public string? FooterPadding { get; set; }

    /// <summary>Gets or sets the modal box-shadow CSS value.</summary>
    public string? Shadow { get; set; }

    /// <summary>Gets or sets custom CSS variable overrides scoped to modals.</summary>
    public Dictionary<string, string> CustomTokens { get; set; } = new();

    internal void AppendCssVariables(StringBuilder sb)
    {
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-modal-bg", BackgroundColor);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-modal-border", BorderColor);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-modal-radius", BorderRadius);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-modal-header-padding", HeaderPadding);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-modal-body-padding", BodyPadding);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-modal-footer-padding", FooterPadding);
        ComponentTokensOptions.AppendIfPresent(sb, "--tento-modal-shadow", Shadow);
        ComponentTokensOptions.AppendCustomTokens(sb, "modal", CustomTokens);
    }

    internal ModalTokenOptions MergeOnto(ModalTokenOptions parent) => new()
    {
        BackgroundColor = BackgroundColor ?? parent.BackgroundColor,
        BorderColor = BorderColor ?? parent.BorderColor,
        BorderRadius = BorderRadius ?? parent.BorderRadius,
        HeaderPadding = HeaderPadding ?? parent.HeaderPadding,
        BodyPadding = BodyPadding ?? parent.BodyPadding,
        FooterPadding = FooterPadding ?? parent.FooterPadding,
        Shadow = Shadow ?? parent.Shadow,
        CustomTokens = ComponentTokensOptions.MergeCustomTokens(parent.CustomTokens, CustomTokens)
    };
}
