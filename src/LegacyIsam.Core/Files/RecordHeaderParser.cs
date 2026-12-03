namespace LegacyIsam.Core.Files;

/// <summary>Parse Micro Focus indexed record headers (2 or 4 bytes).</summary>
public static class RecordHeaderParser
{
    public const ushort IndexedMagic = 0x307E;

    public readonly record struct ParsedHeader(byte State, int Length, int HeaderSize, bool IsFreeSlot);

    public static bool IsIndexedMagic(ReadOnlySpan<byte> firstTwo) =>
        firstTwo.Length >= 2 && firstTwo[0] == 0x30 && firstTwo[1] == 0x7E;

    public static ParsedHeader Parse(ReadOnlySpan<byte> buffer, int declaredMaxRecordLength)
    {
        if (buffer.Length < 2)
        {
            throw new InvalidOperationException("Buffer demasiado corto para el header de registro.");
        }

        if (buffer[0] == 0 && buffer[1] == 0)
        {
            return new ParsedHeader(0, 0, 2, IsFreeSlot: true);
        }

        if (declaredMaxRecordLength >= 4096)
        {
            if (buffer.Length < 4)
            {
                throw new InvalidOperationException("Se esperaba header de 4 bytes.");
            }

            var raw = Binary.BigEndianBinary.ReadUInt32(buffer);
            var state = (byte)(raw >> 28);
            var length = (int)(raw & 0x0FFFFFFF);
            return new ParsedHeader(state, length, 4, IsFreeSlot: false);
        }

        var state2 = (byte)(buffer[0] >> 4);
        var length2 = ((buffer[0] & 0x0F) << 8) | buffer[1];
        return new ParsedHeader(state2, length2, 2, IsFreeSlot: false);
    }

    public static int AlignNextOffset(long position, int headerSize, int dataLength)
    {
        var after = position + headerSize + dataLength;
        return (int)((after + 3) & ~3L);
    }
}