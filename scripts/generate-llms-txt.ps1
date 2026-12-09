<#
.SYNOPSIS
  Auto-generates the full exported component catalog in src/TentoUI.Docs/wwwroot/llms.txt and
  bundles llms.txt + all 3 AI skills into src/TentoUI.Docs/wwwroot/llms-full.txt.
#>
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$tentoSrc = Join-Path $root 'src/TentoUI'
$llmsShort = Join-Path $root 'src/TentoUI.Docs/wwwroot/llms.txt'
$skillComponents = Join-Path $root '.skills/tentoui-components/SKILL.md'
$skillTailwind = Join-Path $root '.skills/tentoui-tailwind-setup/SKILL.md'
$skillDesignSystem = Join-Path $root '.skills/tentoui-design-system/SKILL.md'
$outFull = Join-Path $root 'src/TentoUI.Docs/wwwroot/llms-full.txt'

# Discover all Razor components + public non-abstract C# IComponent classes so the catalog never drifts
$catalog = [ordered]@{
    'Configuration & Theming' = New-Object System.Collections.Generic.List[string]
    'General'                 = New-Object System.Collections.Generic.List[string]
    'Layout'                  = New-Object System.Collections.Generic.List[string]
    'Navigation'              = New-Object System.Collections.Generic.List[string]
    'DataEntry'               = New-Object System.Collections.Generic.List[string]
    'DataDisplay'             = New-Object System.Collections.Generic.List[string]
    'Feedback'                = New-Object System.Collections.Generic.List[string]
    'Other'                   = New-Object System.Collections.Generic.List[string]
}

$razorFiles = Get-ChildItem -Path $tentoSrc -Recurse -Filter *.razor | Where-Object { $_.Name -ne '_Imports.razor' }
foreach ($f in $razorFiles) {
    $name = [System.IO.Path]::GetFileNameWithoutExtension($f.Name)
    $rel = $f.FullName.Substring($tentoSrc.Length).Replace('\', '/')
    if ($rel -like '/Configuration/*') { $catalog['Configuration & Theming'].Add($name) }
    elseif ($rel -like '/Components/General/*') { $catalog['General'].Add($name) }
    elseif ($rel -like '/Components/Layout/*') { $catalog['Layout'].Add($name) }
    elseif ($rel -like '/Components/Navigation/*') { $catalog['Navigation'].Add($name) }
    elseif ($rel -like '/Components/DataEntry/*') { $catalog['DataEntry'].Add($name) }
    elseif ($rel -like '/Components/DataDisplay/*') { $catalog['DataDisplay'].Add($name) }
    elseif ($rel -like '/Components/Feedback/*') { $catalog['Feedback'].Add($name) }
    else { $catalog['Other'].Add($name) }
}

# Also include pure-C# IComponent / ComponentBase subclasses and component aliases (e.g., Table columns, InputOTP, NumberInput)
$knownComponentNames = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::Ordinal)
foreach ($baseName in @('ComponentBase', 'ColumnBase', 'TentoComponentBase', 'TentoInputBase', 'IComponent')) {
    [void]$knownComponentNames.Add($baseName)
}
foreach ($kv in $catalog.GetEnumerator()) {
    foreach ($n in $kv.Value) { [void]$knownComponentNames.Add($n) }
}

