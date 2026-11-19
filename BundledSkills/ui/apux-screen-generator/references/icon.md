# apux-icon

Source: `packages/apux/src/components/icon/icon.ts`, `icon.stories.ts`, `packages/apux/src/svg-icons/`.

Inline SVG icon renderer.

## Attributes

| Attribute | Values                                 | Default   | Notes                               |
| --------- | -------------------------------------- | --------- | ----------------------------------- |
| `name`    | one of the authorized icon names below | `"close"` | Unknown names fall back to `close`. |
| `size`    | `small`, `medium`, `large`             | `small`   | small: 1rem, medium: 1.5rem, large: 2rem. |

## Styling

Path fill is controlled via CSS variable `--color` on the host:
```css
apux-icon {
  --color: var(--apux-status-success);
}
```

## JSX example

```tsx
<apux-icon name="wrench" size="medium" />
```

The same `name` values are accepted by the `icon` attribute on `apux-button`, `apux-input`, `apux-tab`, `apux-menu-item`, etc. Only use a name from the authorized list below; do not invent or guess an icon name.

## Authorized icon names (391 icons matching src/svg-icons/)

acknowledge-alarm, acknowledge-visible-alarm, add-drives, add-multiple, add-user, advanced-settings, alarm-bell, alarm-list, align, align-bottom, align-horizontal-center, align-left, align-right, align-top, align-vertical-center, analyze-document, anchor, audio-off, audio-on, background, bar-chart, battery-charging, battery-empty, battery-full, battery-half, battery-high, battery-low, bearing, binary-data, bluetooth, bookmark, boolean, briefcase, bring-to-front, broadcast, cabinet, cabinet-1, cabinet-2, cabinet-3, cabinet-4, calculator, calendar, calendar-date, calibration, call, call-end, call-missed, call-outline, camera, caret-down, caret-left, caret-right, caret-up, cart, certificate-document-1, certificate-document-2, charging, chat, chat-1, chat-2, check-mark, check-mark-circle-1, check-mark-circle-2, check-mark-light, chevron-down, chevron-up, clear, close, close-light, cloud, comment, comment-1, comment-2, computer, connect, connection, controller-cabinet, controls-and-settings, copy, create-backup, cut, dashboard, dashboard-1, dashboard-2, data-editor, database, database-backup, database-new, datebase-backup-restore, decimal, delete-drives, devices, disconnect, distribution, document, document-excel, document-new, document-pdf, document-word, documents, dollar, double-down, double-left, double-right, double-up, down, down-arrow, download, download-from-cloud, draggable, drive, drive-add, drive-connected, drive-delete, drives-connected, drives-error, edit, end-call, envelope, error-circle-1, error-circle-2, euro, event, event-list, execution, export, face-plate, factory, fieldbus, file, file-analyze, file-new, file-refresh, filter, folder, folder-new, folder-open, forward, fullscreen, gauge, gauge-1, gauge-2, gbp, generator, geographic-location, globe, graphic-display, group, hardware-devices, help-circle-1, help-circle-2, hide, hierarchy, history, home, hourglass, image, import, information-circle-1, information-circle-2, io-devices, io-signals, jog-linear, jog-planar, jog-reorient, jog-reoriented, joystick, key, label, lead-through, left, left-arrow, level, light-bulb, link, list, location, location-1, location-2, location-outline, lock-closed, lock-open, log-in, log-out, loop, magnet, mail, make-same-height, make-same-size, make-same-width, map, matrix, maximize, maximum-value, menu, menu-narrow, merge, microphone, microphone-off, minimize, minimum-value, minus, minus-in-circle, missed-call, modify-rapid-position, moon, more, motor, motor-voltage, network, network-disconnected, network-signal-strength-level-1, network-signal-strength-level-2, network-signal-strength-level-3, network-status, network-status-1, network-status-2, new-document, not-allowed, numbered-list, numericals, object, object-container-1, object-container-2, open-in-new-window, panel, paper-clip, paste, pause, payload, pie-chart, pin, plant, play, plugin, plus, plus-in-circle, pop-out-window, power-on-off, powertrain, pressure, pressure-1, pressure-2, prevent-turning-fault, print, program-pointer, pump, qr-code, qrcode, rapid-tasks, rearrange, redo, refresh, remove, reports, reset, reset-user-data, resistor, restore-backup, rewind, right, right-arrow, robot, robot-arm, robot-axis, robot-cabinet, robot-cabinet-1, robot-cabinet-2, robot-tool, rotate-left-90, rotate-left-180, rotate-left-270, rotate-right-90, rotate-right-180, rotate-right-270, save, save-as, screen, search, select, send, send-to-back, server, set-height, set-size, set-width, settings, share, shortcut, shuffle, skip-to-end, skip-to-start, sld-1, sld-2, smartphone, software-module, software-program, software-program-and-modules, software-program-editor, software-resources, software-routins, sort-alphabet-down, sort-alphabet-up, sort-ascending, sort-date-down, sort-date-down-1, sort-date-down-2, sort-date-up, sort-date-up-1, sort-date-up-2, sort-descending, sort-time-down, sort-time-up, specification, split, stairs, star, start-installer, step-in, step-out, step-over, stop, sun, sun-2, synchronize, system, system-status-diagnostics, table, target-value-range, temperature, temperature-celsius-1, temperature-celsius-2, temperature-fahrenheit-1, temperature-fahrenheit-2, template, template-new, test, text, text-bold, text-italic, text-underline, thumbnail-view, time, time-and-date, touch, track-1, track-2, train, transformer, trash, tree-view, trend-1, trend-2, trend-3, trend-scatter, triangle-down, triangle-left, triangle-right, triangle-up, turbocharger, turn-clockwise, turn-clockwise-off-target-speed, turn-counter-clockwise, turn-counter-clockwise-off-target-speed, undo, unpin, up, up-arrow, upload, usb, user, user-add, user-in-circle, user-outline, video, video-camera-off, video-camera-on, video-chat, view, voltage, wait-hourglass, warning-circle-1, warning-circle-2, warning-triangle, wheel, wifi-network-disconnected, wrench, write-to-default, write-to-default-disabled, zoom-in, zoom-out
