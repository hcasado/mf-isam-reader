using LegacyIsam.Core.Dictionary;
using LegacyIsam.Core.Files;

namespace LegacyIsam.Core.Decoding;

public sealed class DecodedRecord
{
    public Dictionary<string, object?> Columns { get; } = new(StringComparer.OrdinalIgnoreCase);
    public bool Ambiguous { get; init; }
    public int Variant { get; init; }
}

public sealed class RecordDecoder
{
    private readonly FieldDecoder _fieldDecoder;
    private readonly VariantSelector _variantSelector;
    private readonly DecodeOptions _options;

    public RecordDecoder(FieldDecoder fieldDecoder, VariantSelector variantSelector, DecodeOptions options)
    {
        _fieldDecoder = fieldDecoder;
        _variantSelector = variantSelector;
        _options = options;
    }

    public (DecodedRecord? Record, string? RejectReason) Decode(
        TableDefinition table,
        PhysicalRecord physical,
        string fileName,
        string? period,
        DateOnly? periodDate)
    {
        var selection = _variantSelector.Select(table, physical.Payload);
        if (selection.Rejected)
        {
            return (null, selection.Reason);
        }

        var layout = selection.Layout!;
        var decoded = new DecodedRecord
        {
            Variant = layout.Variant,
            Ambiguous = selection.Ambiguous
        };

        decoded.Columns["_Archivo"] = fileName;
        decoded.Columns["_Periodo"] = period;
        decoded.Columns["_PeriodoFecha"] = periodDate;
        decoded.Columns["_Offset"] = physical.Offset;
        decoded.Columns["_Variante"] = layout.Variant;
        decoded.Columns["_LongReg"] = physical.Payload.Length;

        foreach (var field in layout.Fields)
        {
            if (_options.ExcludeFillers && field.IsFiller)
            {
                continue;
            }

            if (field.UnknownByte87 != 0)
            {
                decoded.Columns[$"{field.Alias}_Byte87"] = field.UnknownByte87;
            }

            if (field.Flag is not ' ' and not '\0')
            {
                decoded.Columns[$"{field.Alias}_Flag"] = field.Flag;
            }

            try
            {
                decoded.Columns[field.Alias] = _fieldDecoder.DecodeField(field, physical.Payload);
            }
            catch (Exception ex)
            {
                return (null, $"Campo {field.Name}: {ex.Message}");
            }
        }

        return (decoded, null);
    }
}