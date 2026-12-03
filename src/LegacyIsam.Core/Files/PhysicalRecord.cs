namespace LegacyIsam.Core.Files;

public sealed class PhysicalRecord
{
    public PhysicalRecord(long offset, byte state, byte[] payload, bool isExportable)
    {
        Offset = offset;
        State = state;
        Payload = payload;
        IsExportable = isExportable;
    }

    public long Offset { get; }
    public byte State { get; }
    public byte[] Payload { get; }
    public bool IsExportable { get; }
}