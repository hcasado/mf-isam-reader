using LegacyIsam.Core.Configuration;
using LegacyIsam.Core.Dictionary;
using LegacyIsam.Core.Export;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;

namespace LegacyIsam.SqlServer;

public sealed class SqlExportService
{
    private readonly CargaLogWriter _cargaLog = new();
    private readonly RechazosWriter _rechazos = new();
    private readonly DdlGenerator _ddl = new();
    private readonly ILogger<SqlExportService>? _logger;

    public SqlExportService(ILogger<SqlExportService>? logger = null)
    {
        _logger = logger;
    }

    public async Task EnsureSchemaAsync(LegacyIsamSettings settings, IEnumerable<(TableDefinition Table, VariantLayout Variant)> targets, CancellationToken cancellationToken)
    {
        var drop = string.Equals(settings.Destino.Modo, "Recrear", StringComparison.OrdinalIgnoreCase);
        var script = new StringBuilder();
        script.AppendLine(_ddl.GenerateAuditTables(settings.Destino.Esquema));
        foreach (var (table, variant) in targets)
        {
            script.AppendLine(_ddl.GenerateCreateTable(table, variant, settings, drop));
        }

        await ExecuteScriptAsync(settings.Destino.ConnectionString, script.ToString(), cancellationToken).ConfigureAwait(false);
    }

    public string GenerateDdlScript(LegacyIsamSettings settings, IEnumerable<(TableDefinition Table, VariantLayout Variant)> targets)
    {
        var drop = string.Equals(settings.Destino.Modo, "Recrear", StringComparison.OrdinalIgnoreCase);
        var script = new StringBuilder();
        script.AppendLine(_ddl.GenerateAuditTables(settings.Destino.Esquema));
        foreach (var (table, variant) in targets)
        {
            script.AppendLine(_ddl.GenerateCreateTable(table, variant, settings, drop));
        }

        return script.ToString();
    }

