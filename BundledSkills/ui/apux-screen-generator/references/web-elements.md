# Web Elements (native HTML styled by APUX)

Source: `web-elements.stories.tsx`.

Native HTML elements styled by the APUX stylesheet. Use these for content and semantics; use APUX custom elements for controls.

- Headlines: h1-h4, ABBvoice typeface.
- Paragraphs: body text.
- Link: `<a href>` navigation.
- Strong: `<strong>` bold (700).
- Emphasized: `<em>`.
- Code: `<pre>` pre-formatted text.
- Abbreviations: `<abbr title>` with expansion on hover.
- Font weights: 300 (light), 400 (normal), 500 (medium), 700 (bold).

## Usage

```html
<h1>Headline 1</h1>
<p>Body text.</p>
<a href="/">Home</a>
<strong>Important</strong>
<em>Emphasized</em>
<pre>code</pre>
<abbr title="User Interface/User Experience">UI/UX</abbr>
```

Use `font-weight: 300/400/500/700` rather than deprecated family names.
