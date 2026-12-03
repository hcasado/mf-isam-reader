namespace LegacyIsam.Core.Dictionary;

public enum LegacyFieldType : byte
{
    Alphanumeric = 0,
    DisplayNumeric = 1,
    UnsignedBinary = 2,
    PackedDecimal = 3,
    SignedBinary = 4,
    BinaryDate = 5,
    BinaryTime = 6,
}