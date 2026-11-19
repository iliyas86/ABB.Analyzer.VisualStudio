# apux-menu / apux-menu-item / apux-menu-header

Source: `packages/apux/src/components/menu/`, `menu.stories.ts`.

`apux-menu` is the container. Children: `apux-menu-item` (selectable), `apux-menu-header` (section label). Use `apux-divider` for separators.

## Attributes

| Component          | Attribute     | Values            | Default  | Notes                                             |
| ------------------ | ------------- | ----------------- | -------- | ------------------------------------------------- |
| `apux-menu`        | `size`        | `medium`, `small` | `medium` | Menu item heights: medium 2.5rem, small 2rem.     |
| `apux-menu-item`   | `icon`        | icon name         | none     | Leading icon (see [./icon.md](./icon.md)).        |
| `apux-menu-item`   | `href`        | string            | `""`     | Link navigation target.                           |
| `apux-menu-item`   | `disabled`    | boolean           | `false`  | Prevents interaction.                             |
| `apux-menu-item`   | `selected`    | boolean           | `false`  | Highlighted state.                                |
| `apux-menu-item`   | `multiselect` | boolean           | `false`  | Adds an inline checkbox for multi-item selection. |
| `apux-menu-header` | -             | -                 | -        | Section label.                                    |

## JSX example

```tsx
<apux-menu size="medium">
  <apux-menu-header>Actions</apux-menu-header>
  <apux-menu-item icon="copy">Copy Configuration</apux-menu-item>
  <apux-menu-item icon="edit">Rename</apux-menu-item>
  <apux-divider />
  <apux-menu-item icon="trash" disabled>
    Delete
  </apux-menu-item>
</apux-menu>
```
