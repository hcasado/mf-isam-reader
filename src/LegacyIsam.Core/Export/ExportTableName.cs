using LegacyIsam.Core.Configuration;
using LegacyIsam.Core.Dictionary;

namespace LegacyIsam.Core.Export;

public static class ExportTableName
{
    public static string GetSqlTableName(TableDefinition table, VariantLayout variant, OpcionesSettings options)
    {
        if (options.UnificarVariantes || table.Variants.Count == 1)
        {
            return Sanitize(table.Name);
        }

        return $"{Sanitize(table.Name)}_v{variant.Variant}";
    }

    private static string Sanitize(string name) =>
        name.Replace("####", "", StringComparison.Ordinal).Replace("#", "", StringComparison.Ordinal).TrimEnd('_');
}