using Microsoft.Data.SqlClient;

namespace LegacyIsam.SqlServer;

public sealed record CargaLogEntry(
    string Archivo,
    string? Tabla,
    int? Variante,
    string? Periodo,
    int Leidos,
    int Cargados,
    int Rechazados,
    int Borrados,
    int Sistema,
    DateTime InicioUtc,
    DateTime? FinUtc,
    string? Error);

public sealed class CargaLogWriter
{
    public async Task WriteAsync(string connectionString, string schema, CargaLogEntry entry, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = $"""
            INSERT INTO [{schema}]._CargaLog
                (Archivo, Tabla, Variante, Periodo, Leidos, Cargados, Rechazados, Borrados, Sistema, Inicio, Fin, Error)
            VALUES
                (@Archivo, @Tabla, @Variante, @Periodo, @Leidos, @Cargados, @Rechazados, @Borrados, @Sistema, @Inicio, @Fin, @Error)
            """;
        cmd.Parameters.AddWithValue("@Archivo", entry.Archivo);
        cmd.Parameters.AddWithValue("@Tabla", (object?)entry.Tabla ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Variante", entry.Variante.HasValue ? entry.Variante.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@Periodo", (object?)entry.Periodo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Leidos", entry.Leidos);
        cmd.Parameters.AddWithValue("@Cargados", entry.Cargados);
        cmd.Parameters.AddWithValue("@Rechazados", entry.Rechazados);
        cmd.Parameters.AddWithValue("@Borrados", entry.Borrados);
        cmd.Parameters.AddWithValue("@Sistema", entry.Sistema);
        cmd.Parameters.AddWithValue("@Inicio", entry.InicioUtc);
        cmd.Parameters.AddWithValue("@Fin", entry.FinUtc.HasValue ? entry.FinUtc.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@Error", (object?)entry.Error ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}