# apux-tooltip

Source: `packages/apux/src/components/tooltip/tooltip.ts`, `tooltip.stories.ts`.

Wraps a target element to render informative hover/focus tooltips.

## Attributes

| Attribute     | Values                                      | Default  | Notes                                     |
| ------------- | ------------------------------------------- | -------- | ----------------------------------------- |
| `placement`   | `top`, `bottom`, `left`, `right`, `pointer` | `bottom` |                                           |
| `visibility`  | `hover`, `on`, `off`, `overflow-x`          | `hover`  | `overflow-x` triggers on text truncation. |
| `header`      | string                                      | `""`     | Title.                                    |
| `text`        | string                                      | `""`     | Body.                                     |
| `interactive` | boolean                                     | `false`  | Allows clicking links inside.             |

## JSX example

```tsx
<apux-tooltip text="View real-time vibration metrics" placement="top">
  <apux-button variant="discreet" icon="trend-1" />
</apux-tooltip>
```
