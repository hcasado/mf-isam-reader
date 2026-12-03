namespace LegacyIsam.Core.Dictionary;

public sealed class FieldDefinition
{
    public FieldDefinition(
        string tableName,
        int variant,
        int sequence,
        string name,
        string alias,
        LegacyFieldType fieldType,
        byte unknownByte87,
        byte length,
        byte decimals,
        char flag,
        int offset)
    {
        TableName = tableName;
        Variant = variant;
        Sequence = sequence;
        Name = name;
        Alias = alias;
        FieldType = fieldType;
        UnknownByte87 = unknownByte87;
        Length = length;
        Decimals = decimals;
        Flag = flag;
        Offset = offset;
    }

    public string TableName { get; }
    public int Variant { get; }
    public int Sequence { get; }
    public string Name { get; }
    public string Alias { get; }
    public LegacyFieldType FieldType { get; }
    public byte UnknownByte87 { get; }
    public byte Length { get; }
    public byte Decimals { get; }
    public char Flag { get; }
    public int Offset { get; }

    public bool IsFiller => Name.StartsWith("FILLER", StringComparison.OrdinalIgnoreCase)
        || Name.StartsWith("RELLENO", StringComparison.OrdinalIgnoreCase);
}