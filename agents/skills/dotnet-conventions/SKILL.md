---
name: dotnet-conventions
description: .NET coding conventions - async I/O and progressive migration, dates and time zones, test platform (MTP), unit tests (Bogus) and integration tests (temporary database). Read before writing or changing .NET code that does I/O, handles dates, or touches tests.
---

# dotnet-conventions
Version: 1.0.0 — Derived from Manual §2.3, §2.6, §10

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

## Test platform

- Run tests on Microsoft.Testing.Platform (MTP), not VSTest. Enable it through the test framework (`<UseMicrosoftTestingPlatformRunner>true</UseMicrosoftTestingPlatformRunner>` for xUnit v3, `<EnableMSTestRunner>true</EnableMSTestRunner>` for MSTest, `<EnableNUnitRunner>true</EnableNUnitRunner>` for NUnit) with `<OutputType>Exe</OutputType>`, and set `"test": { "runner": "Microsoft.Testing.Platform" }` in `global.json` so `dotnet test` uses it.
- Keep the framework the repo already uses; for new test projects follow the repo's existing choice. Move existing VSTest projects to MTP when you touch them.
- Coverage: `Microsoft.Testing.Extensions.CodeCoverage` (`--coverage --coverage-output-format cobertura`). Don't add `coverlet.collector` or `Microsoft.NET.Test.Sdk`-only setups; remove them when migrating a project.
- Tests must run the same from Visual Studio Test Explorer, `dotnet test`, and CI.
- Unit test data is synthetic, generated with Bogus and a fixed seed so runs are reproducible.
- Integration tests: each run creates a temporary database with a unique name and drops it at the end.
- The connection comes from `appsettings.override.json` or environment variables. Add `appsettings.override.json` to `.gitignore`; do not add an example file; never put secrets in the repository.
- Unit and integration tests live in the same test project. Mark integration tests with `[Trait("Category", "Integration")]`. Run only those with `dotnet test --filter Category=Integration`, or `--filter-trait Category=Integration` on the MTP executable.
