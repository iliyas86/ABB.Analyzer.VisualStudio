# apux-tab-panes / apux-tab-list / apux-tab / apux-tab-pane

Source: `packages/apux/src/components/tab-panes/`, `tab-list/`, `tab/`, `tab.stories.ts`.

`apux-tab-list` holds `apux-tab` items; `apux-tab-panes` holds `apux-tab-pane` content.

## Attributes

| Component        | Attribute      | Values                                       | Default     | Notes                                           |
| ---------------- | -------------- | -------------------------------------------- | ----------- | ----------------------------------------------- |
| `apux-tab-panes` | `variant`      | `primary`, `secondary`, `secondary-inverted` | `secondary` | Visual container theme.                         |
| `apux-tab-panes` | `display-list` | `always`, `multiple`, `never`                | `always`    | Tab strip visibility.                           |
| `apux-tab-list`  | `variant`      | `primary`, `secondary`, `secondary-inverted` | `primary`   | Responsive overflow to collapsed dropdown menu. |
| `apux-tab`       | `selected`     | boolean                                      | `false`     | Whether selected.                               |
| `apux-tab`       | `disabled`     | boolean                                      | `false`     | Prevents interaction.                           |
| `apux-tab`       | `closeable`    | boolean                                      | `false`     | Shows close button.                             |
| `apux-tab`       | `unsaved`      | boolean                                      | `false`     | Shows unsaved dot badge on close button.        |
| `apux-tab`       | `icon`         | icon name                                    | none        | Tab icon (see [./icon.md](./icon.md)).          |
| `apux-tab-pane`  | `text`         | string                                       | `""`        | Pane title used in tab list.                    |
| `apux-tab-pane`  | `icon`         | icon name                                    | none        | Icon passed to corresponding tab.               |
| `apux-tab-pane`  | `selected`     | boolean                                      | `false`     | Active pane.                                    |
| `apux-tab-pane`  | `closeable`    | boolean                                      | `false`     | Enables tab close button.                       |
| `apux-tab-pane`  | `closed`       | boolean                                      | `false`     | Hides pane and tab.                             |
| `apux-tab-pane`  | `unsaved`      | boolean                                      | `false`     | Unsaved badge indicator.                        |
| `apux-tab-pane`  | `draggable`    | boolean                                      | `false`     | Enables tab reordering.                         |

## Events

- `apux-tab` fires `change` on selection and `close` on close button click.

## JSX example

```tsx
<apux-tab-panes variant="secondary">
  <apux-tab-pane text="Live Alarms" icon="alarm-bell" selected>
    <p>Active alarms list...</p>
  </apux-tab-pane>
  <apux-tab-pane text="Historical Trends" icon="trend-1">
    <p>Trends chart...</p>
  </apux-tab-pane>
</apux-tab-panes>
```
