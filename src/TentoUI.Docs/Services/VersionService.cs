using System.Net.Http.Json;

namespace TentoUI.Docs.Services;

public record DocVersion(
    string Version,
    string Label,
    string Path,
    bool IsLatest = false,
    bool IsPreview = false,
    string? ReleaseDate = null,
    string? Notes = null,
    bool IsLegacy = false);

public class VersionService
{
    private List<DocVersion> _versions =
    [
        new("1.0.16", "v1.0.16", "/", IsLatest: true, ReleaseDate: "December 2026", Notes: "CSS-variable 24-column responsive Row/Col grid with exact pixel gutters, GridCol & TypographyLink aliases for .NET 10/11 RZ1042, dark-mode --tento-on-primary auto-contrast & DarkOnPrimaryColor, FilterBuilder/Calendar contrast fixes, and PromptInput ARIA button fix"),
        new("1.0.15", "v1.0.15", "/v1.0.15/", ReleaseDate: "December 2026", Notes: "Full 2,506+ Lucide icon pack (lazy GZip embedded pack & IconNames), SplitterPanel double-render fix, CommandPalette auto Ctrl+K shortcut, MenuGroup dark-sidebar & BreadcrumbItem contrast fixes, Sider Breakpoint listener, OnPrimaryColor & --tento-on-primary auto contrast, slot *Template aliases, SimpleSelect<TValue> + SelectOption, and FilterBuilder.OnApplyRules"),
        new("1.0.14", "v1.0.14", "/v1.0.14/", ReleaseDate: "December 2026", Notes: "Final WCAG 2.1 AA ARIA & contrast polish, DesignTokensParser Stitch prose support & DesignTokens.ToTentoTheme(), complete PlPL localization, skills & llms.txt fixes, and Docs VersionService manifest sync fix"),
        new("1.0.13", "v1.0.13", "/v1.0.13/", ReleaseDate: "December 2026", Notes: "Full WCAG 2.1 AA remediation & Playwright axe-core CI gate, dark-mode token & contrast fixes, IModalService.ShowAsync<TComponent> dialog hosting, hardened DesignTokensParser, complete TentoLocale presets & IStringLocalizer bridge, 100% XML documentation coverage, and cleaned tentoui.js"),
        new("1.0.12", "v1.0.12", "/v1.0.12/", ReleaseDate: "December 2026", Notes: "Dark-theme modal surface fix, Polish localization, DateOnly support and SelectTime for DatePicker, and Sparkline API cleanup"),
        new("1.0.11", "v1.0.11", "/v1.0.11/", ReleaseDate: "November 2026", Notes: "StepperForm Ghost mode & TentoLocale/Compact density support, Modal/Drawer unmount & focus-trap hardening, nested ModalHost z-index stacking, global pointer cursor fix, and lazy-loaded LucideIcons pack"),
        new("1.0.10", "v1.0.10", "/v1.0.10/", ReleaseDate: "November 2026", Notes: "JS interop ES module hardening, Table/MarkupRenderer decomposition, YamlDotNet DesignTokensParser, ThemeMode/DensityMode/ComponentTokens, InputVariant, TentoLocale, SpaceCompact, Masonry, StatisticCountdown, CardMeta, BadgeRibbon, CheckableTag, PageHeader, and Playwright E2E CI gate"),
        new("1.0.9", "v1.0.9", "/v1.0.9/", ReleaseDate: "November 2026", Notes: "Default Purple brand theme, tentoui-design-system AI skill, clean design and component extendability refocus"),
        new("1.0.8", "v1.0.8", "/v1.0.8/", ReleaseDate: "November 2026", Notes: "Modal focus trap & Escape direct JSInterop, full WCAG 2.1 AA docs contrast remediation, BadgeStatus tokens, Rate half-stars, Statistic affixes"),
        new("1.0.7", "v1.0.7", "/v1.0.7/", ReleaseDate: "November 2026", Notes: "Quality Hardening & WCAG 2.1 AA: Switch/Progress/Gauge a11y, Carousel/Splitter ARIA fixes, BadgeStatus enum, Rate decimal/half-stars, Statistic PrefixText/SuffixText, AddTentoUI theme overload, NumberInput collision alias"),
        new("1.0.6", "v1.0.6", "/v1.0.6/", ReleaseDate: "November 2026", Notes: "Maintenance release"),
        new("1.0.5", "v1.0.5", "/v1.0.5/", ReleaseDate: "November 2026", Notes: "Maintenance release"),
        new("1.0.4", "v1.0.4", "/v1.0.4/", ReleaseDate: "November 2026", Notes: "Responsive layout & Quick Search enhancements"),
        new("1.0.3", "v1.0.3", "/v1.0.3/", ReleaseDate: "November 2026", Notes: "FormWizard, StepperForm, AudioPlayer, Voiceform, and Kanban Drag & Drop"),
        new("1.0.2", "v1.0.2", "/v1.0.2/", ReleaseDate: "November 2026", Notes: "Tour target tracking & spotlight mask, Modal numeric width fixes, Tooltip styling"),
        new("1.0.1", "v1.0.1", "/v1.0.1/", ReleaseDate: "November 2026", Notes: "Icon spin speed, ContextMenu & docs enhancements"),
        new("1.0.0", "v1.0.0", "/v1.0/", ReleaseDate: "October 2026", Notes: "Production General Availability"),
        new("1.1.0-preview", "v1.1.0 (Next)", "/next/", IsPreview: true, ReleaseDate: "November 2026", Notes: "Upcoming feature preview"),
        new("0.9.0", "v0.9.0", "/v0.9/", ReleaseDate: "September 2026", Notes: "Initial release (Legacy)", IsLegacy: true)
    ];

