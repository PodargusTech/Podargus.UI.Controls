# Freeze legacy standalone control packages

- Status: Accepted
- Date: 2026-12-26

## Context

Ten standalone `Modern*.WinForms`/`AdvancedImageViewer.WinForms` projects contain
older duplicated implementations and are outside the solution, yet CI packs
them. They drift from the flagship package and undermine the single-suite
architecture.

## Decision

- Treat the standalone projects as frozen legacy artifacts.
- Remove them from release packing and mark them non-packable.
- All new development happens in the flagship library and, later, its modular
  projects.
- Consumers are directed to `Podargus.UI.WinForms`; legacy packages receive no
  new features and are retired after a deprecation window.

## Consequences

Only the flagship suite is published from this repository. Legacy source
folders remain temporarily for reference and source archaeology.
