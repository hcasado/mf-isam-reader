using LegacyIsam.Core.Binary;

namespace LegacyIsam.Core.Files;

/// <summary>Indexed MF file metadata from the first 128-byte record.</summary>
public sealed class FacIndexedHeader
{
    public FacIndexedHeader(uint maxRecordLength, uint minRecordLength, string? creationTimestamp)
    {
        MaxRecordLength = maxRecordLength;
        MinRecordLength = minRecordLength;
        CreationTimestamp = creationTimestamp;
    }

    public uint MaxRecordLength { get; }
    public uint MinRecordLength { get; }
    public bool VariableLength => MaxRecordLength != MinRecordLength;
    public string? CreationTimestamp { get; }

    /// <summary>Reads offsets per physical spec (within the 128-byte record including the 2-byte record header).</summary>
    public static FacIndexedHeader? TryReadFromBuffer(ReadOnlySpan<byte> record128)
    {
        if (record128.Length < 0x40)
        {
            return null;
        }

        var max = ReadLengthField(record128, 0x38);
        var min = ReadLengthField(record128, 0x3C);
        string? ts = null;
        if (record128.Length >= 0x16)
        {
            ts = System.Text.Encoding.ASCII.GetString(record128.Slice(0x08, 14)).TrimEnd('\0', ' ');
        }

        return new FacIndexedHeader(max, min, ts);
    }

    private static uint ReadLengthField(ReadOnlySpan<byte> record, int offset)
    {
        if (record.Length < offset + 4)
        {
            return 0;
        }

        var as32 = BigEndianBinary.ReadUInt32(record.Slice(offset, 4));
        if (as32 is > 0 and <= 65535)
        {
            return as32;
        }

        var as16 = BigEndianBinary.ReadUInt16(record.Slice(offset, 2));
        return as16;
    }
}