# apux-tag

Source: `packages/apux/src/components/tag/tag.ts`, `tag.stories.ts`.

Label/badge for short metadata.

## Attributes

| Attribute   | Values  | Default | Notes                                          |
| ----------- | ------- | ------- | ---------------------------------------------- |
| `closeable` | boolean | `false` | Displays a close icon button.                  |
| `disabled`  | boolean | `false` | Prevents user interaction.                     |
| `line`      | boolean | `false` | Truncates text with an ellipsis on a single line. |

## Slot

Default slot: tag content (text or inline HTML). Do not use a `label` attribute.

## Events

- `close`: fires when the close icon is clicked.
- `click`: native click activation.

## JSX example

```tsx
<apux-tag>Motor Drive</apux-tag>
<apux-tag closeable>Filter: High Priority</apux-tag>
<apux-tag disabled>Archived</apux-tag>
```
