# apux-toolbar

Source: `packages/apux/src/components/toolbar/toolbar.ts`, `toolbar.scss`, `toolbar.stories.ts`.

Container for a row of actions. Auto-detects and makes child dividers vertical.

## JSX example

```tsx
<apux-toolbar>
  <apux-button variant="primary" icon="check-mark">
    Acknowledge
  </apux-button>
  <apux-button variant="ghost" icon="refresh">
    Refresh
  </apux-button>
  <apux-divider />
  <apux-toggle-button icon="filter">Filter</apux-toggle-button>
</apux-toolbar>
```
