# EvMa.EAV

**Extend your entities, not your schema.**

EvMa.EAV is an open-source, metadata-driven extension framework for Entity Framework Core that enables runtime-defined, strongly typed entity attributes while preserving the native EF Core development experience.

## Project Status

![Status](https://img.shields.io/badge/status-in%20development-orange)
![.NET](https://img.shields.io/badge/.NET-11.0-512BD4)
![License](https://img.shields.io/badge/license-MIT-green)

The project is currently under initial development. The public API is subject to change until version 1.0.0.

## Planned Features

- Runtime-defined, strongly typed entity attributes.
- Dynamic attribute access, indexers, and strongly typed methods.
- Runtime-configurable attribute sets.
- Built-in and custom attribute types.
- Default values and nullable attributes.
- Extensible attribute validation.
- Entity relationships and referential integrity.
- Native EF Core change tracking and persistence.
- Server-side LINQ query translation.
- Provider-independent architecture.

## Technology Stack

- .NET 11
- C# 15
- Entity Framework Core 11
- xUnit v3
- Testcontainers

## Planned Database Support

- PostgreSQL
- Microsoft SQL Server
- SQLite

## Design Principles

- Preserve native Entity Framework Core semantics.
- Extend existing CLR entities rather than replace them.
- Prefer strong typing over unstructured data.
- Support runtime metadata changes without database schema migrations for registered attribute types.
- Keep the public API simple and consistent.
- Avoid unnecessary abstractions and dependencies.

## Distribution

EvMa.EAV will be distributed as a NuGet package.

## License

EvMa.EAV is licensed under the [MIT License](LICENSE).