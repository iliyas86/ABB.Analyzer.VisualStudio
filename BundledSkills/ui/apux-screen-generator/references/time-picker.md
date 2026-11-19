# apux-time-picker

Source: `packages/apux/src/components/time-picker/time-picker.ts`, `time-picker.stories.ts`.

Time selection control.

## Attributes

| Attribute           | Values              | Default                                      | Notes                                      |
| ------------------- | ------------------- | -------------------------------------------- | ------------------------------------------ |
| `value`             | string (`HH:MM:SS`) | `""`                                         | Selected time.                             |
| `name`              | string              | `""`                                         | Form key name.                             |
| `clock-format`      | `12h`, `24h`        | `24h`                                        | Display mode.                              |
| `show-clock-format` | boolean             | `false`                                      | Toggles the format switcher.               |
| `show-seconds`      | boolean             | `false`                                      | Shows seconds segment.                     |
| `time-period`       | `AM`, `PM`          | `AM` (on 12h)                                | Active in 12h mode.                        |
| `min`               | string (`HH:MM:SS`) | `""`                                         | Minimal allowed time.                      |
| `max`               | string (`HH:MM:SS`) | `""`                                         | Maximal allowed time.                      |
| `required`          | boolean             | `false`                                      | Requires time selection in forms.          |
| `msg-required`      | string              | `"It is required to select a time"`          | Validation message when empty.             |
| `msg-min`           | string              | `"The selected time is before the minimal one"` | Validation message when before min.    |
| `msg-max`           | string              | `"The selected time is after the maximal one"`  | Validation message when after max.     |

## Events

- `change`: fires when selected time changes.

## JSX example

```tsx
<apux-time-picker clock-format="24h" show-seconds value="14:30:00" />
```
