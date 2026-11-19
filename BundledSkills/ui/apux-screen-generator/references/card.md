# apux-card

Source: `packages/apux/src/components/card/card.ts`, `card.scss`, `card.stories.ts`.

Surface container for grouping content.

## Attributes

| Attribute  | Values  | Default | Notes                                    |
| ---------- | ------- | ------- | ---------------------------------------- |
| `selected` | boolean | `false` | Adds a 2px `--apux-fill-select` outline. |

## Styling

`background-color: var(--apux-background-alternative)`, border-radius `0.5rem`, padding `1rem`.

## JSX example

```tsx
<apux-card>
  <h3>Device Overview</h3>
  <p>Operational status and telemetry.</p>
</apux-card>
<apux-card selected>
  <h3>Selected Cabinet</h3>
</apux-card>
```
