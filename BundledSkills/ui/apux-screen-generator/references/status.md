# apux-status

Source: `packages/apux/src/components/status/status.ts`, `status.stories.ts`.

Status indicator. Variants: success, warning, error, info. Block variant available.

## Attributes

| Attribute | Values                                | Default     | Notes                                                       |
| --------- | ------------------------------------- | ----------- | ----------------------------------------------------------- |
| `status`  | `success`, `info`, `warning`, `error` | `success`   | Sets semantic color and automatically renders matching icon. |
| `block`   | boolean                               | `false`     | Displays as a full-width block element.                     |

## Icon mapping

- `success`: `check-mark-circle-1`
- `info`: `information-circle-1`
- `warning`: `warning-circle-1`
- `error`: `error-circle-1`

## JSX example

```tsx
<apux-status status="success">Operational</apux-status>
<apux-status status="error">Communication Failure</apux-status>
<apux-status status="warning">Maintenance Due</apux-status>
```
