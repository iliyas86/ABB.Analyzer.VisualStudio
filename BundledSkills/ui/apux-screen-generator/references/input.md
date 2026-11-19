# apux-input

Source: `packages/apux/src/components/input/input.ts`, `input.scss`, `input.stories.ts`.

Single-line form control.

## Attributes

| Attribute              | Values                                                                                          | Default            | Notes                                                           |
| ---------------------- | ----------------------------------------------------------------------------------------------- | ------------------ | --------------------------------------------------------------- |
| `type`                 | `text`, `email`, `number`, `password`, `search`, `tel`, `url`, `date`, `time`, `datetime-local` | `text`             | `date`/`time`/`datetime-local` pair with internal picker logic. |
| `placeholder`          | string                                                                                          | `""`               | Placeholder string.                                             |
| `name`                 | string                                                                                          | `""`               | Submitted as a key/value pair with `value`.                     |
| `value`                | string                                                                                          | `""`               | Current input value.                                            |
| `size`                 | `medium`, `small`                                                                               | `medium`           | Heights: medium 2.5rem, small 2rem.                             |
| `disabled`             | boolean                                                                                         | `false`            | Prevents user interaction.                                      |
| `required`             | boolean                                                                                         | `false`            | Blocks form submission when empty.                              |
| `msg-required`         | string                                                                                          | `"Field required"` | Validation message shown when `required` and empty.             |
| `icon`                 | icon name (see [./icon.md](./icon.md))                                                          | none               | Leading icon.                                                   |
| `prefix`               | string                                                                                          | `""`               | Static text shown before the value (e.g. `$`, `ID:`).           |
| `suffix`               | string                                                                                          | `""`               | Static text shown after the value (e.g. `kg`, `kW`).            |
| `block`                | boolean                                                                                         | `false`            | Full-width block element.                                       |
| `pattern`              | regex string                                                                                    | `""`               | Native regex pattern validation.                                |
| `autocomplete`         | standard HTML autocomplete value                                                                | `"on"`             | Browser autofill.                                               |
| `min`                  | number                                                                                          | undefined          | Minimum value for numeric type.                                 |
| `max`                  | number                                                                                          | undefined          | Maximum value for numeric type.                                 |
| `step`                 | number                                                                                          | `1`                | Increment/decrement step for numeric type.                      |
| `hide-numeric-buttons` | boolean                                                                                         | `false`            | Hides stepper arrows on numeric inputs.                         |
| `date-format`          | `default`, `us`, `iso`                                                                          | none               | Display format for date inputs.                                 |
| `time-format`          | `default`, `with-seconds`                                                                       | `default`          | Display format for time inputs.                                 |
| `min-date`, `max-date` | string (`YYYY-MM-DD`)                                                                           | none               | Date boundary constraints.                                      |
| `min-time`, `max-time` | string (`HH:MM:SS`)                                                                             | none               | Time boundary constraints.                                      |
| `show-seconds`         | boolean                                                                                         | `false`            | For time / datetime-local types.                                |
| `clock-format`         | `12h`, `24h`                                                                                    | `24h`              | For time / datetime-local types.                                |

## Events

- `change`, `input`: standard form input events.
- `icon-click`: CustomEvent triggered when the embedded icon is clicked.

## States

Default, `:hover`, `:active`, `[disabled]`, `:invalid`/`[internals-invalid]` (error border and background), focused.

## Label and description

Wrap the input in `apux-field` to add a label and/or helper text instead of using deprecated `label`/`description` attributes:

```tsx
<apux-field label="Email" description="We only use this to send a receipt">
  <apux-input type="email" name="email" required block />
</apux-field>
```

## JSX example

```tsx
<apux-field label="Amount">
  <apux-input
    type="number"
    name="amount"
    min={0}
    max={100}
    step={1}
    prefix="$"
    block
  />
</apux-field>
```

Do not substitute a plain `<input>` or a different form library when `apux-input` is available.
