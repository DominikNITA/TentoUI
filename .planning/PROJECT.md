# TentoUI

## What This Is

TentoUI is an Ant Design-inspired Blazor component library targeting .NET 10 and Tailwind CSS v4, paired with an interactive Blazor WebAssembly documentation and showcase site (`TentoUI.Docs`). It provides 75+ accessible UI components across six categories (`General`, `Layout`, `Navigation`, `DataEntry`, `DataDisplay`, `Feedback`), imperative DI feedback services (`IModalService`, `IMessageService`, `INotificationService`), and zero-hex CSS-variable-backed runtime theming via `TentoConfigProvider` and `Design.md` token parsing.

## Core Value

Provide Blazor developers with a rock-solid, Ant Design-caliber UI component library and theming engine whose components, JS interop, and documentation work reliably in real browsers without silent failures or regressions.

## Requirements

### Validated

- ✓ **Core Component Library Architecture** — 75+ Razor components across `General`, `Layout`, `Navigation`, `DataEntry`, `DataDisplay`, and `Feedback`, built on `TentoComponentBase` / `TentoInputBase<TValue>` with `CssBuilder` and `StyleBuilder` — existing
- ✓ **Dual Form Integration** — Data entry components integrate with Blazor `EditContext` (`InputBase<TValue>`) as well as `<Form>` / `FormContext` / `FormItemContext` — existing
- ✓ **Service-Host Imperative Feedback** — `IModalService`, `IMessageService`, and `INotificationService` with `ModalHost`, `MessageHost`, and `NotificationHost` — existing
- ✓ **Tailwind v4 `@theme inline` & CSS Variable Theming** — `TentoConfigProvider`, `TentoTheme`, `DesignTokensParser`, `tentoui.theme.css`, and MSBuild `TentoUI.targets` asset sync — existing
- ✓ **Interactive Documentation Site & Test Suite** — `TentoUI.Docs` (WASM) with live `ThemeCustomizerDrawer`, `PropsPlayground`, `TentoMarkupRenderer`, and 307 bUnit/xUnit tests — existing

### Active

- [ ] **Resolve Codebase Bugs & JS Interop Leaks** — Fix broken ES module fallback in `Modal.razor`/`tentoui.js`, leaked `tentoCommandPalette` callback in `MainLayout.razor`, unconditional `ReleaseFocusTrapAsync` on `Modal` disposal, `async void` navigation handler in `TableOfContents.razor`, and global singleton JS interop state (`tentoTour`, etc.)
- [ ] **Eliminate Silent Exception Swallowing & Tech Debt** — Replace empty `catch` blocks with specific exception handling (`JSDisconnectedException`, `TaskCanceledException`, `OperationCanceledException`) and logging/fallback handling; address `CS1591` XML doc coverage on public APIs and `NU1902`/`NU1903` vulnerability warning suppression
- [ ] **Refactor Monolithic Components** — Decompose `Table.razor` (928 lines) into clean state/helper/partial architecture and `TentoMarkupRenderer.cs` (1,732 lines) into separate AST parser, component registry, and Blazor renderer classes
- [ ] **Optimize Performance Bottlenecks** — Tighten `scripts/generate-tentoui-classes.ps1` so `tentoui.classes.txt` only emits real Tailwind CSS class candidates, throttle `tentoAudio.init` `timeupdate` JS-to-.NET interop, and optimize `FileDropzone.razor` image preview generation
- [ ] **Close CI & Testing Gaps** — Add `dotnet test` gate to `.github/workflows/deploy-docs.yml`, add real-browser E2E tests (e.g., Playwright) for `tentoui.js` behaviors (focus trap, Tour, Audio, CommandPalette, TOC), and add bUnit tests for `TentoUI.Docs` interactive components
- [ ] **Improve Theming & Design Token System** — Harden `DesignTokensParser.cs` (handle full YAML frontmatter edge cases cleanly), expand CSS variable tokens, enhance dark mode and runtime theme switching/overrides
- [ ] **Propose & Implement New Ant Design-Inspired Components** — Conduct an Ant Design component gap analysis against TentoUI's current catalog, propose high-value missing components, and implement + document + test the approved additions

### Out of Scope

- **Migrating off Tailwind CSS v4 or .NET 10** — TentoUI's core value proposition is native .NET 10 + Tailwind v4 `@theme inline` integration
- **Breaking FluentAssertions v6.12.2 license compatibility** — Stay on 6.12.2 or migrate to xUnit `Assert.*` / `Shouldly` rather than upgrading to commercially licensed FluentAssertions v8+

## Context

- **Codebase Audit (2026-11-25):** `.planning/codebase/CONCERNS.md` documented 4 known bugs, 4 tech debt items, 3 performance bottlenecks, 3 fragile areas, 2 security considerations, 1 scaling limit (`LucideIcons.cs`), 2 dependency risks, and 2 critical CI/testing gaps.
- **Test Baseline:** 307 bUnit/xUnit tests exist across 25 test files covering 133 `.razor` components, but JS interop (`src/TentoUI/wwwroot/tentoui.js`) and `TentoUI.Docs` interactive pages currently lack automated browser/integration verification.
- **CI/CD:** `.github/workflows/deploy-docs.yml` deploys `TentoUI.Docs` to GitHub Pages on push to `master`/`main` without running tests; `.github/workflows/release-nuget.yml` runs tests only on version tags.

## Constraints

- **Tech stack**: .NET 10 (`net10.0`), Blazor RCL + WebAssembly, Tailwind CSS v4 (`@tailwindcss/cli` 4.3.3) — must preserve zero-hex semantic token architecture and NuGet consumer MSBuild asset sync (`TentoUI.targets`)
- **Testing**: All existing 307 bUnit tests must remain green; new JS interop behaviors must be verified in a real browser environment
- **Compatibility**: Keep `FluentAssertions` at `6.12.2` (MIT/Apache) or use xUnit assertions to avoid commercial licensing issues

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| Include all audit concerns (including `Table` and `TentoMarkupRenderer` refactors and E2E testing) | User requested fixing all concerns found during development rather than deferring structural debt | — Pending |
| Fix concerns before theming improvements and new components | Establishing a clean, tested baseline with CI gates prevents regressions when expanding theming and adding components | — Pending |
| Propose new components via Ant Design gap analysis | Identify highest-value missing Ant Design components and align on scope before implementation | — Pending |

## Evolution

This document evolves at phase transitions and milestone boundaries.

**After each phase transition** (via `/gsd-transition`):
1. Requirements invalidated? → Move to Out of Scope with reason
2. Requirements validated? → Move to Validated with phase reference
3. New requirements emerged? → Add to Active
4. Decisions to log? → Add to Key Decisions
5. "What This Is" still accurate? → Update if drifted

**After each milestone** (via `/gsd-complete-milestone`):
1. Full review of all sections
2. Core Value check — still the right priority?
3. Audit Out of Scope — reasons still valid?
4. Update Context with current state

---
*Last updated: 2026-11-25 after initialization*
