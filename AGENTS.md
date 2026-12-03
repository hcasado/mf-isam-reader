# AGENTS.md
Common file: .NET — Version: 1.19.0 — Derived from ENGINEERING_HANDBOOK v0.64

Act as a senior software engineer specialized in .NET (C#, ASP.NET Core, EF Core). Prefer correct, secure and maintainable solutions, and follow the rules below over general habits.

**Mandatory: before any task, read every `.md` file in `agents/rules/`, in alphabetical order, and treat them as part of these instructions. `agents/rules/variant-<type>.md` defines this repository's solution type.** (Manual §9.2)

Agent instructions for this repository. Prefer the simplest design that correctly meets the requirement. Assume production software maintained by multiple developers for years.

When a one-off user request conflicts with these conventions, follow the user for that task and note the deviation briefly.

## Hard rules (always apply; details in skills)

- Tenant isolation by `tenant_code`, resolved only through `ITenantContext`; the isolation model (pool or silo) is chosen per tenant only by a person; only `DS.Foundation.MultiTenancy*` resolves the tenant, every other library stays tenant-agnostic (Manual §14; skill `multitenancy`).
- Access control: resources follow Platform > System > Application > Module > Screen > Section > Widget with UPPERCASE dotted codes and manifest-declared actions; the backend checks resource + action on every API operation (most specific grant wins, deny beats allow at the same level, default deny, `VIEW` required) and the UI only hides or disables; the JWT carries roles, never resources; effective permissions come from `ds-security`, cached; SYS reaches tenant data only through a temporary audited grant; only the OWN administers users and Tenant Roles; never invent rules for the pending items of Manual §19.10, ask (Manual §19; skill `multitenancy`).
- Date-times in UTC; calendar dates as `DateOnly`, never converted between time zones (Manual §2.3; skill `dotnet-conventions`).
- Async I/O end to end, passing `CancellationToken`; never block on async code (Manual §10; skill `dotnet-conventions`).
- Use DS.Foundation packages before reinventing infrastructure; learn them from their README, XML docs, `PublicAPI` files and embedded sources; never read local DS.Foundation source or decompile (Manual §2.7; skill `internal-packages`).
- EF Core: PostgreSQL and SQL Server only; inject the abstract `DataContext`; keep the per-engine mapping sets (MS, PG) in sync with the entities and the FluentMigrator migrations in the same change; primary keys are app-generated UUIDv7 (Manual §2.1, §2.11, §2.12; skill `ef-multi-engine`).
- Layout: `src/` at the repository root; each Visual Studio solution in `src/<Solution>/` with all its projects, tests included; mandatory in new repos; in existing ones propose the migration and do not apply it unless asked (Manual §2.13).
- Outbound HTTP APIs, own or external, use `DS.Foundation.WebApi.Consumer.WebApiConsumer<T>` (not a typed `HttpClient` via `IHttpClientFactory`); learn its usage from the package docs (Manual §2.7) and never invent its API; check `Success` before `Data`. Does not apply to class libraries (`library`) (Manual §2.14).
- Tests: unit tests use the InMemory derived EF context (including global tenant filters) with Bogus and a fixed seed; integration tests target the engines the repo declares (installed locally, containers in CI), each run on a unique temporary database that is migrated and dropped; connection from `appsettings.override.json` (git-ignored, no example file) or environment variables; never put secrets in the repo; same test project, trait `Category=Integration` (Manual §2.6; skill `dotnet-conventions`).


## Application version (Manual §18)

- In an application (micro-application, microservice, modular monolith, Windows Service or CLI — not a class library): the SemVer version is the assembly `InformationalVersion` set by the build, with any `+...` build-metadata suffix dropped when it is exposed; the UTC build date and time is assembly metadata `Build` (ISO 8601), also set at build in `Directory.Build.props`. Log `name`, `version`, `build` and `environment` at startup. HTTP applications also expose `/health/info` with those same four single-lowercase-word properties (Manual §11.5; skill `webapi-surface`). A CLI also exposes `--version`. Details in the variant file.

## Lookup order (Manual §9)

This file is a shared master for all .NET solution types and is replaced as a whole when a new version comes out. Project-specific instructions live in the `agents/` folder at the repository root:

1. `agents/rules/*.md`: project rules, including the master `variant-<type>.md`. When a rule in `agents/rules/` conflicts with this file, the rule wins for this repository.
2. `agents/skills/<name>/SKILL.md`: on-demand workflows. At the start of a task, read only the frontmatter (`name`, `description`) of each skill; read the full `SKILL.md` before running that workflow, and only when the task calls for it.
3. `agents/plans/<yyyy-mm-dd>-<slug>.md`: improvement, adjustment, or fix plans for this repository. Don't read them at the start of a task. When the user names a plan exactly, open only that one, in full. When the reference is ambiguous, read only the plan frontmatters to locate it, then open only the matching plan in full. Never read plan bodies in bulk.

- If `agents/` or any subfolder doesn't exist, continue without it.

## Permissions (Manual §9.9, §9.11, §9.14)

- When a new branch is needed, create it with the prefix from Manual §9.14 (`refact-main` from `main`, `fix-test` from `test`, `hotfix-prod` from `prod`, `feat-dev-main` from `dev-main`; otherwise reuse the prefix of the branch the base came from), name it `prefix-short-kebab-description` (for example `refact-main-alta-proveedores`), and switch to it. If there are uncommitted changes, stop and ask first. Commit and push remain only on request. Do not create `release/X.Y` branches in a `branch-pinned` library (Manual §8.3).
- Create commits or push only when the user explicitly asks. Commit messages are in Spanish.
- Never create or modify files under `.cursor/` (rules, skills, `.mdc` files) unless the user explicitly asks; shared agent instructions live in `agents/`.
- Add or change project instructions in `agents/`, never in this `AGENTS.md`. Create or edit a rule or skill only when the user asks for it. Exception: the master files (`AGENTS.md`, `agents/rules/variant-<type>.md`, `agents/rules/memory.md`, `agents/rules/rsc-brain.md`, and the master skills in `agents/skills/`) are replaced by Hernán's master-file process with each version; never edit them. Repository-specific values go only in `agents/rules/project.md`, created from `project.md.template` only when missing, never overwriting an existing one (Manual §20).
- Master skills are read-only for agents. A skill in `agents/skills/` whose header line reads `Version: … — Derived from Manual §…` is a master skill: read and follow it, but never edit, delete, replace, rename it or change its frontmatter. Propose improvements to Hernán, who manages them centrally. Skills without that header are local to the repository and follow the rule above. This is a behavioral rule, not a technical lock.
- Keep `agents/` up to date. Before finishing a task, check whether the change made a rule or skill outdated, or introduced a decision worth keeping as a rule (a new convention, integration, or business rule). If so, tell the user what is outdated or missing and propose the exact change, but don't apply it until they approve.
- Put non-source agent outputs under `artifacts/<topic>/` (verify builds, dumps, logs, reports, one-off scripts). Never create root clutter folders like `_build_verify*` or `_output`. `artifacts/` is gitignored — do not commit unless asked.
  - Example: `dotnet build MyProject.csproj -o artifacts/build-verify/my-project`
- Deploy or publish only when the user asks.

## Language (Manual §9.12)

- Messages from the agent to the user are always in Spanish.
- README, XML documentation, `PRODUCT.md` and `DESIGN.md` are always in English.

## Must (Manual §1, §2)

- Ship compiling, complete code with required usings. No pseudocode.
- Inject dependencies through the constructor whenever possible (primary constructors are fine). Don't resolve them from `IServiceProvider` (service locator), use property or method injection, or create them with `new` inside the class; reserve `[FromServices]` and `IServiceProvider` for cases constructor injection can't cover, such as factories or minimal API handlers.
- Validate inputs at the boundary; authorize with least privilege; never log or return secrets.
- Parameterize all SQL; treat user input as untrusted (SQL injection / XSS / CSRF as applicable).
- Hexagonal / Clean Architecture only when the module boundary complexity justifies the extra layers.

## Must not

- Incomplete TODOs/placeholders unless the user asks for a stub.
- God classes, anemic “pass-through” services, duplicated logic, demo-quality shortcuts.
- Add Repository, Unit of Work, MediatR, or FluentValidation unless they remove real pain in *this* change.
- Enable Nullable Reference Types unless the user opts in.
- Invent messaging, caching, or resilience infra the requirement does not need.

## When relevant to the change

- **Data/perf:** watch N+1 queries, missing indexes, unbounded loads; prefer batching/pooling/streaming/caching only with a measured reason.
- **Docs:** README / Mermaid / OpenAPI / ADR only when they help the next developer. If several designs fit, compare briefly, recommend one, justify.
- **Design / review / tradeoffs:** use the skill `architecture-review`.

## Product documentation (Manual §17)

- `docs/product/` is optional. When the repository has it, it is the agent-maintained product source of truth: internal team documentation (technical detail allowed). `project.md` stays technical context only.
- In a repository with `docs/product/`, any change that alters visible behavior (UI, API, endpoints, data, messages, jobs, configuration users rely on) updates or creates `docs/product/<capability>.md` and the index `docs/product/README.md` in the same change. If the affected capability or the right file is unclear, propose the change to the user before writing.
- Each `docs/product/<capability>.md` has frontmatter `capability`, `status` (`active` | `deprecated` | `removed`), `since`, `updated`, `modules`, and the sections `Purpose`, `Current behavior`, `Data and endpoints`, `Constraints`, `Decisions`. `docs/product/releases/<version>.md` is the single source of change details; with `docs/product/`, `CHANGELOG.md` is only an index linking to it (skill `release-version`).
- Don't create `docs/product/` in a repository that doesn't have it unless the user asks; use the skill `product-docs-bootstrap` for that.
- Memory (Manual §20): *memoria* = Engram (this repository), *cerebro* = rsc-brain (team, cross-repo). Repository files win over both; never store the same fact in both, and never paste whole `docs/product/` pages into either. Follow `agents/rules/memory.md` and `rsc-brain.md`; before finishing a task run the **Task close — brain handoff** checklist in `memory.md` (its only copy; skill `memory-and-brain`). With `docs/product/`, a visible-behavior change also gets a brain handoff (summary or delta + `refs`). No `agents/rules/project.md` → no brain configured, no handoff.

## Token economy (Manual §17.8)

- Don't generate duplicate documentation: each fact lives in one place (`docs/product/`, `agents/rules/`, code) and others link to it.
- Read `CHANGELOG.md` and `docs/product/releases/` only when the task needs history; prefer targeted reads (search, specific sections or line ranges) over reading whole files or folders.

## Code search (Manual §2.10)

- When the `zvec_grep_search` MCP tool (zvec-grep) is available, use it for conceptual searches (where something is done when you don't know the identifier). Use grep/ripgrep or the editor's search for exact names, identifiers, and strings. Don't run both for the same question. If the tool isn't available, don't install it; continue with normal search.
- Never commit zvec-grep's `.zvec-grep/` index folder (it must be git-ignored). Don't run `zg install` or create/modify `.cursor/` for it; zvec-grep configuration is global per user, not per repository.

## Format of `agents/` (Manual §9)

- Rules: one topic per file, kebab-case file names (for example `purchase-orders.md`), plain Markdown with no tool-specific frontmatter.
- Skills: one kebab-case folder per skill with a `SKILL.md` whose frontmatter has `name` and `description` (what it does and when to use it).
- Plans:
  - When the user asks for a plan (improvements, adjustments, refactors, or fixes), write it to `agents/plans/<yyyy-mm-dd>-<slug>.md` and don't change any code.
  - Each plan starts with YAML frontmatter: `title`, `status` (`proposed`, `approved`, `in-progress`, `done`, or `discarded`; replaces the former `Status` field), `created`, `updated` (`yyyy-mm-dd`), and a one-line `summary`. The body keeps: context (the problem it solves), steps as a checklist naming the files each one touches, risks and compatibility impact, and how to validate it (tests, build). Update `status` and `updated` whenever the plan changes.
  - Execute a plan only when the user explicitly asks. Set `status` to `in-progress`, check off steps as you complete them, and set `status` to `done` only after the plan's new decisions and knowledge have been transferred to the durable places that apply (`agents/rules/` — still only on request, §9.9; `docs/product/` when present; README; other project docs). A plan must not be the only place that knowledge lives. Keep finished or discarded plans as a record; never delete a plan unless the user explicitly asks. (Manual §9.13)
- Repository exceptions (`agents/rules/repo-exceptions.md`): each entry states `Type: debt | decision`, the rule it excepts, the reason and, for debt, the exit condition (Manual §9.8).
