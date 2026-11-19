# apux-avatar

Source: `packages/apux/src/components/avatar/avatar.ts`, `avatar.scss`, `avatar.stories.ts`.

Displays a user's initials (from `name`) or an image (from `src`).

## Attributes

| Attribute | Values                           | Default  | Notes                                                 |
| --------- | -------------------------------- | -------- | ----------------------------------------------------- |
| `size`    | `extra-small`, `small`, `medium` | `medium` | Sizes: medium 2.5rem, small 2rem, extra-small 1.5rem. |
| `name`    | string                           | `""`     | Full name; 2-letter uppercase initials are generated. |
| `src`     | string                           | `""`     | Image path.                                           |

## Fallbacks

If the image fails or is absent, initials render. If both are absent, a fallback icon (`warning-triangle`) shows.

## JSX example

```tsx
<apux-avatar name="Alice Miller" size="medium" />
<apux-avatar src="/avatars/operator-1.jpg" name="John Doe" size="small" />
```
