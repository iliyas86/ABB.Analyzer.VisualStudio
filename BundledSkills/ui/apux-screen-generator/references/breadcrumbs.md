# apux-breadcrumb / apux-breadcrumbs

Source: `packages/apux/src/components/breadcrumbs/breadcrumb.ts`, `breadcrumbs.ts`, `breadcrumb.stories.ts`.

`apux-breadcrumbs` is the container; `apux-breadcrumb` is a single item.

## Attributes

| Component          | Attribute | Values | Default | Notes                                      |
| ------------------ | --------- | ------ | ------- | ------------------------------------------ |
| `apux-breadcrumb`  | `href`    | string | `""`    | Link target.                               |
| `apux-breadcrumbs` | -         | -      | -       | Container; children are `apux-breadcrumb`. |

## JSX example

```tsx
<apux-breadcrumbs>
  <apux-breadcrumb href="/plants">Plants</apux-breadcrumb>
  <apux-breadcrumb href="/plants/nordic">Nordic Facility</apux-breadcrumb>
  <apux-breadcrumb>Turbine 4</apux-breadcrumb>
</apux-breadcrumbs>
```
