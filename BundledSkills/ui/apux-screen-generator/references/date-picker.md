# apux-date-picker

Source: `packages/apux/src/components/date-picker/date-picker.ts`, `date-picker.stories.ts`.

Date selection control with an internal calendar. Can be embedded inline or popped up via `apux-input type="date"` / `type="datetime-local"`.

## Attributes

| Attribute      | Values                | Default                                          | Notes                                |
| -------------- | --------------------- | ------------------------------------------------ | ------------------------------------ |
| `value`        | string (`YYYY-MM-DD`) | `""`                                             | Selected date.                       |
| `value-end`    | string (`YYYY-MM-DD`) | `""`                                             | End date when `range` is enabled.    |
| `name`         | string                | `""`                                             | Form submission key for value.       |
| `name-end`     | string                | `""`                                             | Form submission key for value-end.   |
| `min`          | string (`YYYY-MM-DD`) | none                                             | Minimal allowed date.                |
| `max`          | string (`YYYY-MM-DD`) | none                                             | Maximal allowed date.                |
| `range`        | boolean               | `false`                                          | Enables date-range picking.          |
| `required`     | boolean               | `false`                                          | Requires date selection in forms.    |
| `msg-required` | string                | `"It is required to select a date"`              | Validation message when empty.       |
| `msg-min`      | string                | `"The selected date is before the minimal one"`  | Validation message for min boundary. |
| `msg-max`      | string                | `"The selected date is after the maximal one"`   | Validation message for max boundary. |
| `msg-bc`       | string                | `"This calendar does not support B.C. dates"`    | Validation message for dates < 1 AD. |

## Events

- `change`: fires when selected date or date-range changes.

## JSX example

```tsx
<apux-date-picker range value="2026-10-01" value-end="2026-10-15" />
```
