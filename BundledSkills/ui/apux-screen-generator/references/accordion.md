# apux-details / apux-accordion

Source: `packages/apux/src/components/details/details.ts`, `accordion/accordion.ts`, `details.stories.ts`.

`apux-details` is a collapsible section. `apux-accordion` wraps multiple details; when `multiple` is omitted, expanding one collapses the others.

## Attributes

| Component        | Attribute   | Values            | Default   | Notes                                        |
| ---------------- | ----------- | ----------------- | --------- | -------------------------------------------- |
| `apux-details`   | `open`      | boolean           | `false`   | Whether the section is expanded.             |
| `apux-details`   | `summary`   | string            | `""`      | Header text.                                 |
| `apux-details`   | `expand-on` | `summary`, `icon` | `summary` | Trigger target for expansion.                |
| `apux-details`   | `content`   | string            | `""`      | Plain text content fallback.                 |
| `apux-accordion` | `multiple`  | boolean           | `false`   | Allows multiple details open simultaneously. |

## Slots

- `slot="summary"`: custom summary header HTML.
- Default slot: collapsible content.

## Events

- `apux-details` fires `toggle` with `event.detail.opened: boolean`.

## JSX example

```tsx
<apux-accordion multiple>
  <apux-details summary="Network Configuration" open>
    <div style={{ padding: "0.5rem 0" }}>
      <apux-field label="Subnet Mask">
        <apux-input value="255.255.255.0" block />
      </apux-field>
    </div>
  </apux-details>
  <apux-details summary="Security">
    <apux-checkbox checked>Enforce TLS 1.3</apux-checkbox>
  </apux-details>
</apux-accordion>
```
