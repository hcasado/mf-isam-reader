# LegacyIsam

Read-only export of Micro Focus COBOL `.fac` data files and dictionary `.dat` files into SQL Server.

## Solution layout

- `src/LegacyIsam.Core` — physical format, dictionary, field decoding (CP850)
- `src/LegacyIsam.SqlServer` — DDL generation and `SqlBulkCopy`
- `src/LegacyIsam.Cli` — `legacy-isam` console (`diccionario`, `inspeccionar`, `ddl`, `exportar`, `csv`)
- `tests/LegacyIsam.Tests` — xUnit tests and `Samples/` fixtures

## Quick start

```bash
dotnet build LegacyIsam.slnx
dotnet test tests/LegacyIsam.Tests
dotnet run --project src/LegacyIsam.Cli -- diccionario
```

Configure `src/LegacyIsam.Cli/appsettings.json` (`Origen.Carpeta`, `Destino.ConnectionString`, filters).

## Rules

- Source files are opened read-only (`FileShare.ReadWrite`); optional copy via `CopiarATemp`.
- Index files (`.idx`) are ignored; data is read sequentially from `.fac`.

See `agents/rules/project.md` for repository context.