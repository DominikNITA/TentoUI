# Phase 5: Theming & Design Token System - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-11-25
**Phase:** 5-theming-design-token-system
**Areas discussed:** ThemeMode & DarkMode interaction, Nested provider inheritance, DensityMode scaling & ComponentSize, ComponentTokens API & expanded scale tokens

---

## ThemeMode & DarkMode interaction

### Q1: Default ThemeMode & DarkMode precedence
| Option | Description | Selected |
|--------|-------------|----------|
| ThemeMode defaults to Light | Backwards-compatible default; DarkMode=true remains shorthand for Dark | |
| ThemeMode defaults to System | Follows OS prefers-color-scheme automatically unless overridden by DarkMode=true or ThemeMode | ✓ |
| You decide | Agent discretion | |

**User's choice:** ThemeMode defaults to System (follows OS prefers-color-scheme automatically unless overridden by DarkMode=true or ThemeMode)

### Q2: Live `<body>` sync on OS preference change
| Option | Description | Selected |
|--------|-------------|----------|
| Keep `<body>` synced live | Update `<body>` whenever SyncBodyTheme=true, including OS prefers-color-scheme changes | |
| Only sync on explicit Light/Dark | Ignore live OS media-query events for `<body>` | |
| You decide | Agent discretion (resolved to live `<body>` sync when SyncBodyTheme=true) | ✓ |

**User's choice:** You decide

### Q3: ThemeMode / resolved dark state callbacks
| Option | Description | Selected |
|--------|-------------|----------|
| Expose ThemeModeChanged / OnResolvedDarkModeChanged | Allow parent layouts and theme toggles to stay in sync with System changes | ✓ |
| One-way input parameter only | Handle System resolution internally without callbacks | |
| You decide | Agent discretion | |

**User's choice:** Expose ThemeModeChanged and/or OnResolvedDarkModeChanged callbacks so parent components (like theme toggles) can stay in sync with System changes

### Q4: TentoUI.Docs theme toggle & customizer
| Option | Description | Selected |
|--------|-------------|----------|
| Support Light / Dark / System | Expose all three modes in TentoUI.Docs theme customizer & header toggle | ✓ |
| Binary Light/Dark switch only | Keep header toggle as binary Light/Dark switch | |
| You decide | Agent discretion | |

**User's choice:** Support Light / Dark / System in TentoUI.Docs theme customizer & header toggle (or System default + explicit override)

---

## Nested provider inheritance

### Q1: Unspecified parameter inheritance
| Option | Description | Selected |
|--------|-------------|----------|
| Inherit all unspecified parameters | Inherit Theme, ThemeMode, ComponentSize, Direction, DensityMode from parent ConfigContext | ✓ |
| Only inherit Theme | Reset ComponentSize, Direction, and DensityMode to defaults unless specified | |
| You decide | Agent discretion | |

**User's choice:** Inherit all unspecified parameters from the parent ConfigContext (Theme, ThemeMode, ComponentSize, Direction, DensityMode)

### Q2: Nested custom Theme behavior
| Option | Description | Selected |
|--------|-------------|----------|
| Merge/overlay | Child inherits parent theme tokens and only overrides what the child Theme explicitly customizes | ✓ |
| Replace | Child Theme completely replaces parent Theme for that subtree | |
| You decide | Agent discretion | |

**User's choice:** Merge/overlay: child inherits parent theme tokens and only overrides what the child Theme explicitly customizes

### Q3: SyncBodyTheme on nested providers
| Option | Description | Selected |
|--------|-------------|----------|
| Default false, opt-in only | Nested providers never mutate `<body>` unless SyncBodyTheme=true is explicitly set on that instance | ✓ |
| Root provider only | Ignore SyncBodyTheme on nested providers | |
| You decide | Agent discretion | |

**User's choice:** Nested providers never mutate `<body>` unless SyncBodyTheme=true is explicitly set on that nested instance (default false)

### Q4: Nested Light provider inside Dark parent
| Option | Description | Selected |
|--------|-------------|----------|
| Fully isolate Light subtree | Restore both light CSS variables and Tailwind `dark:` variant isolation for subtree | ✓ |
| Only Dark inside Light | Light inside Dark unsupported | |
| You decide | Agent discretion | |

**User's choice:** Yes — nested Light provider inside Dark parent should fully isolate its subtree back to light mode (CSS variables + Tailwind dark: variant)

