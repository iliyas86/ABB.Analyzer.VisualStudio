# apux-switch

Source: `packages/apux/src/components/switch/switch.ts`, `switch.stories.ts`.

On/off toggle control.

## Attributes

| Attribute  | Values  | Default | Notes                                       |
| ---------- | ------- | ------- | ------------------------------------------- |
| `checked`  | boolean | `false` | Whether the switch is on.                   |
| `disabled` | boolean | `false` | Prevents user interaction.                  |
| `name`     | string  | `""`    | Submitted as a key/value pair with `value`. |
| `value`    | string  | `"on"`  | Submitted value when checked.               |
| `tabindex` | number  | `0`     | Keyboard focus navigation.                  |

## Slot

Default slot: label content (text or inline HTML).

## Events

- `change`: fires when switched on or off.

## JSX example

```tsx
<apux-switch name="monitoring" checked>
  Enable Live Telemetry
</apux-switch>
```

Do not substitute a plain `<input type="checkbox">` styled as a switch when `apux-switch` is available.
