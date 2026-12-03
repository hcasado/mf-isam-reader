---
title: LegacyIsam — cierre de alcance vs especificación
status: in-progress
created: 2026-12-03
updated: 2026-12-04
summary: Plan para completar exportación SQL, CSV, layouts extra, auditoría, streaming y documentación verificada contra BasePruebas.
---

## Contexto

La solución **LegacyIsam** (.NET 10) compila y **20 tests** pasan sobre muestras (`activ`, `ac1h0126`, `ac1d0126`, diccionario). Quedan brechas frente al prompt original: pipeline de exportación “producción” (transacciones, auditoría, validación post-carga), comandos auxiliares, tablas fuera de diccionario, documentación `esquema.md`, y tests de valores de negocio (§5). La fecha binaria tipo 5 con prefijo `0x01` está implementada con heurística observada en AC1H y debe quedar **configurable** y contrastada con más muestras.

## Pasos

### 1. Exportación SQL completa (`exportar`)

- [x] `src/LegacyIsam.Cli/Program.cs` — orquestar carga por archivo con try/catch, continuar con el siguiente archivo si falla.
- [x] `src/LegacyIsam.SqlServer/SqlExportService.cs` — transacción por archivo (`BeginTransaction` / commit / rollback).
- [x] Nuevo `src/LegacyIsam.SqlServer/CargaLogWriter.cs` — insertar filas en `[esquema]._CargaLog` (Leidos, Cargados, Rechazados, Borrados, Sistema, Inicio, Fin, Error).
- [x] Nuevo `src/LegacyIsam.SqlServer/RechazosWriter.cs` — bulk o batch insert a `[esquema]._Rechazos` + opción CSV en `artifacts/rechazos/`.
- [x] `src/LegacyIsam.Core/Export/FacExportEngine.cs` — exponer estadísticas (`FacScanStatistics`) al caller sin materializar todos los `DecodedRecord` cuando no haga falta.
- [x] Post-carga: `SELECT COUNT(*)` por tabla y comparar con conteo leído; log warning si difiere.
- [x] Modo `Destino.Modo`: `Append` vs `Recrear` (hoy DDL sí distingue; carga debe evitar duplicados en Append o documentar comportamiento).

### 2. Streaming y memoria

- [x] Sustituir `.ToList()` en `Program.cs` (`exportar`) por pipeline: `IAsyncEnumerable<DecodedRecord>` o enumerador reutilizable para `SqlBulkCopy`.
- [x] `src/LegacyIsam.SqlServer/DecodedRecordDataReader.cs` — soportar origen streaming (no `IEnumerator` sobre lista ya cargada).
- [ ] Opcional: `BufferedStream` / lectura por bloques en `IndexedFacReader` para `.fac` muy grandes (spec §7).

### 3. Comando `csv`

- [ ] Nuevo `src/LegacyIsam.Cli/CsvExportCommand.cs` — export paralelo al flujo SQL, sin `SqlBulkCopy`.
- [ ] Encoding CP850 o UTF-8 configurable; columnas técnicas `_Archivo`, `_Periodo`, `_Offset`, etc.
- [ ] Salida por tabla/variante bajo `artifacts/csv/` o ruta CLI.

### 4. Comando `inspeccionar` (completo)

- [ ] `src/LegacyIsam.Cli/Program.cs` o handler dedicado — imprimir cabecera MF (`maxlen`, `minlen`, timestamp).
- [ ] Conteo por estado (ya parcial en `FacScanStatistics`).
- [ ] Conteo por variante (usar `VariantSelector` + `RecordDecoder`).
- [ ] Primeros N registros decodificados (opción `--n 10`).

### 5. Tablas y archivos sin diccionario

- [ ] `src/LegacyIsam.Core/Configuration/LegacyIsamSettings.cs` — `Opciones.LayoutsExtraPath`.
- [ ] Nuevo `src/LegacyIsam.Core/Dictionary/LayoutsExtraLoader.cs` — JSON mismo shape que campos diccionario (`layouts-extra.json`).
- [ ] `Opciones.ExportarDesconocidos` — tabla `RawRecords(Archivo, Offset, Longitud, Hex)` o CSV.
- [ ] Reporte al final: `.fac` en carpeta sin entrada en `zdtabla` (spec §3.4 / §9).
- [ ] Caso `afipimpocompracabe_YYYYMM.fac` — layout parcial en JSON de ejemplo bajo `docs/` o `artifacts/`.

