using System.Text;
using LegacyIsam.Core.Binary;
using LegacyIsam.Core.Dictionary;
using LegacyIsam.Core.Text;

namespace LegacyIsam.Core.Decoding;

public sealed class FieldDecoder
{
    private readonly DecodeOptions _options;

    public FieldDecoder(DecodeOptions options)
    {
        _options = options;
    }

    public int DecodeSelectorValue(VariantLayout layout, FieldDefinition selector, ReadOnlySpan<byte> payload)
    {
        if (selector.Offset + selector.Length > payload.Length)
        {
            throw new InvalidOperationException("Payload demasiado corto para selector de variante.");
        }

        var slice = payload.Slice(selector.Offset, selector.Length);
        return selector.FieldType switch
        {
            LegacyFieldType.DisplayNumeric => int.Parse(LegacyTextEncoding.Get(_options.EncodingCodePage).GetString(slice).Trim(), System.Globalization.CultureInfo.InvariantCulture),
            LegacyFieldType.UnsignedBinary when selector.Length <= 4 => checked((int)ReadUnsigned(slice, selector.Length)),
            LegacyFieldType.SignedBinary => checked((int)ReadSigned(slice, selector.Length)),
            _ => int.Parse(Encoding.GetEncoding(_options.EncodingCodePage).GetString(slice).Trim())
        };
    }

    public object? DecodeField(FieldDefinition field, ReadOnlySpan<byte> payload)
    {
        if (field.Offset + field.Length > payload.Length)
        {
            return null;
        }

        var slice = payload.Slice(field.Offset, field.Length);
        var encoding = LegacyTextEncoding.Get(_options.EncodingCodePage);

        return field.FieldType switch
        {
            LegacyFieldType.Alphanumeric => encoding.GetString(slice).TrimEnd(' ', '\0'),
            LegacyFieldType.DisplayNumeric => DecodeDisplayNumeric(slice, field, encoding),
            LegacyFieldType.UnsignedBinary => DecodeUnsigned(slice, field),
            LegacyFieldType.PackedDecimal => PackedDecimalDecoder.Decode(slice, field.Decimals),
            LegacyFieldType.SignedBinary => DecodeSigned(slice, field),
            LegacyFieldType.BinaryDate => DecodeBinaryDate(slice),
            LegacyFieldType.BinaryTime => DecodeBinaryTime(slice),
            _ => encoding.GetString(slice)
        };
    }

    private object? DecodeDisplayNumeric(ReadOnlySpan<byte> slice, FieldDefinition field, Encoding encoding)
    {
        var text = encoding.GetString(slice).TrimEnd(' ', '\0');
        if (_options.Tipo1ComoTexto)
        {
            if (field.Decimals > 0 && text.All(char.IsDigit))
            {
                if (decimal.TryParse(text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var raw))
                {
                    return raw / (decimal)Math.Pow(10, field.Decimals);
                }
            }

            return text;
        }

        if (decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var value))
        {
            return value;
        }

        return text;
    }

    private static ulong ReadUnsigned(ReadOnlySpan<byte> slice, int length) => length switch
    {
        1 => slice[0],
        2 => BigEndianBinary.ReadUInt16(slice),
        4 => BigEndianBinary.ReadUInt32(slice),
        8 => BigEndianBinary.ReadUInt64(slice),
        _ => throw new NotSupportedException($"Longitud binaria {length} no soportada.")
    };

    private object DecodeUnsigned(ReadOnlySpan<byte> slice, FieldDefinition field)
    {
        var raw = ReadUnsigned(slice, field.Length);
        if (field.Decimals > 0)
        {
            return raw / (decimal)Math.Pow(10, field.Decimals);
        }

        return raw;
    }

    private long ReadSigned(ReadOnlySpan<byte> slice, int length) => length switch
    {
        2 => BigEndianBinary.ReadInt16(slice),
        4 => BigEndianBinary.ReadInt32(slice),
        _ => throw new NotSupportedException($"Longitud binaria firmada {length} no soportada.")
    };

    private object DecodeSigned(ReadOnlySpan<byte> slice, FieldDefinition field)
    {
        if (!_options.SignedBinaryType4)
        {
            return DecodeUnsigned(slice, field);
        }

        return ReadSigned(slice, field.Length);
    }

    private static DateOnly? DecodeBinaryDate(ReadOnlySpan<byte> slice)
    {
        if (slice.Length < 4)
        {
            return null;
        }

        if (slice[0] == 0x01)
        {
            // Formato observado en AC1H (incertidumbre documentada): 01 YYenc MMenc DDenc
            var mfYear = 2000 + (slice[2] - 0x0B);
            var mfMonth = slice[1] - 0x34;
            var mfDay = slice[3] <= 0x40 ? slice[3] - 4 : slice[3] - 0x68;
            try
            {
                return new DateOnly(mfYear, mfMonth, mfDay);
            }
            catch
            {
                return null;
            }
        }

        var raw = BigEndianBinary.ReadUInt32(slice);
        if (raw == 0)
        {
            return null;
        }

        var y = (int)(raw / 10000);
        var m = (int)((raw / 100) % 100);
        var d = (int)(raw % 100);
        if (y < 1 || m is < 1 or > 12 || d is < 1 or > 31)
        {
            return null;
        }

        try
        {
            return new DateOnly(y, m, d);
        }
        catch
        {
            return null;
        }
    }

    private static TimeSpan? DecodeBinaryTime(ReadOnlySpan<byte> slice)
    {
        if (slice.Length < 4)
        {
            return null;
        }

        var raw = BigEndianBinary.ReadUInt32(slice);
        var hh = (int)(raw / 1_000_000);
        var mm = (int)((raw / 10_000) % 100);
        var ss = (int)((raw / 100) % 100);
        var cc = (int)(raw % 100);
        return new TimeSpan(0, hh, mm, ss, cc * 10);
    }
}