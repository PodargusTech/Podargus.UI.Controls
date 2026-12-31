# Podargus.UI.WinForms.Data

Data-focused controls for [Podargus UI WinForms](https://www.nuget.org/packages/Podargus.UI.WinForms/)
applications. Token-themed, keyboard-accessible, zero runtime dependencies beyond
`Podargus.UI.WinForms.Core`.

## Controls

- **`ModernDataGridView`** — 1M+ row virtualization, pagination, in-cell sparklines
  and data bars, column summaries, row details, and PDF/CSV export. Standardized
  `EventHandler<TEventArgs>` events with `[Obsolete]` shims for the legacy
  `Func`-based events (`RetrieveVirtualItem`, `GetRowDetailsHeight`,
  `DrawRowDetails`).

## Installation

```bash
dotnet add package Podargus.UI.WinForms.Data
```

Most applications should install the flagship `Podargus.UI.WinForms` meta-package
instead, which references this library behind a compatibility facade.

## Targets

`net472`, `net48`, `net6.0-windows`, `net8.0-windows`.

## Links

- [Suite README & quick start](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/src/Podargus.UI.WinForms/README.md)
- [Migration guide](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/docs/migration.md)
- [CHANGELOG](https://github.com/PodargusTech/Podargus.UI.Controls/blob/master/CHANGELOG.md)

## License

MIT
