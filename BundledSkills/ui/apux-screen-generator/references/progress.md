# apux-progress

Source: `packages/apux/src/components/progress/progress.ts`, `progress.stories.ts`.

Progress indicator.

## Attributes

| Attribute     | Values                     | Default     | Notes                                                              |
| ------------- | -------------------------- | ----------- | ------------------------------------------------------------------ |
| `max`         | number                     | `1`         | Maximum value representing total work.                             |
| `value`       | number                     | `undefined` | Current processed value between 0 and `max`.                       |
| `label-style` | `percentage`, `fraction`   | none        | Displays textual progress; updates parent `apux-field` suffix.     |
| `variant`     | `default`, `discreet`      | `default`   | `discreet` uses tertiary styling.                                  |
| `succeeded`   | boolean                    | `false`     | Marks progress complete with success green indicator.             |
| `invalid`     | boolean                    | `false`     | Marks progress invalid with error red indicator.                   |

## JSX example

```tsx
<apux-field label="Download Progress">
  <apux-progress value={60} max={100} label-style="percentage" />
</apux-field>
<apux-progress value={1} max={1} succeeded />
```
