# Project: mf-isam-reader

## Parameters (Manual §20)

- Docs folders present: `docs/product/` no; `docs/technical/` no; `docs/decisiones/` no
- Deviations from master rules: `agents/rules/repo-exceptions.md`

## Technical context

Solución **LegacyIsam** (.NET 10): lectura **solo lectura** de archivos `.fac` / diccionarios `.dat` (Micro Focus COBOL, org indexada u org secuencial fijo+CRLF) y exportación a **SQL Server** vía DDL generado + `SqlBulkCopy`.

| Proyecto | Rol |
|----------|-----|
| `src/LegacyIsam.Core` | Formato físico, diccionario `zdtabla`/`zdtablacampo`, decodificación CP850, variantes |
| `src/LegacyIsam.SqlServer` | DDL, `SqlBulkCopy`, `IDataReader` de filas decodificadas |
| `src/LegacyIsam.Cli` | Consola `legacy-isam` (System.CommandLine, Serilog, `appsettings.json`) |
| `tests/LegacyIsam.Tests` | xUnit + FluentAssertions; muestras en `tests/LegacyIsam.Tests/Samples/` |

**Fuente de datos de prueba:** `C:\Users\GSAM\Desktop\GST\INDICADORES\BasePruebas\BasePruebas` (copia local de subset en Samples).

**Build:** `dotnet build LegacyIsam.slnx` · **Tests:** `dotnet test tests/LegacyIsam.Tests`  
**CLI:** `dotnet run --project src/LegacyIsam.Cli -- diccionario`

Sin multitenancy, sin seguridad por roles, sin EF Core/FluentMigrator, sin HTTP saliente (ver `repo-exceptions.md`).