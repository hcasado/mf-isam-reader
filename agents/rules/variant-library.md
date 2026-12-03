# Variant: library
Solution type: .NET class library (NuGet package) — Version: 1.4.1 — Manual §3.6, §8

Master file: published per variant in `AGENTICS\v3\dist\<technology>\<type>\` (`dotnet` or `node`) and copied into repositories manually by the team; agents do not change it unless the user asks (Manual §9.3).

## Variant hard rules

- Stay tenant-agnostic: receive the tenant through a parameter or an abstraction supplied by the caller. Never read claims or resolve the tenant yourself (Manual §14.3). Only exception: the `DS.Foundation.MultiTenancy*` packages, which resolve the tenant (`ITenantContext` from the JWT claim `ClaimTypes.GroupSid`) and provide the cached `ds-security` catalog client, connection / `DbContext` by model (pool or silo), the global `tenant_code` filter, migrations over every database of the service, per-tenant Redis key and file prefixes, and write blocking while the tenant is `maintenance` or `migrating` (Manual §14.5, §14.6).
- Database code supports PostgreSQL and SQL Server only (no MySQL or MariaDB); primary keys are UUIDv7, with an own generator where `Guid.CreateVersion7()` is not available (`netstandard2.0`) (Manual §2.1, §2.12).

This repository is an internal .NET class library published as a NuGet package (for example the `DS.Foundation.*` packages) and consumed by our micro-applications, microservices, and modular monoliths. It has no UI, no database of its own, and is not deployed; Impeccable does not apply here.

## Library boundaries

A library runs inside someone else's host, so it leaves hosting decisions to the app:

- Logging: depend on `Microsoft.Extensions.Logging.Abstractions` and log through `ILogger<T>`. Never reference Serilog or configure logging providers.
- Configuration: never read `IConfiguration` or environment variables directly. Expose an Options class and a registration extension (`services.AddXxx(options => ...)`) and let the host app bind it.
- Authentication, caching, messaging, hosting, and deployment belong to the host app, not to the library.
- Dates: take the current time from an injected `TimeProvider`. Never assume a user's time zone; receive it as a parameter or through an abstraction the host app implements.
- Reference ASP.NET Core (controllers, middleware, `Microsoft.AspNetCore.*` packages) only when integrating with ASP.NET Core is the library's purpose, and keep that integration in a separate package (for example `DS.Foundation.<Area>.AspNetCore`) so the core package stays host-agnostic.

## Public API

- Keep the public surface small: types are `internal` by default and become `public` only when consumers need them.
- Track the public API with `Microsoft.CodeAnalysis.PublicApiAnalyzers` (`PublicAPI.Shipped.txt` / `PublicAPI.Unshipped.txt`), so every API change is visible in review.
- Don't expose third-party types in public signatures unless the library exists to integrate with them.

## Versioning (Manual §8)

Each repository declares its versioning variant in `agents/rules/release-and-versioning.md` (`Versioning: semver | branch-pinned`); without it, `semver` applies. Never bump the major version or open a release line on your own. Full rules: skill `library-versioning`.

## Documentation

Consumers' agents learn the package only from its README, XML docs, `PublicAPI.Shipped.txt` and the sources embedded in its `.pdb`; they never read local source or decompile (Manual §2.7), so this documentation must be enough to use the library.

- XML docs on every public type and member (`GenerateDocumentationFile`, with `CS1591` as an error), including parameters, exceptions, and a short example where usage is not obvious.
- A `README.md` packed into the package (`PackageReadmeFile`) covering installation, registration, configuration options, and common usage.
- When a consumer reports something missing from the docs, fix it here in the next release.

## Dependencies and packaging

- Keep dependencies minimal; prefer `*.Abstractions` packages, and never depend on application-specific packages.
- Package ids follow the existing naming pattern (for example `DS.Foundation.<Area>`).
- Embed sources and debug info in the package (`EmbedAllSources=true`, `DebugType=embedded`, SourceLink) and pack the `PublicAPI.*.txt` files (Manual §2.7).
- Pack to `artifacts/<topic>/` for local verification. Never publish to a package feed unless the user asks.

## Testing

- Unit-test every public behavior through the public API only.
- Add a test that fails when the public API changes unexpectedly (the analyzers cover this when `PublicAPI.*.txt` files are maintained).

## Stack defaults (Manual §2)

- Modern .NET + C#.
- Use native DI (`Microsoft.Extensions.DependencyInjection.Abstractions`), async I/O (see below), and the Options pattern for settings.
- **CHANGELOG.md:** depends on the declared versioning variant. `semver`: update it only when the user explicitly asks to release a new version, following the `release-version` skill (`agents/skills/release-version/`), never as part of a regular code change. `branch-pinned`: every change adds an entry to the CHANGELOG of each touched package.

## Skills for this variant (Manual §9.4)

- `dotnet-conventions`, `internal-packages`, `library-versioning`, `architecture-review`, `release-version`, `product-docs-bootstrap`, `product-manual`, `memory-and-brain`
