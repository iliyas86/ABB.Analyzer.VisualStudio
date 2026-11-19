# apux-spinner-loader

Source: `packages/apux/src/components/spinner-loader/spinner-loader.ts`, `spinner-loader.stories.ts`.

Loading state indicator.

## Attributes

| Attribute | Values                     | Default   | Notes                                                        |
| --------- | -------------------------- | --------- | ------------------------------------------------------------ |
| `size`    | `small`, `medium`, `large` | `medium`  | Loader diameter.                                             |
| `variant` | `default`, `discreet`      | `default` | `discreet` uses secondary loading fill.                      |
| `status`  | `default`, `success`, `error` | `default` | When set to `success` shows checkmark; `error` shows close. |

## JSX example

```tsx
<apux-spinner-loader size="medium" />
<apux-spinner-loader size="small" status="success" />
<apux-spinner-loader size="large" status="error" />
```
