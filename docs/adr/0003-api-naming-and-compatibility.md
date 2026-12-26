# API naming, vocabulary, and compatibility

- Status: Accepted
- Date: 2026-12-26

## Context

The current API overloads `Style` to mean both visual presets and geometry and
contains typos and inconsistent event forms. Renaming everything at once would
break existing consumers.

## Decision

- Use `ThemeMode` for light/dark, `DesignStyle` for visual presets, `Shape` for
  geometry, `Variant` for emphasis, and `Layout`/`Mode` for structural modes.
- Do not use `Style` for a visual preset in new APIs.
- Keep existing `Modern*` type names through v1.x.
- Fix typos by adding a correctly named member and marking the old member
  `[Obsolete]` with a replacement message.
- Standard events use `EventHandler` or `EventHandler<TEventArgs>` with a
  proper `EventArgs` type and an `On...` raiser.
- Collections exposed by controls are read-only or observable; mutable
  internals are not returned as `List<T>`.
- XML-document all public members added or changed during the migration.
- Expected validation failures use validation state/results, not exceptions.

## Consequences

v1.x remains source compatible while consumers can migrate early. Removal of
deprecated members is deferred to v2.
