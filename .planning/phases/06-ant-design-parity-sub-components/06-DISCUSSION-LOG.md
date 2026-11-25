# Phase 6: Ant Design Parity & Sub-Components - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-11-25
**Phase:** 6-ant-design-parity-sub-components
**Areas discussed:** InputVariant & Space.Compact, TentoLocale Localization

---

## InputVariant & Space.Compact

### Question 1: Default InputVariant cascading & override
| Option | Description | Selected |
|--------|-------------|----------|
| TentoConfigProvider.InputVariant + TentoInputBase.Variant | Cascade via TentoConfigContext (matching ComponentSize/DensityMode) with per-input override | ✓ |
| Form.Variant + TentoInputBase.Variant | Cascade from FormContext in addition to TentoConfigProvider | |
| You decide | Choose the cleanest cascading pattern consistent with TentoInputBase | |

**User's choice:** `TentoConfigProvider.InputVariant + TentoInputBase.Variant`

### Question 2: Focus and validation Status rendering across variants
| Option | Description | Selected |
|--------|-------------|----------|
| Variant-faithful focus & status | Outlined/Filled use full border+ring; Underlined highlights bottom border only; Borderless stays borderless (tints text/bg on error) | ✓ |
| Uniform focus ring | All variants show a full focus ring and error border when active or invalid | |
| You decide | Match Ant Design v5 visual behavior with accessible focus indicators | |

**User's choice:** `Variant-faithful focus & status`

### Question 3: Space.Compact border/radius attachment & focus z-index
| Option | Description | Selected |
|--------|-------------|----------|
| CSS-driven attachment + optional Direction/Block | `.tento-space-compact` handles `-1px` overlap, shared radii, and `focus-within` z-index on any child; supports Horizontal/Vertical and Block | ✓ |
| Cascading SpaceCompactContext | Every child component reads SpaceCompactContext to strip its own borders/radii | |
| You decide | Pick the most maintainable approach across all 9 inputs and Button | |

**User's choice:** `CSS-driven attachment + optional Direction/Block`

### Question 4: Space.Compact Size cascading
| Option | Description | Selected |
|--------|-------------|----------|
| Support Size, Direction, and Block on SpaceCompact | Size cascades to children if unset, matching Ant Design Space.Compact | ✓ |
| Layout-only SpaceCompact | Only Direction and Block; children use their own Size or TentoConfigProvider | |
| You decide | Match Ant Design Space.Compact API | |

**User's choice:** `Support Size, Direction, and Block on SpaceCompact`

---

## TentoLocale Localization

### Question 1: How consumers provide TentoLocale
| Option | Description | Selected |
|--------|-------------|----------|
| Both: TentoConfigProvider.Locale + standalone `<TentoLocale>` | TentoLocale model can be passed to TentoConfigProvider or cascaded via `<TentoLocale>` wrapper | ✓ |
| TentoConfigProvider.Locale only | Configure locale on TentoConfigProvider alongside Theme/DensityMode | |
| Standalone `<TentoLocale>` component only | Separate cascading provider component | |

**User's choice:** `Both: TentoConfigProvider.Locale + standalone <TentoLocale>`

### Question 2: TentoLocale data structure
| Option | Description | Selected |
|--------|-------------|----------|
| Strongly-typed per-component locale objects + Dictionary escape hatch | Typed Table/Pagination/DatePicker/Empty/Popconfirm/Modal properties with English defaults (mirrors ComponentTokens) | ✓ |
| Flat string dictionary | `Dictionary<string, string>` with dot-delimited keys like `"Table.EmptyText"` | |
| You decide | Pick the most idiomatic C# pattern for TentoUI | |

**User's choice:** `Strongly-typed per-component locale objects + Dictionary escape hatch`

### Question 3: Precedence between component parameters and TentoLocale
| Option | Description | Selected |
|--------|-------------|----------|
| Explicit param > TentoLocale > Built-in English default | Make default text params nullable (or detect explicit) so explicit props always win over TentoLocale | ✓ |
| TentoLocale overrides component defaults | Only explicit user-passed attributes win; same behavior as above | |
| You decide | Standard Blazor parameter precedence | |

**User's choice:** `Explicit param > TentoLocale > Built-in English default`

### Question 4: Built-in language presets
| Option | Description | Selected |
|--------|-------------|----------|
| Default EnUS + common presets (e.g. DeDE, FrFR, EsES) | Static factory presets on TentoLocale plus partial override support | ✓ |
| EnUS default only | Consumers instantiate and populate TentoLocale themselves | |
| You decide | Keep it clean and extensible | |

**User's choice:** `Default EnUS + common presets (e.g. DeDE, FrFR, EsES)`

---

## the agent's Discretion

- Compound component Razor tag naming (`SpaceCompact`, `StatisticCountdown`, `CardMeta`, `BadgeRibbon`, `CheckableTag`, `PageHeader`) following existing `CardGrid.razor` flat PascalCase convention.
- `Masonry`, `Statistic.Countdown`, and `PageHeader` internal layout/timer implementation details.

## Deferred Ideas

None — discussion stayed within phase scope.
