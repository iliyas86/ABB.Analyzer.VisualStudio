# apux-dialog

Source: `packages/apux/src/components/dialog/dialog.ts`, `dialog.scss`, `dialog.stories.ts`.

Modal dialog for focused interaction.

## Attributes

| Attribute        | Values             | Default   | Notes                                                        |
| ---------------- | ------------------ | --------- | ------------------------------------------------------------ |
| `header`         | string             | `""`      | Dialog title bar text.                                       |
| `opened`         | boolean            | `false`   | Whether the dialog is displayed.                             |
| `modal`          | boolean            | `false`   | Modal behavior with backdrop overlay.                        |
| `draggable`      | boolean            | `false`   | Allows dragging by the header.                               |
| `keep-in-window` | string             | none      | Keeps dialog in viewport when dragging (e.g. `2rem`, `20px`). |
| `status`         | `default`, `error` | `default` | `error` status adds a top indicator bar and error styling.   |
| `resize`         | boolean            | `false`   | Enables corner/edge resizers.                                |
| `no-close`       | boolean            | `false`   | Hides the close button.                                      |
| `free-mode`      | boolean            | `false`   | Removes internal padding and actions slot for custom layout. |

## Slots

- `slot="actions"`: footer action buttons.
- `slot="header"`: custom header content.
- Default slot: dialog body.

## Events

- `close`: fires when the dialog close button is clicked.

## JSX example

```tsx
<apux-dialog header="Confirm Reset" modal opened>
  <p>Are you sure you want to restart controller node 1?</p>
  <div slot="actions">
    <apux-button variant="discreet">Cancel</apux-button>
    <apux-button variant="primary">Restart</apux-button>
  </div>
</apux-dialog>
```
