# Colors, Spacing, and Typography

Source: `packages/apux/src/styles/_theme.scss`, `_theme-darkness.scss`, `_variables.scss`, `spacing.scss`, `_fonts.scss`.

Never hard-code hex/rgb colors, font families, or spacing pixel values in application code. Always reference the CSS custom properties below so the UI stays in sync with the design system and theme switching.

## Semantic color tokens

All tokens are `--apux-*` CSS custom properties, set on `:root` by the published stylesheet. Use them as `var(--apux-token-name)` in inline styles or app CSS.

### Fill tokens

| Token                            | Light              | Dark                     | Purpose                                                      |
| -------------------------------- | ------------------ | ------------------------ | ------------------------------------------------------------ |
| `--apux-fill-primary`            | black              | `#dbdbdb`                | Primary action buttons, active toggles, selected tiles       |
| `--apux-fill-primary-hover`      | `#525252`          | `#bababa`                |                                                              |
| `--apux-fill-primary-active`     | `#333333`          | `#696969`                |                                                              |
| `--apux-fill-primary-disabled`   | `#bababa`          | `#525252`                |                                                              |
| `--apux-fill-secondary`          | `rgba(0,0,0,0.08)` | `rgba(255,255,255,0.16)` | Default buttons, tags, dialog backdrops, progress tracks     |
| `--apux-fill-secondary-hover`    | `rgba(0,0,0,0.12)` | `rgba(255,255,255,0.12)` |                                                              |
| `--apux-fill-secondary-active`   | `rgba(0,0,0,0.24)` | `rgba(255,255,255,0.24)` |                                                              |
| `--apux-fill-secondary-disabled` | `rgba(0,0,0,0.08)` | `rgba(255,255,255,0.08)` |                                                              |
| `--apux-fill-tertiary`           | `rgba(0,0,0,0.04)` | `rgba(255,255,255,0.04)` | Discreet toggles, subtle containers                          |
| `--apux-fill-tertiary-hover`     | `rgba(0,0,0,0.08)` | `rgba(255,255,255,0.08)` |                                                              |
| `--apux-fill-tertiary-active`    | `rgba(0,0,0,0.16)` | `rgba(255,255,255,0.16)` |                                                              |
| `--apux-fill-tertiary-disabled`  | `rgba(0,0,0,0.04)` | `rgba(255,255,255,0.04)` |                                                              |
| `--apux-fill-select`             | `rgba(0,0,0,0.16)` | `rgba(255,255,255,0.32)` | Selected toggle buttons, options, tree items, card selection |
| `--apux-fill-select-hover`       | `rgba(0,0,0,0.12)` | `rgba(255,255,255,0.24)` |                                                              |
| `--apux-fill-select-active`      | `rgba(0,0,0,0.24)` | `rgba(255,255,255,0.16)` |                                                              |
| `--apux-fill-select-disabled`    | `rgba(0,0,0,0.16)` | `rgba(255,255,255,0.32)` |                                                              |
| `--apux-fill-base`               | white              | `#333333`                | Inputs, textareas, selects, checkboxes base surface          |

### Foreground tokens

| Token                                  | Light                | Dark                    | Purpose                                      |
| -------------------------------------- | -------------------- | ----------------------- | -------------------------------------------- |
| `--apux-foreground-primary`            | `#1f1f1f`            | white                   | Primary typography and icons                 |
| `--apux-foreground-primary-hover`      | `#696969`            | `#bababa`               |                                              |
| `--apux-foreground-primary-disabled`   | `rgba(31,31,31,0.3)` | `rgba(219,219,219,0.3)` |                                              |
| `--apux-foreground-secondary`          | `#696969`            | `#dbdbdb`               | Placeholder, secondary instructions          |
| `--apux-foreground-secondary-hover`    | `#696969`            | `#bababa`               |                                              |
| `--apux-foreground-secondary-disabled` | `rgba(31,31,31,0.3)` | `rgba(219,219,219,0.3)` |                                              |
| `--apux-foreground-inverted`           | white                | `#0f0f0f`               | Text/icons on primary fills or status badges |
| `--apux-foreground-inverted-hover`     | white                | `#0f0f0f`               |                                              |
| `--apux-foreground-inverted-disabled`  | white                | `#0f0f0f`               |                                              |

### Background, borders, status, utility

