namespace LegacyIsam.Core.Files;

public enum RecordState : byte
{
    Deleted = 2,
    SystemOrFiller = 3,
    Normal = 4,
    Reduced = 5,
    PointerLike = 6,
}