    public async Task LoadFacFileAsync(
        LegacyIsamSettings settings,
        TableDefinition table,
        FacExportEngine engine,
        string facPath,
        string archivo,
        string? period,
        DateOnly? periodDate,
        CancellationToken cancellationToken)
    {
        var inicio = DateTime.UtcNow;
        var stats = new Core.Files.FacScanStatistics();
        var rejects = new List<RejectEntry>();
        var metrics = new FacFileLoadMetrics(stats);
        var fileName = Path.GetFileName(facPath);
        var isAppend = string.Equals(settings.Destino.Modo, "Append", StringComparison.OrdinalIgnoreCase);

        if (isAppend)
        {
            _logger?.LogInformation(
                "Modo Append: se insertan filas sin truncar tablas; pueden acumularse duplicados si se reimporta el mismo archivo.");
        }

        string? lastTable = null;
        int? lastVariant = null;
        var totalCargados = 0;
        string? error = null;

        try
        {
            await using var connection = new SqlConnection(settings.Destino.ConnectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

            var records = engine.ReadFile(facPath, table, period, periodDate, settings, stats, rejects, cancellationToken);
            var groups = DecodedRecordVariantGrouper.GroupByVariant(records, table).ToList();

            foreach (var group in groups)
            {
                var variantLayout = table.Variants.FirstOrDefault(v => v.Variant == group.Variant)
                    ?? throw new InvalidOperationException($"Variante {group.Variant} sin layout en diccionario para {table.Name}");
                var tableName = ExportTableName.GetSqlTableName(table, variantLayout, settings.Opciones);
                lastTable = tableName;
                lastVariant = group.Variant;

                var countBefore = await CountRowsForFileAsync(
                    connection,
                    transaction,
                    settings.Destino.Esquema,
                    tableName,
                    fileName,
                    cancellationToken).ConfigureAwait(false);

                var inserted = await BulkInsertAsync(
                    connection,
                    transaction,
                    settings.Destino.Esquema,
                    tableName,
                    group.Columns,
                    group.Records,
                    settings.Destino.BatchSize,
                    cancellationToken).ConfigureAwait(false);
                totalCargados += inserted;

                var countAfter = await CountRowsForFileAsync(
                    connection,
                    transaction,
                    settings.Destino.Esquema,
                    tableName,
                    fileName,
                    cancellationToken).ConfigureAwait(false);
                var delta = countAfter - countBefore;

                if (delta != inserted)
                {
                    _logger?.LogWarning(
                        "Conteo post-carga distinto para {Table} / {File}: SqlBulkCopy={Inserted}, delta COUNT(_Archivo)={Delta}",
                        tableName,
                        fileName,
                        inserted,
                        delta);
                }
                else
                {
                    _logger?.LogDebug("Verificación COUNT OK: +{Delta} filas en {Table} para {File}", delta, tableName, fileName);
                }
            }

            await _rechazos.WriteSqlAsync(connection, transaction, settings.Destino.Esquema, rejects, cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

            if (totalCargados == 0 && rejects.Count == 0 && metrics.Leidos == 0)
            {
                _logger?.LogInformation("Sin registros exportables en {File}", archivo);
            }

            if (settings.Opciones.ExportarRechazosCsv && rejects.Count > 0)
            {
                var csvDir = Path.Combine("artifacts", "rechazos");
                await _rechazos.WriteCsvAsync(csvDir, archivo, rejects, cancellationToken).ConfigureAwait(false);
            }

            _logger?.LogInformation(
                "Cargado {Cargados} filas de {File} en {Table} (leídos={Leidos}, rechazados={Rechazados})",
                totalCargados,
                archivo,
                lastTable,
                metrics.Leidos,
                rejects.Count);
        }
        catch (Exception ex)
        {
            error = ex.Message;
            _logger?.LogError(ex, "Error cargando {File}", archivo);
            throw;
        }
        finally
        {
            try
            {
                await _cargaLog.WriteAsync(
                    settings.Destino.ConnectionString,
                    settings.Destino.Esquema,
                    new CargaLogEntry(
                        Archivo: fileName,
                        Tabla: lastTable,
                        Variante: lastVariant,
                        Periodo: period,
                        Leidos: metrics.Leidos,
                        Cargados: totalCargados,
                        Rechazados: rejects.Count,
                        Borrados: metrics.Borrados,
                        Sistema: metrics.Sistema,
                        InicioUtc: inicio,
                        FinUtc: DateTime.UtcNow,
                        Error: error),
                    cancellationToken).ConfigureAwait(false);
            }
            catch (Exception logEx)
            {
                _logger?.LogWarning(logEx, "No se pudo escribir _CargaLog para {File}", archivo);
            }
        }
    }

    public async Task BulkInsertAsync(
        string connectionString,
        string schema,
        string tableName,
        IReadOnlyList<string> columns,
        IEnumerable<Core.Decoding.DecodedRecord> rows,
        int batchSize,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await BulkInsertAsync(connection, null, schema, tableName, columns, rows, batchSize, cancellationToken).ConfigureAwait(false);
    }

    public async Task<int> BulkInsertAsync(
        SqlConnection connection,
        SqlTransaction? transaction,
        string schema,
        string tableName,
        IReadOnlyList<string> columns,
        IEnumerable<Core.Decoding.DecodedRecord> rows,
        int batchSize,
        CancellationToken cancellationToken)
    {
        using var reader = new DecodedRecordDataReader(rows, columns);
        using var bulk = new SqlBulkCopy(connection, SqlBulkCopyOptions.TableLock, transaction)
        {
            DestinationTableName = $"[{schema}].[{tableName}]",
            BatchSize = batchSize,
            EnableStreaming = true
        };
        foreach (var col in columns)
        {
            bulk.ColumnMappings.Add(col, col);
        }

        await bulk.WriteToServerAsync(reader, cancellationToken).ConfigureAwait(false);
        return reader.RecordsRead;
    }

    private static async Task<long> CountRowsForFileAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        string schema,
        string tableName,
        string fileName,
        CancellationToken cancellationToken)
    {
        await using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = $"SELECT COUNT(*) FROM [{schema}].[{tableName}] WHERE [_Archivo] = @Archivo";
        cmd.Parameters.AddWithValue("@Archivo", fileName);
        var result = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        return Convert.ToInt64(result);
    }

    private static readonly Regex SqlBatchSeparator = new(
        @"^\s*GO\s*(\s|--.*)?$",
        RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static async Task ExecuteScriptAsync(string connectionString, string script, CancellationToken cancellationToken)
    {
        var batches = SqlBatchSeparator.Split(script)
            .Select(b => b.Trim())
            .Where(b => b.Length > 0)
            .ToArray();
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        foreach (var batch in batches)
        {
            await using var cmd = connection.CreateCommand();
            cmd.CommandText = batch;
            cmd.CommandType = CommandType.Text;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}