| Token                             | Light                             | Dark              | Purpose                                |
| --------------------------------- | --------------------------------- | ----------------- | -------------------------------------- |
| `--apux-background-default`       | `#f5f5f5`                         | `#1f1f1f`         | Page background, tab containers        |
| `--apux-background-alternative`   | white                             | `#333333`         | Cards, dialogs, popovers, menus        |
| `--apux-border-default`           | `#dbdbdb`                         | `#525252`         | Input borders, ghost borders, dividers |
| `--apux-border-default-hover`     | `#bababa`                         | `#696969`         |                                        |
| `--apux-border-default-active`    | `#9e9e9e`                         | `#bababa`         |                                        |
| `--apux-border-default-disabled`  | `#dbdbdb`                         | `#525252`         |                                        |
| `--apux-status-success`           | `#21a67a`                         | `#21a67a`         | Completed, valid                       |
| `--apux-status-success-secondary` | `rgba(33,166,122,0.08)`           | same              | Success tint                           |
| `--apux-status-info`              | `#0052ff`                         | `#0052ff`         | Informational                          |
| `--apux-status-info-secondary`    | `rgba(0,81,255,0.08)`             | same              | Info tint                              |
| `--apux-status-warning`           | `#ffa200`                         | `#ffa200`         | Caution                                |
| `--apux-status-warning-secondary` | `rgba(255,162,0,0.08)`            | same              | Warning tint                           |
| `--apux-status-error`             | `#ef3934`                         | `#ef3934`         | Validation failures, required asterisk |
| `--apux-status-error-secondary`   | `rgba(239,58,52,0.08)`            | same              | Error backgrounds                      |
| `--apux-brand`                    | black                             | white             | Brand marks                            |
| `--apux-focus`                    | `#615eef`                         | `#615eef`         | Focus outline                          |
| `--apux-popper-shadow`            | `rgba(0,0,0,0.2)`                 | `rgba(0,0,0,0.6)` | Dropdowns, menus, pickers              |
| `--apux-link`                     | `var(--apux-fill-primary)`        | same              | Link text                              |
| `--apux-link-hover`               | `var(--apux-fill-primary-hover)`  | same              |                                        |
| `--apux-link-active`              | `var(--apux-fill-primary-active)` | same              |                                        |
| `--apux-scrollbar-thumb`          | `#dbdbdb`                         | `#525252`         |                                        |
| `--apux-scrollbar-thumb-hover`    | `#bababa`                         | `#696969`         |                                        |

## Dark theme

Applying the class `apux-darkness` to an ancestor element (commonly `<html>` or a top-level app wrapper) re-maps every `--apux-*` token to its dark-theme value. Do not duplicate component styling per theme; components already read the tokens.

## Typography

- Font family: `"ABBvoice", sans-serif`.
- Weights: 300 (light, h2), 400 (normal, body), 500 (medium, labels/buttons/h3/h4), 700 (bold, h1/strong).
- Sizes: base `0.875rem`, small `0.75rem`, large `1rem`, x-large `1.25rem`, h4 `1.25rem`, h3 `1.75rem`, h2 `2.25rem`, h1 `3rem`.
- Line height: `1.25`.

## Spacing scale

Base unit `0.5rem` (8px). Use the scale, avoid arbitrary pixel values.

| Token                | Value      | Typical use                         |
| -------------------- | ---------- | ----------------------------------- |
| `spaceQuarter`       | `0.125rem` | Micro-spacing, scrollbar thumb      |
| `spaceHalf`          | `0.25rem`  | Label-to-control gap, icon margins  |
| `spaceThreeQuarters` | `0.375rem` | Compact tag padding                 |
| `space`              | `0.5rem`   | Default flex gap, toolbar items     |
| `spaceDouble`        | `1rem`     | Card padding, field vertical margin |
| `spaceTriple`        | `1.5rem`   | Section gutters                     |
| `spaceQuadruple`     | `2rem`     | Large icon containers               |
| `spaceQuintuple`     | `2.5rem`   | Button height, avatar medium        |
| `spaceSextuple`      | `3rem`     | Major headers                       |

## Border radius and width

- Radius: small `0.25rem` (inputs, selects, menus), medium `0.5rem` (cards, dialogs), pill `2rem` (buttons, tags, avatars).
- Width: thin `1px`, default `2px`, thick `4px`.

## Elevation

- Cards: `0 1px 0 var(--apux-popper-shadow)`.
- Dropdowns/pickers: `0 0 4px 4px var(--apux-popper-shadow)`.
- Menus: `0 8px 16px var(--apux-popper-shadow)`.
- Dialogs: `0 6px 18px 0 var(--apux-popper-shadow)`.

## Example

```css
.my-panel {
  background: var(--apux-background-alternative);
  color: var(--apux-foreground-primary);
  border: 1px solid var(--apux-border-default);
}
```
