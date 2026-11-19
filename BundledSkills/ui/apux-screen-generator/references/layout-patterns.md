# Layout Patterns

Source: `packages/apux/src/components/`, layout recipes.

## Card grid

```tsx
<div
  style={{
    display: "grid",
    gridTemplateColumns: "repeat(auto-fit, minmax(240px, 1fr))",
    gap: "1rem",
  }}
>
  <apux-card>
    <h4>Substation Status</h4>
    <apux-status status="success">Normal Operation</apux-status>
  </apux-card>
</div>
```

## Toolbar and actions header

```tsx
<apux-toolbar>
  <apux-button variant="primary" icon="check-mark">Acknowledge</apux-button>
  <apux-button variant="ghost" icon="refresh">Refresh</apux-button>
  <apux-divider vertical />
  <apux-toggle-button icon="filter">Filter</apux-toggle-button>
</apux-toolbar>
```

## Master-detail split screen

Left tree sidebar (width ~320px, `--apux-background-alternative`, right border `--apux-border-default`), right content with toolbar header, breadcrumbs, KPI card grid, and tabbed sections. Use `--apux-background-default` for the page and `--apux-background-alternative` for surfaces.

## Modal dialog with validation

```tsx
<apux-dialog header="Confirm" modal opened>
  <apux-field label="Confirmation Code" required>
    <apux-input name="confirmCode" placeholder="CONFIRM" block required />
  </apux-field>
  <div slot="actions">
    <apux-button variant="discreet">Abort</apux-button>
    <apux-button variant="primary">Confirm</apux-button>
  </div>
</apux-dialog>
```

## Form layout

Use `apux-field` for labels; `direction="horizontal"` for inline controls; `label-position="front"` for left labels; `space`/`spaceDouble` for gaps; `block` for full-width controls.

## Rules

1. Stylesheet must carry `id="apux-style"`.
2. Never hard-code hex colors; use `--apux-*` tokens.
3. Form controls inside `apux-field`, not raw `<label>`.
4. Only authorized icon names (see [./icon.md](./icon.md)).