$csCandidates = New-Object System.Collections.Generic.List[object]
$csFiles = Get-ChildItem -Path (Join-Path $tentoSrc 'Components') -Recurse -Filter *.cs
foreach ($f in $csFiles) {
    $raw = [System.IO.File]::ReadAllText($f.FullName)
    $rel = $f.FullName.Substring($tentoSrc.Length).Replace('\', '/')
    foreach ($m in [regex]::Matches($raw, 'public\s+(?!abstract\s+|static\s+)(?:sealed\s+|partial\s+)?class\s+([A-Za-z_][A-Za-z0-9_]*)(?:<[^>]+>)?\s*:\s*([^{]+)')) {
        $clsName = $m.Groups[1].Value
        $bases = $m.Groups[2].Value
        $baseTokens = [regex]::Matches($bases, '\b([A-Za-z_][A-Za-z0-9_]*)\b') | ForEach-Object { $_.Groups[1].Value }
        $csCandidates.Add([PSCustomObject]@{ Name = $clsName; Rel = $rel; BaseTokens = @($baseTokens) })
    }
}

$changed = $true
while ($changed) {
    $changed = $false
    foreach ($c in $csCandidates) {
        if ($knownComponentNames.Contains($c.Name)) { continue }
        $inheritsComponent = $false
        foreach ($bt in $c.BaseTokens) {
            if ($knownComponentNames.Contains($bt)) {
                $inheritsComponent = $true
                break
            }
        }
        if ($inheritsComponent) {
            $bucket = if ($c.Rel -like '/Components/General/*') { 'General' }
                elseif ($c.Rel -like '/Components/Layout/*') { 'Layout' }
                elseif ($c.Rel -like '/Components/Navigation/*') { 'Navigation' }
                elseif ($c.Rel -like '/Components/DataEntry/*') { 'DataEntry' }
                elseif ($c.Rel -like '/Components/DataDisplay/*') { 'DataDisplay' }
                elseif ($c.Rel -like '/Components/Feedback/*') { 'Feedback' }
                else { 'Other' }
            if (-not $catalog[$bucket].Contains($c.Name)) {
                $catalog[$bucket].Add($c.Name)
            }
            [void]$knownComponentNames.Add($c.Name)
            $changed = $true
        }
    }
}

$totalComponents = 0
$catalogLines = New-Object System.Collections.Generic.List[string]
foreach ($kv in $catalog.GetEnumerator()) {
    $sorted = $kv.Value | Sort-Object -Unique
    if ($sorted.Count -eq 0) { continue }
    $totalComponents += $sorted.Count
    $catalogLines.Add("- **$($kv.Key)** ($($sorted.Count)): $($sorted -join ', ')")
}

$llmsTemplate = @'
# TentoUI

> Modern Blazor UI Component Library styled with Tailwind CSS v4 for .NET 10, focused on clean design, runtime theming, WCAG 2.1 AA accessibility, and component extendability.

## Overview
- Framework: .NET 10 Blazor (InteractiveServer, InteractiveWebAssembly, InteractiveAuto)
- Styling: Tailwind CSS v4 CSS-first engine with `@theme` bridge and design tokens (`--tento-*`)
- Component Catalog: __TOTAL_COMPONENTS__ components (General, Layout, Navigation, Data Entry, Data Display, Feedback, Configuration)
- Full LLM Reference: `/llms-full.txt`
- Version Manifest: `/versions.json`

## Quick Start
```bash
dotnet add package TentoUI
npm install -D tailwindcss @tailwindcss/cli
```

In `Program.cs`:
```csharp
builder.Services.AddTentoUI();
```

In `_Imports.razor`:
```razor
@using TentoUI
@using TentoUI.Configuration
```

In `Styles/app.tailwind.css`:
```css
@import "tailwindcss";
@import "../tailwind/tentoui/tentoui.theme.css";
@source "../tailwind/tentoui/tentoui.classes.txt";
@source "../Components/**/*.razor";
@source "../Pages/**/*.razor";
```

In `<head>` (`App.razor` or `index.html`):
```html
<link rel="stylesheet" href="_content/TentoUI/tentoui.min.css" />
<link rel="stylesheet" href="css/tailwind.min.css" />
<!-- Optional: TentoJsModule auto-imports tentoui.js on demand. If preloading manually, type="module" is required: -->
<!-- <script type="module" src="_content/TentoUI/tentoui.js"></script> -->
```

In `MainLayout.razor`:
```razor
<TentoConfigProvider>
    @Body
    <ModalHost />
    <NotificationHost />
    <MessageHost />
</TentoConfigProvider>
```

## AI Agent Skills
Run in your project root:
```bash
dotnet msbuild -t:TentoUIInstallSkills
```
This unpacks all 3 skills (`tentoui-components`, `tentoui-tailwind-setup`, `tentoui-design-system`) for AI agents.

## Complete Exported Component Catalog (__TOTAL_COMPONENTS__ Components)
__CATALOG_LINES__
'@

$llmsContent = $llmsTemplate.Replace('__TOTAL_COMPONENTS__', "$totalComponents").Replace('__CATALOG_LINES__', ($catalogLines -join "`n"))

[System.IO.File]::WriteAllText($llmsShort, $llmsContent.Trim() + "`n", [System.Text.UTF8Encoding]::new($false))

$sections = @(
    "# TentoUI - Complete AI & LLM Reference (llms-full.txt)",
    "",
    ([System.IO.File]::ReadAllText($llmsShort)).Trim(),
    "",
    "---",
    "",
    ([System.IO.File]::ReadAllText($skillComponents)).Trim(),
    "",
    "---",
    "",
    ([System.IO.File]::ReadAllText($skillTailwind)).Trim(),
    "",
    "---",
    "",
    ([System.IO.File]::ReadAllText($skillDesignSystem)).Trim()
)

[System.IO.File]::WriteAllText($outFull, ($sections -join "`n") + "`n", [System.Text.UTF8Encoding]::new($false))
Write-Host "Generated $llmsShort and $outFull ($totalComponents components)."
