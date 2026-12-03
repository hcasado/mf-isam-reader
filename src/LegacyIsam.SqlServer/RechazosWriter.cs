using LegacyIsam.Core.Export;
using Microsoft.Data.SqlClient;
using System.Text;

namespace LegacyIsam.SqlServer;

public sealed class RechazosWriter
{
    public async Task WriteSqlAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        string schema,
        IReadOnlyList<RejectEntry> rejects,
        CancellationToken cancellationToken)
    {
        if (rejects.Count == 0)
        {
            return;
        }

        const int batchSize = 200;
        for (var i = 0; i < rejects.Count; i += batchSize)
        {
            var batch = rejects.Skip(i).Take(batchSize).ToList();
            var sb = new StringBuilder();
            sb.AppendLine($"INSERT INTO [{schema}]._Rechazos (Archivo, Offset, Motivo, Hex) VALUES");
            await using var cmd = connection.CreateCommand();
            cmd.Transaction = transaction;
            for (var j = 0; j < batch.Count; j++)
            {
                if (j > 0)
                {
                    sb.Append(',');
                }

                sb.AppendLine($"(@A{j}, @O{j}, @M{j}, @H{j})");
                var r = batch[j];
                cmd.Parameters.AddWithValue($"@A{j}", r.Archivo);
                cmd.Parameters.AddWithValue($"@O{j}", r.Offset);
                cmd.Parameters.AddWithValue($"@M{j}", r.Motivo.Length > 500 ? r.Motivo[..500] : r.Motivo);
                cmd.Parameters.AddWithValue($"@H{j}", string.IsNullOrEmpty(r.Hex) ? DBNull.Value : r.Hex);
            }

            cmd.CommandText = sb.ToString();
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    public async Task WriteCsvAsync(string outputDirectory, string archivoBase, IReadOnlyList<RejectEntry> rejects, CancellationToken cancellationToken)
    {
        if (rejects.Count == 0)
        {
            return;
        }

        Directory.CreateDirectory(outputDirectory);
        var path = Path.Combine(outputDirectory, $"{archivoBase}-rechazos.csv");
        var sb = new StringBuilder();
        sb.AppendLine("Archivo,Offset,Motivo,Hex");
        foreach (var r in rejects)
        {
            cancellationToken.ThrowIfCancellationRequested();
            sb.Append(CsvEscape(r.Archivo));
            sb.Append(',');
            sb.Append(r.Offset);
            sb.Append(',');
            sb.Append(CsvEscape(r.Motivo));
            sb.Append(',');
            sb.Append(CsvEscape(r.Hex));
            sb.AppendLine();
        }

        await File.WriteAllTextAsync(path, sb.ToString(), Encoding.UTF8, cancellationToken).ConfigureAwait(false);
    }

    private static string CsvEscape(string value)
    {
        if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
        {
            return '"' + value.Replace("\"", "\"\"", StringComparison.Ordinal) + '"';
        }

        return value;
    }
}