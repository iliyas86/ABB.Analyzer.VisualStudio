# Stylesheet Integration

Source: `packages/apux/src/apux.scss`, `styles/_base.scss`, `_elements.scss`, `_mixins.scss`, `css-in-js/`.

## Required stylesheet ID

APUX components adopt the stylesheet into their shadow roots at connection time. The stylesheet must carry `id="apux-style"`:

```html
<link
  id="apux-style"
  rel="stylesheet"
  href="node_modules/@abb-hmi/apux/dist/apux.css"
/>
```

In React, importing the package stylesheet in the entry point handles this:

```ts
import "@abb-hmi/apux";
import "@abb-hmi/apux/apux.css";
```

## SCSS imports for custom components

```scss
@use "@abb-hmi/apux/styles/base" as *;
@use "@abb-hmi/apux/spacing.scss" as *;
@use "@abb-hmi/apux/variables.scss" as *;

.my-custom-widget {
  background-color: var(--apux-background-alternative);
  border: $border-width solid var(--apux-border-default);
  border-radius: $border-radius-medium;
  padding: $space-double;
  @include focused;
}
```

## CSS-in-JS tokens

```ts
import {
  space,
  spaceHalf,
  spaceDouble,
  borderRadius,
  borderRadiusSmall,
  inRem,
  inPx,
} from "@abb-hmi/apux/css-in-js";

const CardContainer = styled.div`
  padding: ${spaceDouble}; // '1rem'
  border-radius: ${borderRadiusSmall}; // '0.25rem'
  border: ${inPx.borderWidthThin} solid var(--apux-border-default);
`;
```

## Theming and custom overrides

Override semantic tokens under a class loaded after `#apux-style`:

```css
.theme-high-contrast {
  --apux-fill-primary: #002d72;
  --apux-focus: #ff0055;
}
```

Apply the class to `<body>` or any sub-container.
