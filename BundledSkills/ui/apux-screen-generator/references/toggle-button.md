# apux-toggle-button

Source: `packages/apux/src/components/toggle-button/toggle-button.ts`, `toggle-button.stories.ts`.

Button that toggles between pressed and unpressed states.

## Attributes

| Attribute  | Values                | Default   | Notes                                                  |
| ---------- | --------------------- | --------- | ------------------------------------------------------ |
| `checked`  | boolean               | `false`   | Whether the toggle is active.                          |
| `disabled` | boolean               | `false`   | Prevents user interaction.                             |
| `variant`  | `default`, `discreet` | `default` | Stylistic variation.                                   |
| `size`     | `medium`, `small`     | `medium`  | Heights: medium 2.5rem, small 2rem.                    |
| `icon`     | icon name             | none      | Icon shown in the button (see [./icon.md](./icon.md)). |
| `name`     | string                | `""`      | Form key name.                                         |
| `value`    | string                | `"on"`    | Form value submitted when checked.                     |
| `block`    | boolean               | `false`   | Full-width block element.                              |

## Slot

Default slot: optional label text.

## Events

- `change`: fires when checked state changes.
- `click`: pointer/keyboard click event.

## JSX example

```tsx
<apux-toggle-button icon="lock-closed" checked />
<apux-toggle-button variant="discreet" icon="bookmark">Bookmark</apux-toggle-button>
```

Do not substitute a plain `<button>` when `apux-toggle-button` is available.
