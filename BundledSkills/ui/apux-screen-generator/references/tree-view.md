# apux-tree-view / apux-tree-view-item

Source: `packages/apux/src/components/tree-view/`, `tree-view.stories.ts`.

Hierarchical tree navigation. `apux-tree-view` is the container; `apux-tree-view-item` represents nodes.

## Attributes

| Component             | Attribute            | Values            | Default       | Notes                                             |
| --------------------- | -------------------- | ----------------- | ------------- | ------------------------------------------------- |
| `apux-tree-view`      | `size`               | `medium`, `small` | `medium`      | Row heights: medium 2.5rem, small 2rem.           |
| `apux-tree-view`      | `selection`          | `row`, `checkbox` | `row`         | Row highlight vs multi-checkbox selection.        |
| `apux-tree-view`      | `search`             | boolean           | `false`       | Shows built-in search filter input.               |
| `apux-tree-view`      | `search-placeholder` | string            | `"Search..."` | Placeholder for the search input.                 |
| `apux-tree-view`      | `multiple`           | boolean           | `false`       | Allows multiple selected rows.                    |
| `apux-tree-view`      | `list`               | boolean           | `false`       | Flattens hierarchy into a list (hides expanders). |
| `apux-tree-view-item` | `text`               | string            | `""`          | Item text label.                                  |
| `apux-tree-view-item` | `open`               | boolean           | `false`       | Whether child items are expanded.                 |
| `apux-tree-view-item` | `selected`           | boolean           | `false`       | Whether the node is selected.                     |
| `apux-tree-view-item` | `disabled`           | boolean           | `false`       | Prevents interaction.                             |
| `apux-tree-view-item` | `icon`               | icon name         | none          | Leading node icon (see [./icon.md](./icon.md)).   |

## Events

- `open`: CustomEvent fired by `apux-tree-view-item` on expand/collapse.
- `select`: CustomEvent fired on item selection.

## JSX example

```tsx
<apux-tree-view size="medium" selection="row" search>
  <apux-tree-view-item text="Plant Substation Alpha" icon="factory" open>
    <apux-tree-view-item text="Pump 1" icon="pump" selected />
    <apux-tree-view-item text="Pump 2" icon="pump" />
  </apux-tree-view-item>
</apux-tree-view>
```
