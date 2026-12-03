namespace LegacyIsam.Core.Binary;

public static class BigEndianBinary
{
    public static ushort ReadUInt16(ReadOnlySpan<byte> source)
    {
        if (source.Length < 2)
        {
            throw new ArgumentException("Se requieren al menos 2 bytes.", nameof(source));
        }

        return (ushort)((source[0] << 8) | source[1]);
    }

    public static short ReadInt16(ReadOnlySpan<byte> source) => unchecked((short)ReadUInt16(source));

    public static uint ReadUInt32(ReadOnlySpan<byte> source)
    {
        if (source.Length < 4)
        {
            throw new ArgumentException("Se requieren al menos 4 bytes.", nameof(source));
        }

        return ((uint)source[0] << 24) | ((uint)source[1] << 16) | ((uint)source[2] << 8) | source[3];
    }

    public static int ReadInt32(ReadOnlySpan<byte> source) => unchecked((int)ReadUInt32(source));

    public static ulong ReadUInt64(ReadOnlySpan<byte> source)
    {
        if (source.Length < 8)
        {
            throw new ArgumentException("Se requieren al menos 8 bytes.", nameof(source));
        }

        ulong value = 0;
        for (var i = 0; i < 8; i++)
        {
            value = (value << 8) | source[i];
        }

        return value;
    }
}