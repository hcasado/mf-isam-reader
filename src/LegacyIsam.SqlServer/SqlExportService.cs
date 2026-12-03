using LegacyIsam.Core.Configuration;
using LegacyIsam.Core.Dictionary;
using LegacyIsam.Core.Export;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Text;

namespace LegacyIsam.SqlServer;

public sealed class SqlExportService
{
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
        using var reader = new DecodedRecordDataReader(rows, columns);
        using var bulk = new SqlBulkCopy(connection, SqlBulkCopyOptions.TableLock, null)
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
    }

    private static async Task ExecuteScriptAsync(string connectionString, string script, CancellationToken cancellationToken)
    {
        var batches = script.Split("GO", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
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