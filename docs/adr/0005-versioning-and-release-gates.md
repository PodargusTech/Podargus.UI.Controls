# Versioning, compatibility, and release gates

- Status: Accepted
- Date: 2026-12-26

## Context

Refactoring a UI library can silently break source and binary consumers. The
repository also needs truthful release metadata and reproducible builds.

## Decision

- Follow SemVer for the flagship package: additive compatible changes in minor
  releases, deprecation and behavior fixes in patch/minor as appropriate, and
  removals only in a major release.
- Every milestone keeps all four target frameworks building with warnings as
  errors, tests passing, formatting clean, and the public API snapshot
  intentionally updated.
- Breaking assembly or API changes require an ADR, migration notes, and a
  binary compatibility check against a previously compiled consumer.
- Release metadata, README, and documentation must list only shipped controls
  and real APIs.

## Consequences

CI is the source of truth for quality gates. Pull requests that change public
API must include the updated snapshot and rationale.
