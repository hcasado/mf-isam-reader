using LegacyIsam.Core.Decoding;
using Microsoft.Extensions.Logging;

namespace LegacyIsam.Core.Dictionary;

public sealed class VariantSelector
{
    private readonly FieldDecoder _decoder;
    private readonly ILogger<VariantSelector>? _logger;

    public VariantSelector(FieldDecoder decoder, ILogger<VariantSelector>? logger = null)
    {
        _decoder = decoder;
        _logger = logger;
    }

    public VariantSelectionResult Select(TableDefinition table, ReadOnlyMemory<byte> payload)
    {
        var length = payload.Length;
        var lowest = table.Variants.OrderBy(v => v.Variant).FirstOrDefault();
        if (lowest == null)
        {
            return VariantSelectionResult.FromRejection($"Sin variantes para {table.Name}");
        }

        var selectorOnLowest = lowest.FindVariantSelectorField();
        if (selectorOnLowest != null)
        {
            var value = _decoder.DecodeSelectorValue(lowest, selectorOnLowest, payload.Span);
            var target = table.Variants.FirstOrDefault(v => v.Variant == value);
            if (target == null)
            {
                return VariantSelectionResult.FromRejection($"Variante selector {value} inexistente para {table.Name}");
            }

            return VariantSelectionResult.Ok(target, ambiguous: false);
        }

        var exact = table.Variants.Where(v => v.RecordLength == length).ToList();
        if (exact.Count == 1)
        {
            return VariantSelectionResult.Ok(exact[0], ambiguous: false);
        }

        if (exact.Count > 1)
        {
            _logger?.LogWarning("Múltiples variantes coinciden con longitud {Length} en {Table}", length, table.Name);
        }
        else if (length != lowest.RecordLength)
        {
            _logger?.LogWarning("Longitud {Length} no coincide con variantes en {Table}; se usa variante {Variant}", length, table.Name, lowest.Variant);
        }

        return VariantSelectionResult.Ok(lowest, ambiguous: exact.Count != 1);
    }
}

public sealed class VariantSelectionResult
{
    private VariantSelectionResult(VariantLayout? layout, bool rejected, bool ambiguous, string? reason)
    {
        Layout = layout;
        Rejected = rejected;
        Ambiguous = ambiguous;
        Reason = reason;
    }

    public VariantLayout? Layout { get; }
    public bool Rejected { get; }
    public bool Ambiguous { get; }
    public string? Reason { get; }

    public static VariantSelectionResult Ok(VariantLayout layout, bool ambiguous) =>
        new(layout, rejected: false, ambiguous, reason: null);

    public static VariantSelectionResult FromRejection(string reason) =>
        new(null, rejected: true, ambiguous: false, reason);
}