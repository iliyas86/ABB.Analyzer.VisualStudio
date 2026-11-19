# ABB UX Guidelines & Brand Principles (PCP / Industrial Operations)

Source: ABB CommonUX, ABB UX Principles, ABB Brand Guidelines, and Process Control Platform (PCP) Industrial Operations Standards.

APUX provides the authorized component building blocks; these guidelines dictate how to compose them so the resulting screens feel authentically ABB, especially in high-reliability Process Control Platform (PCP) industrial operations.

---

## 1. Core Brand & UX Principles

### Humanize the Technology

Process control interfaces must be intuitive, natural, and mastered with a minimal learning curve. Design from the operator's and field technician's perspective, not from the internal software or PLC architecture:

- Group information by the operator's mental model (e.g. equipment loop, process area, operational task), not database tables or microservice boundaries.
- Support high situational awareness: vital process variables, alarms, and operating modes must be recognizable at a glance from across the workstation.
- Use plain language: write "Motor Current", not "ICR_01A"; write "Bearing Temperature", not "TE_4021"; write "Discharge Pressure", not "PT_102". Avoid cryptic internal acronyms.

### Red is a Weapon, Not Wallpaper

ABB Red (`#FF000F`, RGB 255/0/15) is our most distinct brand asset. Use it surgically:

- **Reserved exclusively for:**
  1. The single primary action on a screen (via `apux-button variant="primary"`).
  2. Critical system alerts, trip conditions, and emergency stop/critical errors (`apux-status status="error"`).
  3. High-priority active states requiring immediate operator intervention.
- **Never use red as:**
  - Page backgrounds or card fills.
  - Decorative accent lines, borders, or table row striping.
  - Secondary button fills or navigational tab fills.
- **Rule:** Greys carry the structural architecture; red carries decisive meaning and urgency.

### Ample White Space & Calm Canvas

Industrial screens often risk high cognitive overload. Counteract this with structured, calm space:

- **Canvas:** Use `--apux-background-default` (`#f5f5f5` in light theme, `#1f1f1f` in dark theme) for the overall page canvas.
- **Surfaces:** Use `--apux-background-alternative` (`#ffffff` in light theme, `#333333` in dark theme) for cards, dialogs, and sidebars.
- **Never use black backgrounds in light theme** or pure harsh black cards. Let the neutral greys provide breathing room around dense data displays.

### Functional Colors Stay Strictly Functional

Semantic status colors convey system health and safety state. Never use them decoratively:

- **Success (`--apux-status-success` / `#21a67a`):** Normal operating condition, running state, verified interlock, successful calibration.
- **Info (`--apux-status-info` / `#0052ff`):** Advisory messages, scheduled maintenance notices, informational tooltips.
- **Warning (`--apux-status-warning` / `#ffa200`):** Approaching operating limit, minor deviation, caution required, unacknowledged warning.
- **Error (`--apux-status-error` / `#ef3934`):** Process trip, safety interlock open, hardware fault, validation failure.
- **Accessibility Rule:** Never rely on color alone to communicate status. Always pair status color with explicit text labels and authorized APUX icons (e.g. `icon="warning-circle-1"`, `icon="error-circle-1"`, `icon="check-mark-circle-1"`).

---

## 2. Typography Discipline (ABBvoice)

Use the `"ABBvoice"` type scale with strict weight hierarchies:

| Weight   | Name    | Allowed Usage                                                                                 |
| -------- | ------- | --------------------------------------------------------------------------------------------- |
| **300**  | Light   | Descriptive secondary text, field helper explanations, long-form reference copy.              |
| **400**  | Regular | Standard body text, table cell content, measurement units.                                    |
| **500**  | Medium  | Form field labels (`apux-field`), button text, tab labels, navigation items, card subheaders. |
| **700**  | Bold    | Page titles (H1), major section headers (H2), critical KPI figures.                           |
| _No 600_ | _None_  | **Do not use font-weight 600.** Jump directly from 500 (Medium) to 700 (Bold).                |

### Numerical Data Alignment (Industrial / PCP)

- Use `font-variant-numeric: tabular-nums` for measurements, instrument readings, and time stamps so values do not jitter or misalign as digits change.
- Right-align numerical columns in tables and KPI cards.
- Always include explicit engineering units (`rpm`, `bar`, `°C`, `kW`, `A`, `m³/h`, `%`) in secondary text (`--apux-foreground-secondary`) next to or below values.

---

## 3. Action Hierarchy & Button Discipline

### Exactly One Primary Action Per View

Every screen or dialog must have exactly **one** primary call to action:

- `variant="primary"`: The single dominant task on the page (e.g. "Save Configuration", "Apply Setpoints", "Acknowledge All").
- `variant="default"` / `variant="ghost"`: Secondary or supporting actions (e.g. "Export Log", "Refresh", "Cancel", "Filter").
- `variant="discreet"`: Tertiary or optional utility actions (e.g. "Reset to Defaults").
- If multiple buttons compete for visual dominance with red fills, the screen loses clarity and increases operator risk.

---

## 4. PCP Operational Layout & Component Conventions

### Plant Hierarchy & Breadcrumbs

Industrial operators navigate hierarchical plant models (Enterprise > Site > Area > Unit > Asset):

- Always place `apux-breadcrumbs` at the top of detail screens to orient the operator in the plant hierarchy.
- Use `apux-toolbar` beneath or beside the breadcrumbs to anchor view-level actions (Refresh, Time Range Selector, Export, Mode Selector).

### Process Cards & Instrument Clusters

- Group related sensors, actuators, and control parameters into discrete `apux-card` containers.
- Each card should feature:
  1. A clear header (ABBvoice 500, e.g. `Feed Pump P-101`).
  2. A status indicator (`apux-status`) showing current state.
  3. Key process variables (PV), setpoints (SP), and output percentages (OP) with tabular numbers and units.
  4. Local control inputs wrapped in `apux-field`.

### Safety & Confirmation for Control Actions

- Destructive, safety-critical, or equipment-stopping actions must never be triggered by an unconfirmed single click.
- Use `apux-dialog` with `modal` set to confirm setpoint overrides, manual mode switches, or emergency interlock bypasses.

### 24/7 Control Room Dark Theme

PCP installations operate 24/7 in dim control rooms where light screens cause eye fatigue:

- Support `apux-darkness` seamlessly.
- Never hard-code `#ffffff`, `#000000`, or arbitrary hex codes in CSS or inline styles; rely exclusively on `--apux-*` tokens so the entire screen flips between light and dark without contrast loss.

---

## 5. Checklist: Does This Screen Feel Like ABB / PCP?

- [ ] **One Primary Action:** Is there exactly one primary button (`variant="primary"`) on the page?
- [ ] **Red Discipline:** Is red used only for the primary action or error/trip alerts - never as background or decoration?
- [ ] **Calm Canvas:** Is `--apux-background-default` used for page canvas and `--apux-background-alternative` for cards?
- [ ] **Hierarchy:** Does the screen feature plant hierarchy breadcrumbs (`apux-breadcrumbs`)?
- [ ] **Real Words:** Are instrument labels in clear operator terms rather than obscure PLC/SCADA tags?
- [ ] **Tabular Numbers:** Are process values right-aligned with clear engineering units?
- [ ] **Typography Hierarchy:** Does typography strictly adhere to 300 / 400 / 500 / 700 weights (no 600)?
- [ ] **Accessible Status:** Are all alarm states accompanied by text labels and icons, not color alone?
- [ ] **Theme Resilience:** Are all colors derived from `--apux-*` CSS variables, supporting `apux-darkness`?