### 6. Variantes, períodos y DDL

- [ ] `src/LegacyIsam.Cli/Program.cs` — agrupar filas por `(tabla, variante, período)` antes de bulk (hoy asume un solo variante por archivo).
- [ ] `src/LegacyIsam.SqlServer/DdlGenerator.cs` — índice no agrupado opcional en `_Periodo` (config).
- [ ] `docs/esquema.md` — adjuntar índice de 199 tablas (si el equipo aporta el archivo del prototipo Python).

### 7. Incertidumbres configurables

- [ ] `src/LegacyIsam.Core/Decoding/DecodeOptions.cs` — flags explícitos: tipo 4 signed/unsigned, flags V/F/C, byte 87, algoritmo fecha `0x01` (enum o presets).
- [ ] Log `Information`/`Warning` cuando se usa heurística (estado 5 reducido, selector ambiguo).
- [ ] `appsettings.json` — sección documentada con defaults y comentarios en README.

### 8. Tests de negocio (§5)

- [x] `tests/LegacyIsam.Tests/Ac1hDecodeTests.cs` — Numero `00000078`, `ImporteTotal` 795047.50, fechas/horas, CAICAE.
- [x] `tests/LegacyIsam.Tests/Ac1dChainTests.cs` — cadena Unico/Siguiente, variantes 3/4/5, coherencia 719500 + IVA.
- [x] `tests/LegacyIsam.Tests/ActivDecodeTests.cs` — `CodigoActiv`, `Nombre` CP850.
- [ ] Tests de integración SQL opcionales con trait `Category=Integration` (BD temporal, migración solo DDL del exportador).

### 9. Empaquetado y versión

- [ ] `Directory.Build.props` — `InformationalVersion`, metadata `Build` si se expone CLI `--version` (Manual §18 vía variante CLI).
- [ ] `README.md` — matriz comando/opciones, requisitos SQL, ejemplo `exportar` completo.
- [ ] Quitar `NoWarn CS1591` temporal en Core cuando haya XML mínimo en API pública exportada.

## Riesgos e impacto

| Riesgo | Mitigación |
|--------|------------|
| Fecha MF `0x01` incorrecta en meses ≠ enero | Presets configurables + más golden tests con `ac1h` de varios meses |
| `exportar` con variantes mezcladas en un `.fac` | Agrupar por variante antes de `BulkInsert`; una tabla SQL por variante |
| Append sin PK duplica filas | Documentar; opcional `--truncar-tabla` o clave técnica `_Archivo+_Offset` |
| SqlClient warnings NU1902/NU1903 (Pkcs transitivo) | Actualizar `Microsoft.Data.SqlClient` cuando haya versión parcheada |
| Samples grandes en git | Mantener subset en `tests/.../Samples`; resto ruta local en CI |

## Validación

1. `dotnet build LegacyIsam.slnx` sin errores.
2. `dotnet test tests/LegacyIsam.Tests` — unitarios verdes; integración solo con `appsettings.override.json` o env si se añaden.
3. Manual contra `BasePruebas`:
   - `diccionario` → 199 tablas, AC1H v2 = 255.
   - `inspeccionar ac1h0126.fac` → 128 normales + stats sistema.
   - `ddl` → script crea `legacy.AC1H_v2`, `_CargaLog`, `_Rechazos`.
   - `exportar` → conteos SQL = conteos leídos; spot-check `ImporteTotal` cabecera vs detalle AC1D.
4. Comparación opcional con salida CSV/Python prototipo en `ac1h0126` / `ac1d0126`.

## Orden sugerido de ejecución

1. Streaming + `exportar` con transacción y `_CargaLog` (valor inmediato).
2. Tests §5 (fijan contrato antes de más refactors).
3. `inspeccionar` completo y `csv`.
4. Layouts extra + desconocidos + `esquema.md`.
5. Pulido configuración incertidumbres y README.