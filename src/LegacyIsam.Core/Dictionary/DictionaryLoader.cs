using LegacyIsam.Core.Files;
using LegacyIsam.Core.Text;

namespace LegacyIsam.Core.Dictionary;

public sealed class DictionaryLoader
{
    private const int TableRecordLength = 81;
    private const int FieldRecordLength = 91;

    public LegacyDictionary Load(string folder, bool copyToTemp = false, CancellationToken cancellationToken = default)
    {
        var tablaPath = Path.Combine(folder, "zdtabla.dat");
        var campoPath = Path.Combine(folder, "zdtablacampo.dat");
        var tablesRaw = LoadTableRecords(tablaPath, copyToTemp);
        var fieldsRaw = LoadFieldRecords(campoPath, copyToTemp);

        var fieldsByTableVariant = fieldsRaw
            .GroupBy(f => (f.Table, f.Variant))
            .ToDictionary(g => g.Key, g => BuildVariantLayout(g.Key.Variant, g.ToList()));

        var tables = tablesRaw.Select(t =>
        {
            var variants = fieldsByTableVariant
                .Where(kv => string.Equals(kv.Key.Table, t.Name, StringComparison.OrdinalIgnoreCase))
                .OrderBy(kv => kv.Key.Variant)
                .Select(kv => kv.Value)
                .ToList();
            return new TableDefinition(t.Name, t.Description, t.PhysicalFile, t.Organization, variants);
        }).ToList();

        return new LegacyDictionary(tables);
    }

    private static VariantLayout BuildVariantLayout(int variant, List<(string Table, int Variant, int Seq, FieldDefinition Field)> fields)
    {
        var ordered = fields
            .OrderBy(f => f.Seq)
            .Select(f => f.Field)
            .ToList();
        var offset = 0;
        var withOffsets = new List<FieldDefinition>();
        foreach (var field in ordered)
        {
            withOffsets.Add(new FieldDefinition(
                field.TableName,
                field.Variant,
                field.Sequence,
                field.Name,
                field.Alias,
                field.FieldType,
                field.UnknownByte87,
                field.Length,
                field.Decimals,
                field.Flag,
                offset));
            offset += field.Length;
        }

        return new VariantLayout(variant, withOffsets);
    }

    private static List<(string Name, string Description, string PhysicalFile, FileOrganization Organization)> LoadTableRecords(string path, bool copyToTemp)
    {
        var encoding = LegacyTextEncoding.Get();
        var result = new List<(string, string, string, FileOrganization)>();
        using var stream = LegacySourceStream.OpenRead(path, copyToTemp);
        var reader = new IndexedFacReader();
        var header = reader.ReadHeader(stream);
        foreach (var rec in reader.EnumerateRecords(stream, header))
        {
            if (!rec.IsExportable || rec.Payload.Length < TableRecordLength)
            {
                continue;
            }

            var span = rec.Payload.AsSpan();
            var name = encoding.GetString(span.Slice(0, 20)).TrimEnd('\0', ' ');
            var desc = encoding.GetString(span.Slice(20, 40)).TrimEnd('\0', ' ');
            var physical = encoding.GetString(span.Slice(60, 19)).TrimEnd('\0', ' ');
            var org = (FileOrganization)span[80];
            result.Add((name, desc, physical, org));
        }

        return result;
    }

    private static List<(string Table, int Variant, int Seq, FieldDefinition Field)> LoadFieldRecords(string path, bool copyToTemp)
    {
        var encoding = LegacyTextEncoding.Get();
        var result = new List<(string, int, int, FieldDefinition)>();
        using var stream = LegacySourceStream.OpenRead(path, copyToTemp);
        var reader = new IndexedFacReader();
        var header = reader.ReadHeader(stream);
        foreach (var rec in reader.EnumerateRecords(stream, header))
        {
            if (!rec.IsExportable || rec.Payload.Length < FieldRecordLength)
            {
                continue;
            }

            var span = rec.Payload.AsSpan();
            var table = encoding.GetString(span.Slice(0, 20)).TrimEnd('\0', ' ');
            var variant = int.Parse(encoding.GetString(span.Slice(20, 3)).Trim());
            var seq = int.Parse(encoding.GetString(span.Slice(23, 3)).Trim());
            var name = encoding.GetString(span.Slice(26, 30)).TrimEnd('\0', ' ');
            var alias = encoding.GetString(span.Slice(56, 30)).TrimEnd('\0', ' ');
            var type = (LegacyFieldType)span[86];
            var byte87 = span[87];
            var len = span[88];
            var dec = span[89];
            var flag = (char)span[90];
            var field = new FieldDefinition(table, variant, seq, name, alias, type, byte87, len, dec, flag, offset: 0);
            result.Add((table, variant, seq, field));
        }

        return result;
    }
}