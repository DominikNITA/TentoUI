<#
.SYNOPSIS
  Regenerates src/TentoUI/tailwind/tentoui.classes.txt - the Tailwind class manifest shipped in the TentoUI package.

.DESCRIPTION
  TentoUI ships compiled assemblies, so consuming apps cannot point Tailwind at the component .razor sources.
  Instead the package ships a plain-text manifest of every candidate utility class used by the components.
  Consumers add it as a Tailwind @source. Run this script whenever component markup changes.
#>
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$src = Join-Path $root 'src/TentoUI'
$out = Join-Path $src 'tailwind/tentoui.classes.txt'
New-Item -ItemType Directory -Force (Split-Path $out) | Out-Null

$files = Get-ChildItem $src -Recurse -Include *.razor, *.cs |
    Where-Object {
        $_.FullName -notmatch '[\\/](bin|obj)[\\/]' -and
        $_.Name -notlike 'IconNames*.cs' -and
        $_.Name -ne 'LucideIcons.cs'
    }

# Single-pass lexer for comments and string literals (PS 5.1+ compatible).
# Comments are matched first so /* or // inside string literals are preserved,
# and string literals inside comments are skipped.
$lexerPattern = '(?s)@\*.*?\*@|/\*.*?\*/|//[^\r\n]*|(?<verbatim>@"(?:""|[^"])*")|(?<interp>\$"(?:\\.|[^"\\{]|\{(?:[^{}"]|"(?:\\.|[^"\\])*")*\})*")|(?<str>"(?:\\.|[^"\\])*")'
$lexerRegex = [regex]::new($lexerPattern)

# Razor class="..." or *Class="..." attributes (including @(...) expressions with balanced parens).
$razorClassPattern = '(?is)\b(?:[a-z0-9_-]*class)\s*=\s*"(?<val>(?:[^"@]|@(?!\()|@\((?:[^()]|(?<p>\()|(?<-p>\)))*(?(p)(?!))\))*)"'
$razorClassRegex = [regex]::new($razorClassPattern)
$razorExprRegex = [regex]::new('@\((?:[^()]|(?<p>\()|(?<-p>\)))*(?(p)(?!))\)')

$innerStrRegex = [regex]::new('"(?:\\.|[^"\\])*"')
$interpExprRegex = [regex]::new('\{(?:[^{}"]|"(?:\\.|[^"\\])*")*\}')

$candidateStrings = [System.Collections.Generic.List[string]]::new()

foreach ($f in $files) {
    $raw = Get-Content $f.FullName -Raw
    if ([string]::IsNullOrWhiteSpace($raw)) { continue }

    # Strip top-level using/namespace directive lines before scanning
    $cleaned = [regex]::Replace($raw, '(?m)^\s*(?:using|namespace)\s+[^;{]+;\s*$', '')

    if ($f.Extension -eq '.razor') {
        # Strip Razor comments before attribute extraction
        $noRazorComments = [regex]::Replace($cleaned, '(?s)@\*.*?\*@', '')
        foreach ($m in $razorClassRegex.Matches($noRazorComments)) {
            $attrVal = $m.Groups['val'].Value
            # Keep static outer classes by removing @(...) blocks
            $staticPart = $razorExprRegex.Replace($attrVal, ' ')
            if (-not [string]::IsNullOrWhiteSpace($staticPart)) {
                $candidateStrings.Add($staticPart)
            }
        }
    }

    foreach ($m in $lexerRegex.Matches($cleaned)) {
        if ($m.Groups['verbatim'].Success) {
            $val = $m.Groups['verbatim'].Value
            $candidateStrings.Add($val.Substring(2, $val.Length - 3).Replace('""', '"'))
        }
        elseif ($m.Groups['interp'].Success) {
            $val = $m.Groups['interp'].Value
            $body = $val.Substring(2, $val.Length - 3)
            # Extract nested string literals inside { ... } interpolation expressions
            foreach ($exprMatch in $interpExprRegex.Matches($body)) {
                foreach ($inner in $innerStrRegex.Matches($exprMatch.Value)) {
                    $s = $inner.Value
                    $candidateStrings.Add($s.Substring(1, $s.Length - 2))
                }
            }
            # Remove { ... } expressions and keep static outer class text
            $staticBody = $interpExprRegex.Replace($body, ' ')
            $candidateStrings.Add($staticBody)
        }
        elseif ($m.Groups['str'].Success) {
            $val = $m.Groups['str'].Value
            $candidateStrings.Add($val.Substring(1, $val.Length - 2))
        }
    }
}

$tokenSet = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
$bracketStripRegex = [regex]::new('\[[^\]]*\]')

foreach ($s in $candidateStrings) {
    foreach ($tok in ($s -split '\s+')) {
        if ($tok.Length -lt 2 -or $tok.Length -gt 100) { continue }
        if ($tok -cnotmatch '^(?:[a-z!@\-]|\[|2xl:)[A-Za-z0-9:\-\/\[\]\.%_!#,()=&>*@+'']*$') { continue }
        if ($tok -match '://') { continue }
        if ($tok -match '^(?:image|video|audio|text|application|font)/') { continue }

        # Reject '=' outside [...] arbitrary selectors
        $outsideBrackets = $bracketStripRegex.Replace($tok, '')
        if ($outsideBrackets -match '=') { continue }

        # Reject unbalanced brackets or parens
        $openSq = ($tok.ToCharArray() | Where-Object { $_ -eq '[' }).Count
        $closeSq = ($tok.ToCharArray() | Where-Object { $_ -eq ']' }).Count
        if ($openSq -ne $closeSq) { continue }

        $openPar = ($tok.ToCharArray() | Where-Object { $_ -eq '(' }).Count
        $closePar = ($tok.ToCharArray() | Where-Object { $_ -eq ')' }).Count
        if ($openPar -ne $closePar) { continue }

        [void]$tokenSet.Add($tok)
    }
}

$unique = $tokenSet | Sort-Object -CaseSensitive

$header = "# Generated by scripts/generate-tentoui-classes.ps1 - do not edit. Tailwind @source manifest for TentoUI."
Set-Content -Path $out -Value (@($header) + $unique) -Encoding utf8
Write-Host "Wrote $($unique.Count) candidate tokens to $out"
