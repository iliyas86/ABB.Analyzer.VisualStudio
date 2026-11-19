# apux-select / apux-option

Source: `packages/apux/src/components/select/select.ts`, `select.stories.ts`.

Dropdown selection control. Options are provided as child `apux-option` elements.

## Attributes

| Attribute         | Values            | Default                                           | Notes                                               |
| ----------------- | ----------------- | ------------------------------------------------- | --------------------------------------------------- |
| `placeholder`     | string            | `""`                                              | Shown when nothing is selected.                     |
| `name`            | string            | `""`                                              | Submitted as a key/value pair with `value`.         |
| `value`           | string            | `""`                                              | Selected value.                                     |
| `disabled`        | boolean           | `false`                                           | Prevents interaction.                               |
| `required`        | boolean           | `false`                                           | Requires at least one selection.                    |
| `multiple`        | boolean           | `false`                                           | Allows multiple selections.                         |
| `block`           | boolean           | `false`                                           | Full-width block element.                           |
| `size`            | `medium`, `small` | `medium`                                          | Heights: medium 2.5rem, small 2rem.                 |
| `show-clear-icon` | boolean           | `false`                                           | Shows a clear button.                               |
| `opened`          | boolean           | `false`                                           | Controls whether the option dropdown is open.       |
| `msg-required`    | string            | `"It is required to select at least one option"`  | Validation message shown when `required` and empty. |

## apux-option

| Attribute  | Values  | Default | Notes                                               |
| ---------- | ------- | ------- | --------------------------------------------------- |
| `value`    | string  | `""`    | Option value (defaults to text content if omitted). |
| `name`     | string  | `""`    | Form key name for the option.                       |
| `selected` | boolean | `false` | Whether selected.                                   |
| `disabled` | boolean | `false` | Prevents selection.                                 |

## Events

- `change`: fires when option selection changes.

## JSX example

```tsx
<apux-select placeholder="Choose a level" name="level" block>
  <apux-option value="info">Info</apux-option>
  <apux-option value="warning">Warning</apux-option>
</apux-select>
```

Do not substitute a plain `<select>` when `apux-select` is available.
