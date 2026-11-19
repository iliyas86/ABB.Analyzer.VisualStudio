# apux-button

Source: `packages/apux/src/components/button/button.ts`, `button.scss`, `button.stories.ts`.

Interactive element for triggering an action (submit a form, open a dialog, run a command).

## Attributes

| Attribute  | Values                                    | Default   | Notes                                                                                          |
| ---------- | ----------------------------------------- | --------- | ---------------------------------------------------------------------------------------------- |
| `type`     | `submit`, `reset`, `button`               | `submit`  | Native HTML button semantics. `submit`/`reset` only act inside a `<form>`.                     |
| `variant`  | `default`, `primary`, `ghost`, `discreet` | `default` | `primary` for the main action in a form; only one primary per view.                            |
| `size`     | `medium`, `small`, `extra-small`          | `medium`  | Heights: medium 2.5rem, small 2rem, extra-small 1.5rem.                                        |
| `disabled` | boolean                                   | `false`   | Prevents interaction; also blocks the click handler.                                           |
| `block`    | boolean                                   | `false`   | Makes the button a block-level element (full width of its container).                          |
| `name`     | string                                    | `""`      | Submitted as a key/value pair with `value` when `type="submit"`.                               |
| `value`    | string                                    | `""`      | Paired with `name` on submit.                                                                  |
| `icon`     | icon name (see [./icon.md](./icon.md))    | none      | Renders the icon inside the button. If there is no slotted text, the button becomes icon-only. |

## Variant styling

- `default`: subtle fill `--apux-fill-secondary`.
- `primary`: high-emphasis `--apux-fill-primary` with inverted text.
- `ghost`: transparent background, 2px `--apux-border-default` border.
- `discreet`: transparent, no border; ideal for toolbars and icon-only buttons.

## Slot

Default slot: the button's label (text or inline HTML).

## Events

- `click`: native pointer/keyboard activation event (fires on click, Space, or Enter).

## JSX example

```tsx
<apux-button variant="primary" type="submit">Save</apux-button>
<apux-button variant="ghost" type="button" icon="edit">Edit Record</apux-button>
<apux-button variant="discreet" size="extra-small" icon="close" />
```

Do not substitute a plain `<button>` or a different icon/button package when `apux-button` is available.
