# apux-checkbox

Source: `packages/apux/src/components/checkbox/checkbox.ts`, `checkbox.stories.ts`.

Boolean selection control. Supports programmatic `indeterminate` state (minus icon).

## Attributes

| Attribute  | Values  | Default | Notes                                             |
| ---------- | ------- | ------- | ------------------------------------------------- |
| `checked`  | boolean | `false` | Whether the checkbox is selected.                 |
| `disabled` | boolean | `false` | Prevents interaction.                             |
| `name`     | string  | `""`    | Submitted as a key/value pair with `value`.       |
| `value`    | string  | `"on"`  | Form submission value when checked.               |
| `tabindex` | number  | `0`     | Keyboard focus navigation.                        |

## Properties & Programmatic State

- `indeterminate`: boolean property (not an attribute) that sets a third visual state (renders `minus` icon).

## Slot

Default slot: label content (text or inline HTML). Required indicators are added by wrapping in `<apux-field required="yes">`.

## Events

- `change`: fires when checked state changes.

## JSX example

```tsx
<apux-field label="Terms">
  <apux-checkbox name="terms">I agree to the terms</apux-checkbox>
</apux-field>
<apux-checkbox name="alarm" checked>Acknowledge Alarm</apux-checkbox>
```

Do not substitute a plain `<input type="checkbox">` when `apux-checkbox` is available.
