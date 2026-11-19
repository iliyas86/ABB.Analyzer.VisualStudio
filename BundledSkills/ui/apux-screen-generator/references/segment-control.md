# apux-segment-control / apux-segment

Source: `packages/apux/src/components/segment-control/segment-control.ts`, `segment-control.stories.ts`.

Grouped control where one segment is selected at a time. Segments are child `apux-segment` elements.

## Attributes

| Component              | Attribute     | Values                   | Default      | Notes                                    |
| ---------------------- | ------------- | ------------------------ | ------------ | ---------------------------------------- |
| `apux-segment-control` | `orientation` | `horizontal`, `vertical` | `horizontal` | Layout direction.                        |
| `apux-segment-control` | `size`        | `medium`, `small`        | `medium`     | Propagated to child segments.            |
| `apux-segment-control` | `variant`     | `default`, `discreet`    | `default`    | Stylistic variation.                     |
| `apux-segment`         | `value`       | string                   | `"on"`       | Segment value submitted when selected.   |
| `apux-segment`         | `name`        | string                   | `""`         | Form key name.                           |
| `apux-segment`         | `selected`    | boolean                  | `false`      | Whether selected.                        |
| `apux-segment`         | `disabled`    | boolean                  | `false`      | Prevents interaction.                    |
| `apux-segment`         | `icon`        | icon name                | none         | Icon inside segment (see [./icon.md](./icon.md)). |

## Events

- `apux-segment` fires `change` and `click` on selection.

## JSX example

```tsx
<apux-segment-control orientation="horizontal" size="medium">
  <apux-segment value="day" selected>
    Day
  </apux-segment>
  <apux-segment value="week">Week</apux-segment>
</apux-segment-control>
```
