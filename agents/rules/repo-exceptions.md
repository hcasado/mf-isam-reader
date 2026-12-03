# Repository exceptions

## Sin multitenancy ni ds-security

- **Type:** decision
- **Rule excepted:** AGENTS.md — aislamiento por `tenant_code` / `ITenantContext`
- **Reason:** Herramienta offline de migración/exportación; no hospeda APIs ni accede a datos por tenant.

## Sin control de acceso por roles/recursos

- **Type:** decision
- **Rule excepted:** AGENTS.md — manifest de recursos y JWT/`ds-security`
- **Reason:** La CLI corre en el entorno del operador; autorización fuera de alcance.

## Sin EF Core ni FluentMigrator

- **Type:** decision
- **Rule excepted:** AGENTS.md / `variant-library.md` — `DataContext`, migraciones duales PG/MS
- **Reason:** No hay persistencia propia; destino es SQL Server vía script DDL + bulk copy.

## Sin WebApiConsumer / HTTP saliente en Core

- **Type:** decision
- **Rule excepted:** AGENTS.md — `WebApiConsumer<T>`
- **Reason:** No hay consumos HTTP; la variante `library` ya exime bibliotecas, y la CLI solo usa archivos y SQL.

## Serilog solo en CLI

- **Type:** decision
- **Rule excepted:** `variant-library.md` — no configurar logging en bibliotecas
- **Reason:** `LegacyIsam.Core` usa `ILogger<T>` abstracto; Serilog se registra solo en `LegacyIsam.Cli` (host).