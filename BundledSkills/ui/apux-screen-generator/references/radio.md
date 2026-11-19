# apux-radio

Source: `packages/apux/src/components/radio/radio.ts`, `radio.stories.ts`.

Single-choice selection control within a group sharing the same `name`.

## Attributes

| Attribute  | Values  | Default | Notes                                              |
| ---------- | ------- | ------- | -------------------------------------------------- |
| `checked`  | boolean | `false` | Whether this radio is selected.                    |
| `disabled` | boolean | `false` | Prevents user interaction.                         |
| `name`     | string  | `""`    | Groups radios; only one in a group can be checked. |
| `value`    | string  | `"on"`  | Submitted value when checked.                      |

## Slot

Default slot: label content (text or inline HTML).

## Events

- `change`: fires when selection changes.

## JSX example

```tsx
<apux-field label="Priority" direction="vertical" align-items="start">
  <apux-radio name="priority" value="low">Low</apux-radio>
  <apux-radio name="priority" value="high" checked>High</apux-radio>
</apux-field>
```

Do not substitute a plain `<input type="radio">` when `apux-radio` is available.
