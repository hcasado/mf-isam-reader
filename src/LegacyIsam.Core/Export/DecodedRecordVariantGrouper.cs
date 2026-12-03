using LegacyIsam.Core.Decoding;
using LegacyIsam.Core.Dictionary;

namespace LegacyIsam.Core.Export;

public readonly record struct DecodedRecordVariantGroup(
    int Variant,
    IReadOnlyList<string> Columns,
    IEnumerable<DecodedRecord> Records);

public static class DecodedRecordVariantGrouper
{
    public static IEnumerable<DecodedRecordVariantGroup> GroupByVariant(IEnumerable<DecodedRecord> records, TableDefinition table)
    {
        if (table.Variants.Count == 1)
        {
            return GroupSingleVariantStreaming(records);
        }

        return GroupMultiVariantBuffered(records);
    }

    private static IEnumerable<DecodedRecordVariantGroup> GroupSingleVariantStreaming(IEnumerable<DecodedRecord> records)
    {
        using var enumerator = records.GetEnumerator();
        if (!enumerator.MoveNext())
        {
            yield break;
        }

        var first = enumerator.Current;
        var columns = first.Columns.Keys.ToList();
        IEnumerable<DecodedRecord> StreamWithFirst()
        {
            yield return first;
            while (enumerator.MoveNext())
            {
                yield return enumerator.Current;
            }
        }

        yield return new DecodedRecordVariantGroup(first.Variant, columns, StreamWithFirst());
    }

    private static IEnumerable<DecodedRecordVariantGroup> GroupMultiVariantBuffered(IEnumerable<DecodedRecord> records)
    {
        var byVariant = new Dictionary<int, List<DecodedRecord>>();
        foreach (var record in records)
        {
            if (!byVariant.TryGetValue(record.Variant, out var list))
            {
                list = [];
                byVariant[record.Variant] = list;
            }

            list.Add(record);
        }

        foreach (var (variant, rows) in byVariant.OrderBy(kv => kv.Key))
        {
            if (rows.Count == 0)
            {
                continue;
            }

            yield return new DecodedRecordVariantGroup(variant, rows[0].Columns.Keys.ToList(), rows);
        }
    }
}