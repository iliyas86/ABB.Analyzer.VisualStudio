# apux-textarea

Source: `packages/apux/src/components/textarea/textarea.ts`, `textarea.stories.ts`.

Multi-line text input for longer free-form content.

## Attributes

| Attribute      | Values  | Default            | Notes                                               |
| -------------- | ------- | ------------------ | --------------------------------------------------- |
| `placeholder`  | string  | `""`               | Placeholder string.                                 |
| `name`         | string  | `""`               | Submitted as a key/value pair with `value`.         |
| `value`        | string  | `""`               | Textarea text content.                              |
| `disabled`     | boolean | `false`            | Prevents user interaction.                          |
| `required`     | boolean | `false`            | Blocks form submission when empty.                  |
| `msg-required` | string  | `"Field required"` | Validation message shown when `required` and empty. |
| `block`        | boolean | `false`            | Full-width block element.                           |
| `rows`         | number  | `5`                | Visible row count.                                  |
| `cols`         | number  | `35`               | Visible column count.                               |

## Events

- `change`, `input`: standard form input events.

## JSX example

```tsx
<apux-field label="Notes">
  <apux-textarea name="notes" rows={4} block />
</apux-field>
```

Do not substitute a plain `<textarea>` when `apux-textarea` is available.
