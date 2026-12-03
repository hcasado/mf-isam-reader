namespace LegacyIsam.Core.Decoding;

public static class PackedDecimalDecoder
{
    public static decimal Decode(ReadOnlySpan<byte> source, int decimals)
    {
        if (source.Length == 0)
        {
            return 0m;
        }

        var digits = new System.Text.StringBuilder(source.Length * 2);
        for (var i = 0; i < source.Length - 1; i++)
        {
            var high = source[i] >> 4;
            var low = source[i] & 0x0F;
            if (high > 9 || low > 9)
            {
                throw new FormatException($"Nibble inválido en COMP-3 en offset {i}.");
            }

            digits.Append(high);
            digits.Append(low);
        }

        var last = source[^1];
        var lastHigh = last >> 4;
        var signNibble = last & 0x0F;
        if (lastHigh > 9)
        {
            throw new FormatException("Nibble inválido en último byte COMP-3.");
        }

        digits.Append(lastHigh);
        var magnitude = decimal.Parse(digits.ToString(), System.Globalization.CultureInfo.InvariantCulture);
        magnitude /= (decimal)Math.Pow(10, decimals);
        var negative = signNibble is 0x0D or 0x0B;
        if (signNibble is not (0x0C or 0x0F or 0x0A or 0x0E or 0x0D or 0x0B))
        {
            throw new FormatException($"Signo COMP-3 desconocido: 0x{signNibble:X}.");
        }

        return negative ? -magnitude : magnitude;
    }
}