    public IReadOnlyList<DocVersion> AvailableVersions => _versions;

    public DocVersion CurrentVersion { get; private set; }

    public bool IsLoadedFromManifest { get; private set; }

    public event Action? OnVersionChanged;

    public VersionService()
    {
        CurrentVersion = _versions.First(v => v.IsLatest);
    }

    public async Task LoadVersionsAsync(HttpClient? httpClient, string? currentUri = null)
    {
        if (httpClient != null && !IsLoadedFromManifest)
        {
            try
            {
                var fetched = await httpClient.GetFromJsonAsync<List<DocVersion>>("versions.json");
                if (fetched is { Count: > 0 })
                {
                    _versions = fetched;
                    IsLoadedFromManifest = true;
                }
            }
            catch
            {
                // Fallback to built-in versions when running in local dev or offline bUnit tests
            }
        }

        if (!string.IsNullOrWhiteSpace(currentUri))
        {
            DetectVersionFromUri(currentUri);
        }
        else
        {
            CurrentVersion = _versions.FirstOrDefault(v => v.IsLatest) ?? _versions[0];
        }

        OnVersionChanged?.Invoke();
    }

    public void DetectVersionFromUri(string uri)
    {
        if (string.IsNullOrWhiteSpace(uri))
        {
            CurrentVersion = _versions.FirstOrDefault(v => v.IsLatest) ?? _versions[0];
            return;
        }

        foreach (var v in _versions)
        {
            var trimmedPath = v.Path.Trim('/');
            if (!string.IsNullOrEmpty(trimmedPath) &&
                (uri.Contains($"/{trimmedPath}/", StringComparison.OrdinalIgnoreCase) ||
                 uri.EndsWith($"/{trimmedPath}", StringComparison.OrdinalIgnoreCase)))
            {
                CurrentVersion = v;
                return;
            }
        }

        CurrentVersion = _versions.FirstOrDefault(v => v.IsLatest) ?? _versions[0];
    }

    public void SetVersion(DocVersion version)
    {
        if (CurrentVersion != version)
        {
            CurrentVersion = version;
            OnVersionChanged?.Invoke();
        }
    }

    public void SwitchToLatest()
    {
        var latest = _versions.FirstOrDefault(v => v.IsLatest) ?? _versions[0];
        SetVersion(latest);
    }

    /// <summary>
    /// Computes the cross-version route preserving the current relative page path.
    /// For example, switching from v1.0 to v1.1 on "components/table" yields "/next/components/table".
    /// </summary>
    public static string GetVersionRoute(DocVersion targetVersion, string currentRelativePath)
    {
        var cleanRel = (currentRelativePath ?? string.Empty).TrimStart('/');

        // Strip any existing version prefix from relative path if present
        cleanRel = System.Text.RegularExpressions.Regex.Replace(
            cleanRel,
            @"^(v\d+\.\d+(?:\.\d+)?|next|preview|latest)/",
            string.Empty,
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        var basePath = string.IsNullOrWhiteSpace(targetVersion.Path)
            ? "/"
            : $"/{targetVersion.Path.Trim('/')}/";

        return $"{basePath}{cleanRel}";
    }
}
