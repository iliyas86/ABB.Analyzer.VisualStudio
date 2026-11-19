---
name: ui-apux-screen-generator
description: Build React screens using APUX components, colors, spacing, typography, icons, and layout patterns.
version: 2.0.0
trigger: Use when an ABB developer asks to build or style a React screen with APUX components, colors, spacing, typography, icons, or layout patterns.
license: internal
categories:
  - development
tags:
  - apux
  - react
  - screen-generation
author: apux-maintainers
---

## Scope

This skill covers the APUX component library: form controls, navigation, feedback, layout, web elements, colors/spacing/typography, icons, and stylesheet integration. References are the sole source for component APIs, styling tokens, and icon names. For any component or attribute not covered by an approved reference, stop and request an approved reference update instead of guessing its API.

## Workflow

Fetch only the reference file(s) matching the current task - never fetch all of them:

Form controls:

- [./references/button.md](./references/button.md): `apux-button` props, variants, sizes, icon usage.
- [./references/input.md](./references/input.md): `apux-input` props for all types.
- [./references/textarea.md](./references/textarea.md): `apux-textarea` props.
- [./references/checkbox.md](./references/checkbox.md): `apux-checkbox` props.
- [./references/radio.md](./references/radio.md): `apux-radio` props.
- [./references/switch.md](./references/switch.md): `apux-switch` props.
- [./references/toggle-button.md](./references/toggle-button.md): `apux-toggle-button` props.
- [./references/segment-control.md](./references/segment-control.md): `apux-segment-control` and `apux-segment`.
- [./references/select.md](./references/select.md): `apux-select` and `apux-option`.
- [./references/date-picker.md](./references/date-picker.md): `apux-date-picker` props.
- [./references/time-picker.md](./references/time-picker.md): `apux-time-picker` props.
- [./references/field.md](./references/field.md): `apux-field` label/description wrapper.

Navigation and structure:

- [./references/avatar.md](./references/avatar.md): `apux-avatar` props.
- [./references/breadcrumbs.md](./references/breadcrumbs.md): `apux-breadcrumb` and `apux-breadcrumbs`.
- [./references/card.md](./references/card.md): `apux-card` props.
- [./references/accordion.md](./references/accordion.md): `apux-details` and `apux-accordion`.
- [./references/dialog.md](./references/dialog.md): `apux-dialog` props.
- [./references/divider.md](./references/divider.md): `apux-divider` props.
- [./references/menu.md](./references/menu.md): `apux-menu`, `apux-menu-item`, `apux-menu-header`.
- [./references/tab-panes.md](./references/tab-panes.md): `apux-tab-panes`, `apux-tab-list`, `apux-tab`, `apux-tab-pane`.
- [./references/toolbar.md](./references/toolbar.md): `apux-toolbar` props.
- [./references/tree-view.md](./references/tree-view.md): `apux-tree-view` and `apux-tree-view-item`.

Feedback:

- [./references/progress.md](./references/progress.md): `apux-progress` props.
- [./references/spinner-loader.md](./references/spinner-loader.md): `apux-spinner-loader` props.
- [./references/status.md](./references/status.md): `apux-status` props.
- [./references/tag.md](./references/tag.md): `apux-tag` props.
- [./references/tooltip.md](./references/tooltip.md): `apux-tooltip` props.

Styling and content:

- [./references/ux-guidelines.md](./references/ux-guidelines.md): ABB UX principles, brand rules, typography discipline, layout rhythm.
- [./references/icon.md](./references/icon.md): `apux-icon` props and the full authorized icon name list.
- [./references/colors-spacing-typography.md](./references/colors-spacing-typography.md): `--apux-*` color tokens, dark theme, typography, spacing/radius scale.
- [./references/stylesheet-integration.md](./references/stylesheet-integration.md): stylesheet registration, SCSS imports, CSS-in-JS tokens, theming.
- [./references/layout-patterns.md](./references/layout-patterns.md): card grids, toolbars, tabbed views, master-detail, dialogs.

These references are the sole source for component APIs, styling tokens, and icon names. Do not inspect `node_modules`, installed package typings, or guessed package names, and do not invent attributes, variants, or icon names not listed.

## Install The Approved Packages

Inspect `package.json`, the lockfile, and `.npmrc` to identify the package manager and whether the dependency is already declared. Do not search `node_modules` to decide whether the package is installed.

The runtime package is `@abb-hmi/apux`. If it is absent from `package.json`, install it with the repository's package manager:

```bash
npm install @abb-hmi/apux
```

```bash
yarn add @abb-hmi/apux
```

```bash
pnpm add @abb-hmi/apux
```

For a React TypeScript project, install `@abb-hmi/apux-jsx` as a development dependency if it is not already declared:

```bash
npm install --save-dev @abb-hmi/apux-jsx
```

```bash
yarn add --dev @abb-hmi/apux-jsx
```

```bash
pnpm add --save-dev @abb-hmi/apux-jsx
```

Run only the command matching the repository's package manager. Preserve already-declared versions. Do not substitute `apux-react`, `@apux/components`, `apux`, or `@abb/apux`. If installation fails, stop and report the exact command and error.

## Register The Runtime

In the application's React entry point, load custom-element registration and the stylesheet once:

```ts
import "@abb-hmi/apux";
import "@abb-hmi/apux/apux.css";
```

The stylesheet must carry `id="apux-style"` because APUX components adopt it into their shadow roots. For React TypeScript, add a project-owned `.d.ts` file containing:

```ts
/// <reference types="@abb-hmi/apux-jsx" />
```

If the application already has equivalent registration, preserve it rather than duplicating it.

## Build The Screen

Before writing any screen, fetch [./references/ux-guidelines.md](./references/ux-guidelines.md) and apply it: one primary action per view, red only for meaning, ABBvoice weights, spacing scale, real words not codes.

Use only the APUX custom elements and `--apux-*` tokens documented in the fetched references. Wrap labeled controls in `apux-field` as shown in each component reference. The bundled [./assets/screen-template.tsx](./assets/screen-template.tsx) shows the expected shape; follow the host project's existing screen/route conventions (file location, routing) rather than assuming a layout.

```tsx
<apux-field label="Username">
  <apux-input type="text" name="username" required block />
</apux-field>
<apux-button variant="primary" type="submit">
  Continue
</apux-button>
```

## Verify

Run the project's established checks and dev server, then confirm in a browser. Before finishing, confirm: the package is declared and installed, every element/attribute/icon name came from a fetched reference, runtime registration is in place and not duplicated, and no package source under `node_modules` or `packages/` was modified.
