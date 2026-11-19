# apux-field

Source: `packages/apux/src/components/field/field.ts`, `field.scss`, `field.stories.ts`.

Wrapper that provides a label and optional description/helper text for a form control. Use it instead of raw `<label>` tags above inputs.

## Attributes

| Attribute         | Values                                                               | Default      | Notes                                                          |
| ----------------- | -------------------------------------------------------------------- | ------------ | -------------------------------------------------------------- |
| `label`           | string                                                               | `""`         | Field label text.                                              |
| `label-position`  | `top`, `front`                                                       | `top`        | `front` renders inline on the left.                            |
| `label-suffix`    | string                                                               | `""`         | Secondary context text right of the label (e.g. `(optional)`). |
| `description`     | string                                                               | `""`         | Helper text under the controls.                                |
| `direction`       | `horizontal`, `vertical`                                             | `horizontal` |                                                                |
| `align-items`     | `stretch`, `start`, `center`, `end`                                  | `stretch`    |                                                                |
| `justify-content` | `stretch`, `start`, `center`, `end`, `space-between`, `space-around` | `stretch`    |                                                                |
| `required`        | `default`, `yes`, `no`                                               | `default`    |                                                                |
| `disabled`        | `default`, `yes`, `no`                                               | `default`    |                                                                |
| `wrap`            | boolean                                                              | `false`      | Allows multi-control wrapping.                                 |

## Automatic state inheritance & validation

- **Required asterisk (`*`)**: When child control has `required` (e.g. `apux-input`, `apux-select`, `apux-date-picker`), the label automatically displays a red asterisk. For controls without a native `required` attribute (e.g. `apux-checkbox`), set `required="yes"` on `apux-field` to display the required indicator. Setting `required="no"` suppresses it.
- **Error state & validation messages**: When a child is `:invalid` or has `[invalid]`, `apux-field` shifts `--description-color` to `--apux-status-error` and displays an `information-circle-1` icon. The control's configured validation message (e.g. `msg-required` on `apux-input`, `apux-select`, `apux-date-picker`, `apux-time-picker`) displays as the description.
  - `apux-input` / `apux-textarea`: `"Field required"`
  - `apux-select`: `"It is required to select at least one option"`
  - `apux-date-picker`: `"It is required to select a date"`
  - `apux-time-picker`: `"It is required to select a time"`
- **Success state**: When a child has `[succeeded]`, `--description-color` shifts to success green and shows the `check-mark-circle-1` icon.
- **Disabled state**: When a child has `[disabled]` or `disabled="yes"` is set on `apux-field`, label and description dim to disabled foreground colors.

## JSX examples

```tsx
<!-- Inherits required asterisk automatically from child -->
<apux-field label="Email" description="We only use this to send a receipt">
  <apux-input type="email" name="email" required block />
</apux-field>

<!-- Explicit required="yes" for controls without native required (e.g. checkbox) -->
<apux-field label="Terms" required="yes">
  <apux-checkbox name="terms">I agree to the terms</apux-checkbox>
</apux-field>
```