---

## DensityMode scaling & ComponentSize

### Q1: Interaction with ComponentSize
| Option | Description | Selected |
|--------|-------------|----------|
| Orthogonal CSS variable scaling | Scale control height/padding/gap CSS variables proportionally across Small, Middle, and Large | ✓ |
| Shift default sizing down | Middle behaves like Small | |
| You decide | Agent discretion | |

**User's choice:** Orthogonal CSS variable scaling: DensityMode.Compact scales control height/padding/gap CSS variables proportionally across Small, Middle, and Large

### Q2: Font size behavior in Compact mode
| Option | Description | Selected |
|--------|-------------|----------|
| Keep base font sizes readable | Primarily scale control heights, padding, and spacing/gaps | ✓ |
| Scale font sizes down too | Shrink font sizes alongside heights and padding | |
| You decide | Agent discretion | |

**User's choice:** Keep base font sizes readable (unchanged or minimal ~1px tweak on small) and primarily scale control heights, padding, and spacing/gaps

### Q3: data-density attribute
| Option | Description | Selected |
|--------|-------------|----------|
| Emit data-density="compact|default" | Set data-density attribute alongside scaled CSS variables | ✓ |
| CSS variables only | Omit data-density attribute | |
| You decide | Agent discretion | |

**User's choice:** Yes — emit data-density="compact|default" on TentoConfigProvider and scale --tento-control-height-* / spacing CSS variables

### Q4: ThemeCustomizerDrawer toggle in TentoUI.Docs
| Option | Description | Selected |
|--------|-------------|----------|
| Add DensityMode toggle | Add live Default / Compact toggle to ThemeCustomizerDrawer | ✓ |
| Docs text only | Do not add toggle to ThemeCustomizerDrawer | |
| You decide | Agent discretion | |

**User's choice:** Yes — add a DensityMode toggle (Default / Compact) to ThemeCustomizerDrawer in TentoUI.Docs

---

## ComponentTokens API & expanded scale tokens

### Q1: ComponentTokens shape on TentoTheme
| Option | Description | Selected |
|--------|-------------|----------|
| Strongly-typed C# classes + CustomTokens | Typed token objects for Button, Input, Table, Card, Modal with CustomTokens dictionary escape hatch | ✓ |
| String-keyed dictionary only | ComponentTokens["button"]["border-radius"] | |
| You decide | Agent discretion | |

**User's choice:** Strongly-typed C# token objects per component (Button, Input, Table, Card, Modal) with a CustomTokens dictionary escape hatch

### Q2: Emission of --tento-{component}-* variables
| Option | Description | Selected |
|--------|-------------|----------|
| Emit only overridden properties | Omitted properties fall back cleanly to global --tento-* tokens | ✓ |
| Always emit all defaults | Emit all component tokens with default values | |
| You decide | Agent discretion | |

**User's choice:** Emit --tento-{component}-* only when explicitly overridden (omitted properties fall back to global --tento-* tokens)

### Q3: DesignTokensParser malformed YAML handling
| Option | Description | Selected |
|--------|-------------|----------|
| Graceful Parse() + TryParse(..., out error) | Parse() returns empty DesignTokens on malformed YAML; TryParse provides error for UI feedback | ✓ |
| Throw on malformed YAML | Parse() throws exception on invalid YAML | |
| You decide | Agent discretion | |

**User's choice:** Parse() returns empty DesignTokens gracefully on malformed YAML, plus add TryParse(..., out error) for UI feedback in DesignConverter

### Q4: Typed C# properties for expanded scale tokens
| Option | Description | Selected |
|--------|-------------|----------|
| Typed C# properties on TentoTheme | Expose radius, shadow, control height, font size, and motion scales with matching tentoui.theme.css fallbacks | ✓ |
| CSS-only + CustomTokens | Require CustomTokens dictionary in C# | |
| You decide | Agent discretion | |

**User's choice:** Yes — expose typed C# properties on TentoTheme for radius, shadow, control height, font size, and motion scales (with matching fallbacks in tentoui.theme.css)

---

## the agent's Discretion

- Live `<body>` sync behavior when `SyncBodyTheme="true"` and `ThemeMode="ThemeMode.System"` (resolved to live sync on OS `prefers-color-scheme` changes).

## Deferred Ideas

None — discussion stayed within phase scope.
