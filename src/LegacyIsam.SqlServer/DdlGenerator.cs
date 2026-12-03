using LegacyIsam.Core.Configuration;
using LegacyIsam.Core.Decoding;
using LegacyIsam.Core.Dictionary;
using LegacyIsam.Core.Export;
using LegacyIsam.Core.Sql;
using System.Text;

namespace LegacyIsam.SqlServer;

public sealed class DdlGenerator
{
    private static readonly string[] TechnicalColumns =
    [
        "_Archivo varchar(260) NULL",
        "_Periodo char(16) NULL",
        "_PeriodoFecha date NULL",
        "_Offset bigint NOT NULL",
        "_Variante int NOT NULL",
        "_LongReg int NOT NULL"
    ];

    public string GenerateCreateTable(TableDefinition table, VariantLayout variant, LegacyIsamSettings settings, bool dropFirst)
    {
        var schema = settings.Destino.Esquema;
        var tableName = ExportTableName.GetSqlTableName(table, variant, settings.Opciones);
        var sb = new StringBuilder();
        var decode = new DecodeOptions
        {
            Tipo1ComoTexto = settings.Opciones.Tipo1ComoTexto,
            ExcludeFillers = settings.Filtro.ExcluirFillers
        };

        if (dropFirst)
        {
            sb.AppendLine($"IF OBJECT_ID(N'[{schema}].[{tableName}]', N'U') IS NOT NULL DROP TABLE [{schema}].[{tableName}];");
        }

        sb.AppendLine($"IF OBJECT_ID(N'[{schema}].[{tableName}]', N'U') IS NULL");
        sb.AppendLine("BEGIN");
        sb.AppendLine($"  CREATE TABLE [{schema}].[{tableName}] (");
        var cols = new List<string>(TechnicalColumns);
        foreach (var field in variant.Fields)
        {
            if (decode.ExcludeFillers && field.IsFiller)
            {
                continue;
            }

            cols.Add($"[{field.Alias}] {SqlColumnTypeMapper.MapColumnType(field, decode)} NULL");
            if (field.UnknownByte87 != 0)
            {
                cols.Add($"[{field.Alias}_Byte87] tinyint NULL");
            }

            if (field.Flag is not ' ' and not '\0')
            {
                cols.Add($"[{field.Alias}_Flag] char(1) NULL");
            }
        }

        if (settings.Opciones.UnificarVariantes && table.Variants.Count > 1)
        {
            cols.Add("[Variante] int NULL");
        }

        sb.AppendLine("    " + string.Join(",\n    ", cols));
        sb.AppendLine("  );");
        sb.AppendLine("END");
        sb.AppendLine("GO");
        return sb.ToString();
    }

    public string GenerateAuditTables(string schema)
    {
        return $"""
IF OBJECT_ID(N'[{schema}]._CargaLog', N'U') IS NULL
BEGIN
  CREATE TABLE [{schema}]._CargaLog(
    Archivo nvarchar(260) NOT NULL,
    Tabla nvarchar(128) NULL,
    Variante int NULL,
    Periodo char(16) NULL,
    Leidos int NOT NULL,
    Cargados int NOT NULL,
    Rechazados int NOT NULL,
    Borrados int NOT NULL,
    Sistema int NOT NULL,
    Inicio datetime2 NOT NULL,
    Fin datetime2 NULL,
    Error nvarchar(max) NULL
  );
END
GO
IF OBJECT_ID(N'[{schema}]._Rechazos', N'U') IS NULL
BEGIN
  CREATE TABLE [{schema}]._Rechazos(
    Archivo nvarchar(260) NOT NULL,
    Offset bigint NOT NULL,
    Motivo nvarchar(500) NOT NULL,
    Hex nvarchar(max) NULL
  );
END
GO
""";
    }
}