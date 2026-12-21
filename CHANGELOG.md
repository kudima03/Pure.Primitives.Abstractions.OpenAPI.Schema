# Changelog

All notable changes to Pure.Primitives.Abstractions.OpenAPI.Schema are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.1.0.0] — 2026-12-21

### Changed

- **Breaking:** `IDayOfWeek` is now described as a `string` with an `enum` of the
  English day names, `Monday` to `Sunday`, instead of an `integer`. This is what the
  converters of `Pure.Primitives.Abstractions.Serialization.System` read and write;
  a client that followed the previous document and sent a number was rejected.
  Regenerate clients that are generated from the document.

---

## [0.1.0-preview.0.4.1] — 2026-12-12

### Fixed

- `INumber<T>` schemas are now replaced with native numeric types. Previously
  the transformer looked for names such as `INumberInt32`, while ASP.NET Core
  generates `INumberOfint`, so no `INumber<T>` schema was ever matched.

### Changed

- `README.md` now lists the schema name generated for each supported type,
  and documents when `IString` and custom schema names are not covered.

---

## [0.1.0-preview.0.4.0] — 2026-11-11

### Added

- .NET 11 support: the package now targets `net11.0`.

### Changed

- Updated `Microsoft.AspNetCore.OpenApi` to 10.0.15.

---

## [0.1.0-preview.0.3.1] — 2026-10-31

### Changed

- Updated `Microsoft.AspNetCore.OpenApi` to 10.0.14.

---

## [0.1.0-preview.0.3.0] — 2026-10-22

### Changed

- Updated `Microsoft.OpenApi` to 2.13.0 and `Microsoft.AspNetCore.OpenApi` to 10.0.13.
- `README.md` is now included in the NuGet package.
- Assembly and file versions are now stamped from the release tag.

---

## [0.1.0-preview.0.2.2] — 2026-09-10

- Maintenance release: dependency and build updates.

---

## [0.1.0-preview.0.2.1] — 2026-08-21

- Maintenance release: dependency and build updates.

---

## [0.1.0-preview.0.2.0] — 2026-08-13

- Maintenance release: dependency and build updates.

---

## [0.1.0-preview.0.1.2] — 2026-08-06

### Fixed

- Pinned the `Microsoft.OpenApi` dependency to `2.11.0` directly, resolving a
  known vulnerability (GHSA-v5pm-xwqc-g5wc / NU1903) that was otherwise
  pulled in transitively through `Microsoft.AspNetCore.OpenApi`.

---

## [0.1.0-preview.0.1.1] — 2026-06-10

- Maintenance release: dependency and build updates.

---

## [0.1.0-preview.0.1.0] — 2026-05-13

### Added

- **`PrimitivesDocumentTransformer`** — an `IOpenApiDocumentTransformer`
  implementation that rewrites `Pure.Primitives.Abstractions` interface
  schemas (`IString`, `IBool`, `IGuid`, `IChar`, `IDate`, `ITime`,
  `IDateTime`, `IDayOfWeek`, `INumber<T>` for all supported numeric types)
  into their native OpenAPI schema equivalents, so API consumers see plain
  primitive types instead of the library's wrapper interfaces.
