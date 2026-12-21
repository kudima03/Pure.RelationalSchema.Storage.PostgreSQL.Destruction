# Changelog

All notable changes to `Pure.RelationalSchema.Storage.PostgreSQL.Destruction` are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.1.0-preview.1.0.0] - 2026-12-21

### Changed

- **Breaking:** updated `Pure.RelationalSchema.HashCodes` to 4.0.0, which uses `Pure.HashCodes` 3.0.0. Every `SchemaHash` changes, so the PostgreSQL schema name derived from a model changes as well: storage created by an earlier version of Pure.RelationalSchema.Storage.PostgreSQL.Creation is not found under the new name, and dropping it with this version is a no-op. Persisted hashes must be recomputed; existing databases are renamed by the one-time rename of Pure.RelationalSchema.Storage.PostgreSQL.Migration (kudima03/Pure.RelationalSchema.Storage.PostgreSQL.Migration#31).
- **Breaking:** `PostgreSqlDroppedSchema.Equals` now throws `NotSupportedException`, and so do `GetHashCode` and `ToString`, as in Pure.Primitives. Before, `Equals` returned `true` for the same instance and `false` for `null`, `GetHashCode` threw only through a field, and `ToString` dropped the schema. This also affects `==` and `!=` between two different instances and APIs that call `Equals` internally, such as `List<T>.Contains`.
- Bump `Pure.Primitives.String.Operations` from 1.8.0 to 2.0.0, which brings in `Pure.Primitives` 4.1.0.
- Bump `Pure.RelationalSchema.HashCodes` from 3.4.0 to 4.0.0.

### Fixed

- Calling `ToString` on a `PostgreSqlDroppedSchema`, or inspecting one in the debugger, no longer drops the schema.

## [0.1.0-preview.0.2.0] - 2026-11-11

### Added

- Support for .NET 11 (`net11.0`) alongside net8.0, net9.0 and net10.0.

### Changed

- Update `Pure.Primitives.String.Operations` to 1.8.0 and `Pure.RelationalSchema.HashCodes` to 3.4.0.

## [0.1.0-preview.0.1.0] - 2026-10-26

### Added

- Schema destruction: `PostgreSqlDroppedSchema` wraps an `ISchema` and lazily drops its PostgreSQL storage with `DROP SCHEMA IF EXISTS … CASCADE` on first access of `Name`, `Tables` or `ForeignKeys`, removing the tables, rows, indexes and foreign keys created by `PostgreSqlCreatedSchema`. Dropping storage that does not exist is a no-op, and other schemas are left untouched.
