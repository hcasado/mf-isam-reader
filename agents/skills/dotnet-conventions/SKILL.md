---
name: dotnet-conventions
description: .NET coding conventions - async I/O and progressive migration, dates and time zones, FluentMigrator migration numbering and engine-agnostic migrations, test platform (MTP), unit tests (InMemory, Bogus) and integration tests (local engines / CI containers). Read before writing or changing .NET code that does I/O, handles dates, creates database migrations, or touches tests.
---

# dotnet-conventions
Version: 1.4.0 — Derived from Manual §2.3, §2.6, §2.8, §2.11, §2.12, §10

## Async and progressive migration

- Apps: New code is async end to end for I/O (controllers, services, repositories, HTTP, database), passing `CancellationToken` through.
- Libraries: New code is async end to end for I/O (HTTP, database, files, network), passing `CancellationToken` through.
- Apps: Migrate existing sync code when you touch it, bottom-up: data access and I/O first, then services, then controllers and entry points. During the transition, sync and async versions may coexist (`Get` / `GetAsync`).
- Libraries: Migrate existing sync code when you touch it, bottom-up: I/O first, then the public API. During the transition, sync and async versions may coexist (`Get` / `GetAsync`).
- Apps: Once the async version exists, mark the sync one `[Obsolete("Use GetAsync")]`; remove it when nothing uses it.
- Libraries: Once the async version exists, mark the sync one `[Obsolete("Use GetAsync")]`; removing a public member is a breaking change, so follow the library versioning rules.
- Never block on async code (`.Result`, `.Wait()`, `GetAwaiter().GetResult()`). If a sync method needs async work, migrate that method.
- Don't fake async by wrapping sync code in `Task.Run`; keep it sync until a real async API exists.
- CPU-only code (calculations, mapping) stays sync.
- Libraries: Expose async APIs for I/O; add sync duplicates only when consumers need them.

## Dates and time zones

Users work in time zones around the world. Store one standard and convert only for display.

- Store date-times in UTC: `DateTimeOffset` (or `DateTime` with `DateTimeKind.Utc`) in code, `timestamptz` in PostgreSQL (`datetimeoffset` / UTC `datetime2` in SQL Server).
- Store calendar dates that have no time of day (invoice date, delivery date, expiration date) as `DateOnly` / `date`. Never convert them between time zones.
- Get the current time from an injected `TimeProvider`, never `DateTime.Now`; this keeps code testable and avoids server-local time.
- APIs exchange date-times as ISO 8601 in UTC (with the `Z` suffix) and calendar dates as `yyyy-MM-dd`.
- Apps: Display date-times in the user's time zone and convert user input from that time zone to UTC before storing it. For now every user uses `America/Argentina/Buenos_Aires`: read it from configuration (`TimeZone:Default`), resolve it with `TimeZoneInfo.FindSystemTimeZoneById`, and get it through a single injectable service (for example `IUserTimeZoneProvider`). Never hardcode the id or call `FindSystemTimeZoneById` in scattered places, so per-user time zones can be added later by changing only that service.
- Compute day-based filters and reports ("today's orders", "sales this month") with day boundaries in the user's time zone, not in UTC or the server's zone.

## Database migrations (FluentMigrator)

- When you create a FluentMigrator migration, its version number is its creation date and time in UTC (not local time, consistent with the UTC rule), formatted `YYYYMMDD_HHmm` as a C# `long` literal with a digit separator: `[Migration(20261029_1142)]` (Manual §2.8).
- Migrations are database-engine agnostic: the same migration must run unchanged on PostgreSQL and SQL Server (the only supported engines). The engine is chosen by configuration or the runner, never by the migration (Manual §2.8).
- Use only the fluent API (`Create.Table`, `Alter.Column`, `Create.Index`, `Create.ForeignKey`…) with portable types (`AsString(n)`, `AsInt32` / `AsInt64`, `AsDecimal(p, s)`, `AsDateTime`, `AsBoolean`, `AsGuid`…).
- Never use `Execute.Sql`, `Execute.Script`, `IfDatabase(...)`, `AsCustom(...)`, or engine-specific functions, defaults, or types. Only exception: the SQL Server NONCLUSTERED primary key (`.PrimaryKey().NonClustered()`).
- Primary keys are app-generated UUIDv7 declared with `AsGuid` (Manual §2.12; skill `ef-multi-engine`).
- Identifiers (tables, columns, indexes, constraints) have at most 63 characters and never use a word reserved in either engine.
- Integration tests run the migrations against the engines the repository declares, on installed engines locally and containers in CI (Manual §2.6).
- This applies to every repository. A repository may exclude it only through an entry in `agents/rules/repo-exceptions.md` (Manual §9.8); never add that entry yourself.

## Test platform

- Run tests on Microsoft.Testing.Platform (MTP), not VSTest. Enable it through the test framework (`<UseMicrosoftTestingPlatformRunner>true</UseMicrosoftTestingPlatformRunner>` for xUnit v3, `<EnableMSTestRunner>true</EnableMSTestRunner>` for MSTest, `<EnableNUnitRunner>true</EnableNUnitRunner>` for NUnit) with `<OutputType>Exe</OutputType>`, and set `"test": { "runner": "Microsoft.Testing.Platform" }` in `global.json` so `dotnet test` uses it.
- Keep the framework the repo already uses; for new test projects follow the repo's existing choice. Move existing VSTest projects to MTP when you touch them.
- Coverage: `Microsoft.Testing.Extensions.CodeCoverage` (`--coverage --coverage-output-format cobertura`). Don't add `coverlet.collector` or `Microsoft.NET.Test.Sdk`-only setups; remove them when migrating a project.
- Tests must run the same from Visual Studio Test Explorer, `dotnet test`, and CI.
- Unit tests use the InMemory derived EF context (Manual §2.11) and may cover everything that goes through the DataContext, including the global tenant query filters. Test data is synthetic, generated with Bogus and a fixed seed so runs are reproducible.
- Integration tests run against the engines the repository declares: locally against engines installed on the developer machine, in CI against containers. Each run creates a temporary database with a unique name, applies the FluentMigrator migrations and drops it at the end.
- The connection comes from `appsettings.override.json` or environment variables. Add `appsettings.override.json` to `.gitignore`; do not add an example file; never put secrets in the repository.
- Unit and integration tests live in the same test project. Mark integration tests with `[Trait("Category", "Integration")]`. Run only those with `dotnet test --filter Category=Integration`, or `--filter-trait Category=Integration` on the MTP executable.
