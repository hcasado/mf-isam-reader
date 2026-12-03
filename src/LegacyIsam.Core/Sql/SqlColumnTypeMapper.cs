using LegacyIsam.Core.Decoding;
using LegacyIsam.Core.Dictionary;

namespace LegacyIsam.Core.Sql;

public static class SqlColumnTypeMapper
{
    public static string MapColumnType(FieldDefinition field, DecodeOptions options)
    {
        return field.FieldType switch
        {
            LegacyFieldType.Alphanumeric => options.UseNvarchar ? $"nvarchar({field.Length})" : $"varchar({field.Length})",
            LegacyFieldType.DisplayNumeric when options.Tipo1ComoTexto => options.UseNvarchar ? $"nvarchar({field.Length})" : $"varchar({field.Length})",
            LegacyFieldType.DisplayNumeric => $"decimal({Math.Max(field.Length, field.Decimals + 1)},{field.Decimals})",
            LegacyFieldType.UnsignedBinary when field.Length == 1 => "tinyint",
            LegacyFieldType.UnsignedBinary when field.Length == 2 => "int",
            LegacyFieldType.UnsignedBinary when field.Length == 4 => "bigint",
            LegacyFieldType.UnsignedBinary when field.Length == 8 && field.Decimals == 0 => "decimal(20,0)",
            LegacyFieldType.UnsignedBinary => $"decimal({field.Length * 2},{field.Decimals})",
            LegacyFieldType.PackedDecimal => $"decimal({field.Length * 2 - 1},{field.Decimals})",
            LegacyFieldType.SignedBinary when field.Length <= 2 => "int",
            LegacyFieldType.SignedBinary => "bigint",
            LegacyFieldType.BinaryDate => "date",
            LegacyFieldType.BinaryTime => "time(2)",
            _ => "varbinary(100)"
        };
    }
}