# Assembly split and compatibility facade

- Status: Accepted
- Date: 2026-12-26

## Context

The flagship package is a single assembly containing every control, while
legacy standalone projects duplicate older implementations. Splitting binaries
before behavior is stable would multiply migration risk.

## Decision

- Build the shared foundation in-place as the `Core` namespace/folder first.
- After controls are migrated and architecture tests enforce dependency
  direction, split into `Podargus.UI.WinForms.Core`,
  `Podargus.UI.WinForms.Controls`, `Podargus.UI.WinForms.Data`,
  `Podargus.UI.WinForms.Media`, and later `Podargus.UI.WinForms.Charts`.
- Keep `Podargus.UI.WinForms` as the compatibility facade/meta package and use
  type forwarders so existing compiled consumers continue to resolve types.
- Modules depend only on `Core`; the facade references the modules.
- All runtime projects retain the same four target frameworks and zero runtime
  dependencies.
- Assembly splitting must not be combined with visual or behavioral changes.

## Consequences

Internal `InternalsVisibleTo` and binary compatibility tests are required at
the split milestone. A published type can move assemblies without a source
breaking change if type forwarders are complete.
