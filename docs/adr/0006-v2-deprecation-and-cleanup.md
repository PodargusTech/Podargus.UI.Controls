# v2 deprecation and cleanup plan

- Status: Proposed
- Date: 2026-12-27

## Context

Phase 5 added additive, token-driven controls across the modular assemblies and
introduced `[Obsolete]` compatibility shims wherever a v1 API name had to change
(see ADR 0003). ADR 0003 defers removal of deprecated members to v2, and ADR 0005
restricts removals to major releases behind a binary compatibility gate. This ADR
records exactly what v2 will remove, the migration path, and the gates that must
pass before any removal ships. No member is removed on the v1.x line.

## Deprecated members scheduled for removal in v2

The following `[Obsolete]` shims exist in v1.x and are candidates for removal in
the next major version. Each has a working, non-obsolete replacement today.

### `Podargus.UI.WinForms.Data` — `ModernDataGridView`

| Removed in v2 | Replacement (available in v1.x) |
|---------------|----------------------------------|
| `event Func<int, string[]> RetrieveVirtualItem` | `RetrieveVirtualItemRequested` (`EventHandler<VirtualItemRequestedEventArgs>`) |
| `event Func<int, int> GetRowDetailsHeight` | `RowDetailsHeightRequested` (`EventHandler<RowDetailsHeightRequestedEventArgs>`) |
| `event Action<Graphics, Rectangle, int> DrawRowDetails` | `RowDetailsDrawing` (`EventHandler<RowDetailsDrawingEventArgs>`) |

### `Podargus.UI.WinForms.Controls` — `ModernTrackBar`

| Removed in v2 | Replacement (available in v1.x) |
|---------------|----------------------------------|
| `bool IsRoundOfValue` | `RoundValue` |
| `bool ShowConverSion` | `ShowConversion` |
| `double ConverSionVal` | `ConversionValue` |
| `double ConversionAbsVal` | `ConversionAbsValue` |
| `double ConversionDivFact` | `ConversionDivFactor` |
| `int ConvertKpaToInt(int, int, int)` | `ConvertKpaToInt` (corrected overload) |

## Legacy standalone packages

Per ADR 0004 the ten standalone `Modern*.WinForms` / `AdvancedImageViewer.WinForms`
projects are frozen and non-packable. In v2 they will be deleted from the
repository. Consumers must migrate to `Podargus.UI.WinForms` (or the modular
packages) before that release. The deprecation window runs from the first v2
pre-release until the v2 stable release.

## Migration path for consumers

1. Upgrade to the latest v1.x and resolve every `CS0618`/`CS0612` obsolete warning.
2. Replace each deprecated member with the listed replacement (source-compatible;
   the replacement already exists in v1.x).
3. Recompile against the v2 prerelease. The binary compatibility check below will
   report any remaining references to removed members.
4. Remove references to the legacy standalone packages and switch to
   `Podargus.UI.WinForms`.

## Release gates before any v2 removal ships

- All four TFMs (`net472;net48;net6.0-windows;net8.0-windows`) build with
  `-warnaserror`, tests pass, and `dotnet format --verify-no-changes` is clean.
- The public API snapshot (`PublicApiBaseline.txt`) is updated intentionally and
  the diff is reviewed to confirm only the deprecated members were removed.
- A binary compatibility check runs against a consumer compiled against the last
  v1.x release; every broken reference must map to a documented replacement.
- Migration notes in `docs/migration.md` list each removal with its replacement.
- This ADR is updated from Proposed to Accepted when the removals actually ship.

## Consequences

v1.x stays source and binary compatible. v2 becomes a clean, single-vocabulary
API with no deprecated shims, and the frozen legacy source folders can be deleted.
Consumers get at least one full v1.x deprecation window plus prerelease feedback
before any breaking removal.
