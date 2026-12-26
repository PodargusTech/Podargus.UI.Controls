# Atomic UI state and theme resolution

- Status: Accepted
- Date: 2026-12-26

## Context

Controls currently own private color tables, duplicate `ThemeMode` enums, and
occasionally mutate other controls' state during paint or layout. This makes
themes inconsistent and hard to test.

## Decision

- A control's visual state (`Normal`, `Hovered`, `Pressed`, `Focused`,
  `Disabled`, `Checked`, `Open`) is owned by one state tracker and drives a
  single invalidate path.
- Rendering resolves colors from semantic design tokens, never from hard-coded
  RGB tables inside a control.
- Theme precedence is: explicit local override, ambient host/form setting,
  `ThemeManager.Instance` global setting, then operating-system preference when
  enabled.
- A local `Theme` property opts a control out of the global theme. Controls
  without an explicit local value follow the global theme.
- `ThemeManager` raises change notifications on the UI thread and uses weak or
  explicit registration so disposed controls are not retained.

## Consequences

Controls become thinner renderers over shared tokens. Existing per-control
style enums can remain as obsolete adapters until the next major version.
