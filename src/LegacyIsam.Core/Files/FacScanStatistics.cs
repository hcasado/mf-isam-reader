namespace LegacyIsam.Core.Files;

public sealed class FacScanStatistics
{
    public int Normal { get; set; }
    public int Reduced { get; set; }
    public int Deleted { get; set; }
    public int System { get; set; }
    public int Filler { get; set; }
    public int PointerLike { get; set; }
    public int FreeSlots { get; set; }

    public override string ToString() =>
        $"normal={Normal} reduced={Reduced} deleted={Deleted} system={System} filler={Filler} ptr={PointerLike} free={FreeSlots}";
}